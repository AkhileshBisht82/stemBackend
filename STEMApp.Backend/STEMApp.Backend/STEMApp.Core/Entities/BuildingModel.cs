using System.Collections.Generic;
using STEMApp.Core.Enums;

namespace STEMApp.Core.Entities
{
    public class BuildingModel : BaseEntity
    {
        public Guid KitId { get; set; }
        public Kit Kit { get; set; } = null!;

        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // Car, Robot, Animal, Machine etc.
        public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Beginner;
        public int EstimatedMinutes { get; set; }
        public int StepCount { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? Model3DUrl { get; set; } // glTF/GLB
        public int SortOrder { get; set; }
        public bool IsFeatured { get; set; } = false;
        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<InstructionStep> Steps { get; set; } = new List<InstructionStep>();
        public ICollection<UserProgress> ProgressRecords { get; set; } = new List<UserProgress>();
    }
}
