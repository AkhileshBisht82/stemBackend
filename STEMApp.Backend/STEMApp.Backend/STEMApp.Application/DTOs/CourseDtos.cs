using System;
using System.Collections.Generic;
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
}
