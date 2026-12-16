using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Interfaces;

namespace STEMApp.Application.Services;

public class StudentService : IStudentService
{
    private readonly IUnitOfWork _uow;

    public StudentService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IReadOnlyList<StudentCourseListItemDto>> GetCoursesByStudentIdAsync(Guid studentId)
    {
        var enrollments = (await _uow.Enrollments.FindAsync(
                e => e.StudentId == studentId && !e.IsDeleted))
            .ToList();

        if (enrollments.Count == 0)
            return Array.Empty<StudentCourseListItemDto>();

        var courseIds = enrollments.Select(e => e.CourseId).Distinct().ToList();

        var courses = (await _uow.Courses.FindAsync(c => courseIds.Contains(c.Id) && c.IsActive))
            .ToDictionary(c => c.Id);

        return enrollments
            .Where(e => courses.ContainsKey(e.CourseId))
            .GroupBy(e => e.CourseId)
            .Select(g => g.OrderByDescending(e => e.EnrolledAt).First())
            .Select(e =>
            {
                var c = courses[e.CourseId];
                return new StudentCourseListItemDto
                {
                    CourseId = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    Level = c.Level,
                    Category = c.Category,
                    TotalLessons = c.TotalLessons,
                    EstimatedHours = c.EstimatedHours,
                    CoverImageUrl = c.CoverImageUrl,
                    IsFree = c.IsFree,
                    GrantedAt = e.EnrolledAt
                };
            })
            .OrderByDescending(x => x.GrantedAt)
            .ToList();
    }

    public async Task<StudentCourseDetailDto> GetCourseDetailForStudentAsync(Guid courseId, Guid userId)
    {
        var course = (await _uow.Courses.FindAsync(c => c.Id == courseId && c.IsActive))
            .FirstOrDefault()
            ?? throw new InvalidOperationException("Course not found.");

        var hasAccess = course.IsFree
            || (await _uow.Enrollments.FindAsync(
                    e => e.StudentId == userId && e.CourseId == courseId && !e.IsDeleted)).Any();

        var lessons = (await _uow.Lessons.FindAsync(l => l.CourseId == courseId))
            .OrderBy(l => l.LessonNumber)
            .ToList();

        // TODO: fill from _uow.UserProgresses once you've checked what that entity stores
        var completedIds = new HashSet<Guid>();

        var lessonDtos = lessons.Select(l =>
        {
            var unlocked = hasAccess || l.IsPreview;
            return new StudentLessonDto
            {
                Id = l.Id,
                LessonNumber = l.LessonNumber,
                Title = l.Title,
                Description = l.Description,
                ThumbnailUrl = l.ThumbnailUrl,
                VideoDurationSeconds = l.VideoDurationSeconds,
                IsPreview = l.IsPreview,
                IsUnlocked = unlocked,
                IsCompleted = completedIds.Contains(l.Id),
                VideoUrl = unlocked ? l.VideoUrl : null,
                ContentMarkdown = unlocked ? l.ContentMarkdown : null,
                ChallengeJson = unlocked ? l.ChallengeJson : null
            };
        }).ToList();

        var completed = lessonDtos.Count(x => x.IsCompleted);

        return new StudentCourseDetailDto
        {
            Id = course.Id,
            KitId = course.KitId,
            Title = course.Title,
            Description = course.Description,
            Level = course.Level,
            Category = course.Category,
            TotalLessons = lessonDtos.Count,
            EstimatedHours = course.EstimatedHours,
            CoverImageUrl = course.CoverImageUrl,
            IsFree = course.IsFree,
            HasAccess = hasAccess,
            CompletedLessons = completed,
            ProgressPercent = lessonDtos.Count == 0 ? 0 : completed * 100 / lessonDtos.Count,
            Lessons = lessonDtos
        };
    }
}