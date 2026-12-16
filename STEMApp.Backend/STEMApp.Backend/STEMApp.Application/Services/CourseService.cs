using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Entities;
using STEMApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace STEMApp.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _uow;

        public CourseService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IReadOnlyList<CourseDto>> GetCoursesAsync()
        {
            var courses = await _uow.Courses.FindAsync(c => true);

            return courses
                .OrderBy(c => c.SortOrder)
                .Select(MapToDto)
                .ToList();
        }

        public async Task<CourseDetailDto?> GetCourseDetailAsync(Guid courseId)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId);
            if (course == null || !course.IsActive) return null;

            var lessons = await _uow.Lessons.FindAsync(l => l.CourseId == courseId);
            var lessonDtos = lessons.OrderBy(l => l.LessonNumber).Select(l => new LessonDto
            {
                Id = l.Id,
                CourseId = l.CourseId,
                Title = l.Title,
                Description = l.Description,
                LessonNumber = l.LessonNumber,
                VideoUrl = l.VideoUrl,
                VideoDurationSeconds = l.VideoDurationSeconds,
                ThumbnailUrl = l.ThumbnailUrl,
                IsPreview = l.IsPreview
            }).ToList();

            var dto = MapToDto(course);
            return new CourseDetailDto
            {
                Id = dto.Id,
                KitId = dto.KitId,
                Title = dto.Title,
                Description = dto.Description,
                Level = dto.Level,
                Category = dto.Category,
                TotalLessons = dto.TotalLessons,
                EstimatedHours = dto.EstimatedHours,
                CoverImageUrl = dto.CoverImageUrl,
                IsFree = dto.IsFree,
                IsActive = dto.IsActive,
                Lessons = lessonDtos,
                Price = dto.Price
            };
        }

        public async Task<bool> RedeemCourseAsync(Guid userId, RedeemCourseRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ActivationCode))
                throw new InvalidOperationException("Activation code is required.");

            var code = request.ActivationCode.Trim().ToUpperInvariant();

            var course = (await _uow.Courses.FindAsync(c => c.ActivationCode == code && c.IsActive))
                .FirstOrDefault()
                ?? throw new InvalidOperationException("Invalid activation code.");

            // ---- your snippet starts here ----
            var alreadyEnrolled = (await _uow.Enrollments.FindAsync(
                e => e.StudentId == userId && e.CourseId == course.Id && !e.IsDeleted)).Any();
            if (alreadyEnrolled)
                throw new InvalidOperationException("You have already unlocked this course.");

            await _uow.Enrollments.AddAsync(new Enrollment
            {
                StudentId = userId,
                CourseId = course.Id,
                EnrolledAt = DateTime.UtcNow
            });
            await _uow.SaveChangesAsync();
            // ---- your snippet ends here ----

            return true;
        }

        public async Task<IReadOnlyList<LessonDto>> GetLessonsByCourseAsync(Guid courseId)
        {
            var lessons = await _uow.Lessons.FindAsync(l => l.CourseId == courseId);
            return lessons.OrderBy(l => l.LessonNumber).Select(l => new LessonDto
            {
                Id = l.Id,
                CourseId = l.CourseId,
                Title = l.Title,
                Description = l.Description,
                LessonNumber = l.LessonNumber,
                VideoUrl = l.VideoUrl,
                VideoDurationSeconds = l.VideoDurationSeconds,
                ThumbnailUrl = l.ThumbnailUrl,
                IsPreview = l.IsPreview
            }).ToList();
        }

        private static CourseDto MapToDto(Core.Entities.Course c) => new()
        {
            Id = c.Id,
            KitId = c.KitId,
            Title = c.Title,
            Description = c.Description,
            Level = c.Level,
            Category = c.Category,
            TotalLessons = c.TotalLessons,
            EstimatedHours = c.EstimatedHours,
            CoverImageUrl = c.CoverImageUrl,
            IsFree = c.IsFree,
            IsActive = c.IsActive,
            Price =c.Price
        };

        //public async Task<CourseDto> CreateCourseAsync(CreateCourseRequest request)
        //{
        //    var course = new Core.Entities.Course
        //    {
        //        KitId = request.KitId,
        //        Title = request.Title.Trim(),
        //        Description = request.Description,
        //        Level = request.Level,
        //        Category = request.Category.Trim(),
        //        TotalLessons = request.TotalLessons,
        //        EstimatedHours = request.EstimatedHours,
        //        CoverImageUrl = request.CoverImageUrl,
        //        ActivationCode = request.ActivationCode,
        //        IsFree = request.IsFree,
        //        IsActive = request.IsActive,
        //        SortOrder = request.SortOrder
        //    };

        //    await _uow.Courses.AddAsync(course);
        //    await _uow.SaveChangesAsync();

        //    return MapToDto(course);
        //}
        public static class ActivationCodeGenerator
        {
            // No 0/O, 1/I/L, so codes are easy to read and type from a kit card
            private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

            // Default gives XXXX-XXXX-XXXX (12 chars, about 59 bits of randomness)
            public static string Generate(int groups = 3, int groupLength = 4)
            {
                var parts = new string[groups];
                for (int g = 0; g < groups; g++)
                {
                    var chars = new char[groupLength];
                    for (int i = 0; i < groupLength; i++)
                        chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
                    parts[g] = new string(chars);
                }
                return string.Join("-", parts);
            }
        }
        public async Task<CourseDto> CreateCourseAsync(CreateCourseRequest request)
        {
            string? activationCode = string.IsNullOrWhiteSpace(request.ActivationCode)
                ? null
                : request.ActivationCode.Trim().ToUpperInvariant();

            if (activationCode == null && !request.IsFree)
                activationCode = await GenerateUniqueActivationCodeAsync();
            else if (activationCode != null && await ActivationCodeExistsAsync(activationCode))
                throw new InvalidOperationException("This activation code is already used by another course.");

            var course = new Core.Entities.Course
            {
                // ...same fields as before...
                ActivationCode = activationCode,
            };

            await _uow.Courses.AddAsync(course);
            await _uow.SaveChangesAsync();
            return MapToDto(course);
        }

        private async Task<bool> ActivationCodeExistsAsync(string code)
        {
            var matches = await _uow.Courses.FindAsync(c => c.ActivationCode == code);
            return matches.Any();
        }

        private async Task<string> GenerateUniqueActivationCodeAsync()
        {
            for (int attempt = 0; attempt < 5; attempt++)
            {
                var code = ActivationCodeGenerator.Generate();
                if (!await ActivationCodeExistsAsync(code))
                    return code;
            }
            throw new InvalidOperationException("Could not generate a unique activation code. Please try again.");
        }

        public async Task<CourseDto?> UpdateCourseAsync(Guid courseId, UpdateCourseRequest request)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId);
            if (course == null) return null;

            if (request.KitId.HasValue) course.KitId = request.KitId;
            if (request.Title != null) course.Title = request.Title.Trim();
            if (request.Description != null) course.Description = request.Description;
            if (request.Level.HasValue) course.Level = request.Level.Value;
            if (request.Category != null) course.Category = request.Category.Trim();
            if (request.TotalLessons.HasValue) course.TotalLessons = request.TotalLessons.Value;
            if (request.EstimatedHours.HasValue) course.EstimatedHours = request.EstimatedHours.Value;
            if (request.CoverImageUrl != null) course.CoverImageUrl = request.CoverImageUrl;
            if (request.ActivationCode != null) course.ActivationCode = request.ActivationCode;
            if (request.IsFree.HasValue) course.IsFree = request.IsFree.Value;
            if (request.IsActive.HasValue) course.IsActive = request.IsActive.Value;
            if (request.SortOrder.HasValue) course.SortOrder = request.SortOrder.Value;
            if (request.Price.HasValue) course.Price = request.Price.Value;

            course.UpdatedAt = DateTime.UtcNow;
            await _uow.Courses.UpdateAsync(course);
            await _uow.SaveChangesAsync();

            return MapToDto(course);
        }

        public async Task<bool> DeleteCourseAsync(Guid courseId)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId);
            if (course == null) return false;

            await _uow.Courses.DeleteAsync(course);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<LessonDto> CreateLessonAsync(CreateLessonRequest request)
        {
            var course = await _uow.Courses.GetByIdAsync(request.CourseId)
                ?? throw new KeyNotFoundException("Course not found.");

            var lesson = new Core.Entities.Lesson
            {
                CourseId = request.CourseId,
                Title = request.Title.Trim(),
                Description = request.Description,
                LessonNumber = request.LessonNumber,
                VideoUrl = request.VideoUrl,
                VideoDurationSeconds = request.VideoDurationSeconds,
                ThumbnailUrl = request.ThumbnailUrl,
                ContentMarkdown = request.ContentMarkdown,
                ChallengeJson = request.ChallengeJson,
                IsPreview = request.IsPreview
            };

            await _uow.Lessons.AddAsync(lesson);
            await _uow.SaveChangesAsync();

            return new LessonDto
            {
                Id = lesson.Id,
                CourseId = lesson.CourseId,
                Title = lesson.Title,
                Description = lesson.Description,
                LessonNumber = lesson.LessonNumber,
                VideoUrl = lesson.VideoUrl,
                VideoDurationSeconds = lesson.VideoDurationSeconds,
                ThumbnailUrl = lesson.ThumbnailUrl,
                IsPreview = lesson.IsPreview
            };
        }

        public async Task<LessonDto?> UpdateLessonAsync(Guid lessonId, UpdateLessonRequest request)
        {
            var lesson = await _uow.Lessons.GetByIdAsync(lessonId);
            if (lesson == null) return null;

            if (request.Title != null) lesson.Title = request.Title.Trim();
            if (request.Description != null) lesson.Description = request.Description;
            if (request.LessonNumber.HasValue) lesson.LessonNumber = request.LessonNumber.Value;
            if (request.VideoUrl != null) lesson.VideoUrl = request.VideoUrl;
            if (request.VideoDurationSeconds.HasValue) lesson.VideoDurationSeconds = request.VideoDurationSeconds.Value;
            if (request.ThumbnailUrl != null) lesson.ThumbnailUrl = request.ThumbnailUrl;
            if (request.ContentMarkdown != null) lesson.ContentMarkdown = request.ContentMarkdown;
            if (request.ChallengeJson != null) lesson.ChallengeJson = request.ChallengeJson;
            if (request.IsPreview.HasValue) lesson.IsPreview = request.IsPreview.Value;

            lesson.UpdatedAt = DateTime.UtcNow;
            await _uow.Lessons.UpdateAsync(lesson);
            await _uow.SaveChangesAsync();

            return new LessonDto
            {
                Id = lesson.Id,
                CourseId = lesson.CourseId,
                Title = lesson.Title,
                Description = lesson.Description,
                LessonNumber = lesson.LessonNumber,
                VideoUrl = lesson.VideoUrl,
                VideoDurationSeconds = lesson.VideoDurationSeconds,
                ThumbnailUrl = lesson.ThumbnailUrl,
                IsPreview = lesson.IsPreview
            };
        }

        public async Task<bool> DeleteLessonAsync(Guid lessonId)
        {
            var lesson = await _uow.Lessons.GetByIdAsync(lessonId);
            if (lesson == null) return false;

            await _uow.Lessons.DeleteAsync(lesson);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<StudentCourseAccessDto> GrantCourseAccessAsync(Guid actingUserId, GrantCourseAccessRequest request)
        {
            var student = await _uow.Users.GetByIdAsync(request.StudentId)
                ?? throw new KeyNotFoundException("Student account not found.");
            if (student.Role != Core.Enums.UserRole.Student)
                throw new InvalidOperationException("Course access can only be granted to student accounts.");

            await EnsureCanActOnStudentAsync(actingUserId, student);

            var course = await _uow.Courses.GetByIdAsync(request.CourseId)
                ?? throw new KeyNotFoundException("Course not found.");

            var existing = await _uow.StudentCourseAccesses.FindAsync(access =>
                access.StudentId == request.StudentId && access.CourseId == request.CourseId);
            var access2 = existing.FirstOrDefault();
            if (access2 == null)
            {
                access2 = new Core.Entities.StudentCourseAccess
                {
                    StudentId = request.StudentId,
                    CourseId = request.CourseId,
                    GrantedByAdminId = actingUserId,
                    GrantedAt = DateTime.UtcNow
                };
                await _uow.StudentCourseAccesses.AddAsync(access2);
                await _uow.SaveChangesAsync();
            }

            return new StudentCourseAccessDto
            {
                Id = access2.Id,
                StudentId = access2.StudentId,
                CourseId = access2.CourseId,
                CourseTitle = course.Title,
                GrantedAt = access2.GrantedAt
            };
        }

        public async Task<bool> RevokeCourseAccessAsync(Guid actingUserId, Guid studentId, Guid courseId)
        {
            var student = await _uow.Users.GetByIdAsync(studentId)
                ?? throw new KeyNotFoundException("Student account not found.");
            await EnsureCanActOnStudentAsync(actingUserId, student);

            var existing = await _uow.StudentCourseAccesses.FindAsync(access =>
                access.StudentId == studentId && access.CourseId == courseId);
            var access = existing.FirstOrDefault();
            if (access == null) return false;

            await _uow.StudentCourseAccesses.DeleteAsync(access);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<IReadOnlyList<StudentCourseAccessDto>> GetStudentCourseAccessAsync(Guid actingUserId, Guid studentId)
        {
            var student = await _uow.Users.GetByIdAsync(studentId)
                ?? throw new KeyNotFoundException("Student account not found.");
            await EnsureCanActOnStudentAsync(actingUserId, student);

            var accesses = await _uow.StudentCourseAccesses.FindAsync(access => access.StudentId == studentId);
            var result = new List<StudentCourseAccessDto>();
            foreach (var access in accesses.OrderByDescending(a => a.GrantedAt))
            {
                var course = await _uow.Courses.GetByIdAsync(access.CourseId);
                result.Add(new StudentCourseAccessDto
                {
                    Id = access.Id,
                    StudentId = access.StudentId,
                    CourseId = access.CourseId,
                    CourseTitle = course?.Title ?? "Unknown",
                    GrantedAt = access.GrantedAt
                });
            }
            return result;
        }

        /// <summary>
        /// Ensures the acting user is allowed to assign/revoke/review courses for the given student.
        /// Admin/SchoolAdmin/CourseAdmin/SuperAdmin are unrestricted; a Teacher is restricted to
        /// students directly assigned to them via <see cref="Core.Entities.User.TeacherId"/>.
        /// </summary>
        private async Task EnsureCanActOnStudentAsync(Guid actingUserId, Core.Entities.User student)
        {
            var actingUser = await _uow.Users.GetByIdAsync(actingUserId)
                ?? throw new KeyNotFoundException("Acting user not found.");

            if (actingUser.Role == Core.Enums.UserRole.Teacher)
            {
                if (student.TeacherId != actingUserId)
                    throw new InvalidOperationException("You can only manage courses for your own students.");
            }
        }


        public async Task<IReadOnlyList<CourseDto>> GetAccessibleCoursesForStudentAsync(Guid studentId)
        {
            var freeCourses = await _uow.Courses.FindAsync(c => c.IsActive && c.IsFree);
            var grants = await _uow.StudentCourseAccesses.FindAsync(access => access.StudentId == studentId);
            var grantedCourseIds = grants.Select(g => g.CourseId).ToHashSet();

            var grantedCourses = new List<Core.Entities.Course>();
            foreach (var courseId in grantedCourseIds)
            {
                var course = await _uow.Courses.GetByIdAsync(courseId);
                if (course != null && course.IsActive)
                    grantedCourses.Add(course);
            }

            var combined = freeCourses
                .Concat(grantedCourses)
                .GroupBy(c => c.Id)
                .Select(g => g.First())
                .OrderBy(c => c.SortOrder);

            return combined.Select(MapToDto).ToList();
        }

        public async Task<CourseReviewDto> SubmitCourseReviewAsync(Guid reviewerId, SubmitCourseReviewRequest request)
        {
            var student = await _uow.Users.GetByIdAsync(request.StudentId)
                ?? throw new KeyNotFoundException("Student account not found.");
            if (student.Role != Core.Enums.UserRole.Student)
                throw new InvalidOperationException("Reviews can only be submitted for student accounts.");

            await EnsureCanActOnStudentAsync(reviewerId, student);

            var course = await _uow.Courses.GetByIdAsync(request.CourseId)
                ?? throw new KeyNotFoundException("Course not found.");

            var reviewer = await _uow.Users.GetByIdAsync(reviewerId)
                ?? throw new KeyNotFoundException("Reviewer account not found.");

            var existing = (await _uow.CourseReviews.FindAsync(r =>
                r.StudentId == request.StudentId &&
                r.CourseId == request.CourseId &&
                r.ReviewedByUserId == reviewerId)).FirstOrDefault();

            if (existing == null)
            {
                existing = new Core.Entities.CourseReview
                {
                    StudentId = request.StudentId,
                    CourseId = request.CourseId,
                    ReviewedByUserId = reviewerId,
                    Rating = request.Rating,
                    Comment = request.Comment,
                    ReviewedAt = DateTime.UtcNow
                };
                await _uow.CourseReviews.AddAsync(existing);
            }
            else
            {
                existing.Rating = request.Rating;
                existing.Comment = request.Comment;
                existing.ReviewedAt = DateTime.UtcNow;
                existing.UpdatedAt = DateTime.UtcNow;
                await _uow.CourseReviews.UpdateAsync(existing);
            }

            await _uow.SaveChangesAsync();

            return new CourseReviewDto
            {
                Id = existing.Id,
                StudentId = existing.StudentId,
                CourseId = existing.CourseId,
                CourseTitle = course.Title,
                ReviewedByUserId = existing.ReviewedByUserId,
                ReviewedByName = reviewer.FullName,
                Rating = existing.Rating,
                Comment = existing.Comment,
                ReviewedAt = existing.ReviewedAt
            };
        }

        public async Task<IReadOnlyList<CourseReviewDto>> GetCourseReviewsAsync(Guid actingUserId, Guid studentId, Guid? courseId = null)
        {
            var student = await _uow.Users.GetByIdAsync(studentId)
                ?? throw new KeyNotFoundException("Student account not found.");
            await EnsureCanActOnStudentAsync(actingUserId, student);

            var reviews = courseId.HasValue
                ? await _uow.CourseReviews.FindAsync(r => r.StudentId == studentId && r.CourseId == courseId.Value)
                : await _uow.CourseReviews.FindAsync(r => r.StudentId == studentId);

            var result = new List<CourseReviewDto>();
            foreach (var review in reviews.OrderByDescending(r => r.ReviewedAt))
            {
                var course = await _uow.Courses.GetByIdAsync(review.CourseId);
                var reviewer = await _uow.Users.GetByIdAsync(review.ReviewedByUserId);
                result.Add(new CourseReviewDto
                {
                    Id = review.Id,
                    StudentId = review.StudentId,
                    CourseId = review.CourseId,
                    CourseTitle = course?.Title ?? "Unknown",
                    ReviewedByUserId = review.ReviewedByUserId,
                    ReviewedByName = reviewer?.FullName ?? "Unknown",
                    Rating = review.Rating,
                    Comment = review.Comment,
                    ReviewedAt = review.ReviewedAt
                });
            }
            return result;
        }
    }
}
