using System;
using STEMApp.Core.Enums;

namespace STEMApp.Application.DTOs
{
    public class UpdateProgressRequest
    {
        public ProgressType Type { get; set; }
        public Guid? BuildingModelId { get; set; }
        public Guid? CourseId { get; set; }
        public Guid? LessonId { get; set; }
        public int CompletedSteps { get; set; }
        public int TotalSteps { get; set; }
        public int TimeSpentSeconds { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class ProgressDto
    {
        public Guid Id { get; set; }
        public ProgressType Type { get; set; }
        public Guid? BuildingModelId { get; set; }
        public string? ModelName { get; set; }
        public Guid? CourseId { get; set; }
        public string? CourseTitle { get; set; }
        public Guid? LessonId { get; set; }
        public int CompletedSteps { get; set; }
        public int TotalSteps { get; set; }
        public decimal Percentage { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int TimeSpentSeconds { get; set; }
    }

    public class UserStatsDto
    {
        public int ModelsCompleted { get; set; }
        public int CoursesCompleted { get; set; }
        public int LessonsCompleted { get; set; }
        public int ProjectsCreated { get; set; }
        public int BadgesEarned { get; set; }
        public int TotalTimeSpentMinutes { get; set; }
    }
}
