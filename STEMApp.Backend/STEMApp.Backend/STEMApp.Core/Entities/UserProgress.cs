using System;
using STEMApp.Core.Enums;

namespace STEMApp.Core.Entities
{
    public class UserProgress : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public ProgressType Type { get; set; }

        public Guid? BuildingModelId { get; set; }
        public BuildingModel? BuildingModel { get; set; }

        public Guid? CourseId { get; set; }
        public Course? Course { get; set; }

        public Guid? LessonId { get; set; }
        public Lesson? Lesson { get; set; }

        public int CompletedSteps { get; set; }
        public int TotalSteps { get; set; }
        public decimal Percentage { get; set; }
        public bool IsCompleted { get; set; } = false;
        public DateTime? CompletedAt { get; set; }
        public int TimeSpentSeconds { get; set; }
    }
}
