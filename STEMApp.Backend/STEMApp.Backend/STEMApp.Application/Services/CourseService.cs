using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Interfaces;

namespace STEMApp.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _uow;

        public CourseService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IReadOnlyList<CourseDto>> GetCoursesAsync(Guid? kitId = null)
        {
            var courses = kitId.HasValue
                ? await _uow.Courses.FindAsync(c => c.IsActive && c.KitId == kitId)
                : await _uow.Courses.FindAsync(c => c.IsActive);

            return courses.OrderBy(c => c.SortOrder).Select(MapToDto).ToList();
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
                Lessons = lessonDtos
            };
        }

        public async Task<bool> RedeemCourseAsync(Guid userId, RedeemCourseRequest request)
        {
            var code = request.ActivationCode.Trim().ToUpper();
            var courses = await _uow.Courses.FindAsync(c =>
                c.IsActive && c.ActivationCode != null &&
                c.ActivationCode.ToUpper() == code);

            var course = courses.FirstOrDefault();
            if (course == null)
                throw new InvalidOperationException("Invalid course activation code.");

            // In a real system you would store UserCourse ownership.
            // For now we just validate the code exists.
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
            IsFree = c.IsFree
        };
    }
}
