using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using STEMApp.Core.Enums;

namespace STEMApp.Application.DTOs
{
    public class CourseDto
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
        public bool IsActive { get; set; }
        [Range(0, 1_000_000)]
        public decimal? Price { get; set; }
    }

    public class LessonDto
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int LessonNumber { get; set; }
        public string? VideoUrl { get; set; }
        public int VideoDurationSeconds { get; set; }
        public string? ThumbnailUrl { get; set; }
        public bool IsPreview { get; set; }
    }

    public class CourseDetailDto : CourseDto
    {
        public List<LessonDto> Lessons { get; set; } = new();
    }

    public class RedeemCourseRequest
    {
        public string ActivationCode { get; set; } = string.Empty;
        public string? Password { get; set; }
    }

    public class CreateCourseRequest
    {
        public Guid? KitId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;
        public CourseLevel Level { get; set; }

        [Required, MaxLength(100)]
        public string Category { get; set; } = string.Empty;
        public int TotalLessons { get; set; }
        public int EstimatedHours { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? ActivationCode { get; set; }
        public bool IsFree { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }
        [Range(0, 1_000_000)]
        public decimal? Price { get; set; }
    }

    public class UpdateCourseRequest
    {
        public Guid? KitId { get; set; }

        [MaxLength(200)]
        public string? Title { get; set; }
        public string? Description { get; set; }
        public CourseLevel? Level { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }
        public int? TotalLessons { get; set; }
        public int? EstimatedHours { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? ActivationCode { get; set; }
        public bool? IsFree { get; set; }
        public bool? IsActive { get; set; }
        public int? SortOrder { get; set; }
        [Range(0, 1_000_000)]
        public decimal? Price { get; set; }
    }

    public class CreateLessonRequest
    {
        [Required]
        public Guid CourseId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;
        public int LessonNumber { get; set; }
        public string? VideoUrl { get; set; }
        public int VideoDurationSeconds { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? ContentMarkdown { get; set; }
        public string? ChallengeJson { get; set; }
        public bool IsPreview { get; set; } = false;
    }

    public class UpdateLessonRequest
    {
        [MaxLength(200)]
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int? LessonNumber { get; set; }
        public string? VideoUrl { get; set; }
        public int? VideoDurationSeconds { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? ContentMarkdown { get; set; }
        public string? ChallengeJson { get; set; }
        public bool? IsPreview { get; set; }
    }

    public class GrantCourseAccessRequest
    {
        [Required]
        public Guid StudentId { get; set; }

        [Required]
        public Guid CourseId { get; set; }
    }

    public class StudentCourseAccessDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public DateTime GrantedAt { get; set; }
    }

    public class SubmitCourseReviewRequest
    {
        [Required]
        public Guid StudentId { get; set; }

        [Required]
        public Guid CourseId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string? Comment { get; set; }
    }

    public class CourseReviewDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public Guid ReviewedByUserId { get; set; }
        public string ReviewedByName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime ReviewedAt { get; set; }
    }
}
