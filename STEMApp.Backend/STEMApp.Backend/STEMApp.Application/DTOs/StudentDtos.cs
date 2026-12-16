using STEMApp.Core.Enums;

namespace STEMApp.Application.DTOs;

public class StudentCourseDetailDto
{
    public Guid Id { get; set; }
    public Guid? KitId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CourseLevel Level { get; set; }
    public string Category { get; set; } = string.Empty;
    public int TotalLessons { get; set; }
    public int EstimatedHours { get; set; }
    public string? CoverImageUrl { get; set; }
    public bool IsFree { get; set; }

    public bool HasAccess { get; set; }
    public int CompletedLessons { get; set; }
    public int ProgressPercent { get; set; }

    public List<StudentLessonDto> Lessons { get; set; } = new();
}

public class StudentLessonDto
{
    public Guid Id { get; set; }
    public int LessonNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public int VideoDurationSeconds { get; set; }
    public bool IsPreview { get; set; }

    public bool IsUnlocked { get; set; }
    public bool IsCompleted { get; set; }

    // Only filled when IsUnlocked is true
    public string? VideoUrl { get; set; }
    public string? ContentMarkdown { get; set; }
    public string? ChallengeJson { get; set; }
}
public class StudentCourseListItemDto
{
    public Guid CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CourseLevel Level { get; set; }
    public string Category { get; set; } = string.Empty;
    public int TotalLessons { get; set; }
    public int EstimatedHours { get; set; }
    public string? CoverImageUrl { get; set; }
    public bool IsFree { get; set; }
    public DateTime GrantedAt { get; set; }
}