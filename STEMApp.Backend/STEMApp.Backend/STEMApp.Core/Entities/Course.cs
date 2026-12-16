using System.Collections.Generic;
using STEMApp.Core.Enums;

namespace STEMApp.Core.Entities
{
    public class Course : BaseEntity
    {
        public Guid? KitId { get; set; }
        public Kit? Kit { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public CourseLevel Level { get; set; }
        public string Category { get; set; } = string.Empty; // Mechanics, Powered Machines, Programming
        public int TotalLessons { get; set; }
        public int EstimatedHours { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? ActivationCode { get; set; } // code printed on kit card
        public bool IsFree { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public bool IsPublished { get; set; } = true;
        public int SortOrder { get; set; }
        public decimal Price { get; set; }

        // Navigation
        public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
        public ICollection<UserProgress> ProgressRecords { get; set; } = new List<UserProgress>();
    }
}
