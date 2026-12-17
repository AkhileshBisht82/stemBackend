using System;
using STEMApp.Core.Enums;

namespace STEMApp.Core.Entities
{
    public class Project : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public Guid? KitId { get; set; }
        public Kit? Kit { get; set; }

        public Guid? BuildingModelId { get; set; }
        public BuildingModel? BuildingModel { get; set; }

        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ProgrammingMode Mode { get; set; } = ProgrammingMode.Scratch3;
        public string BlocksJson { get; set; } = string.Empty; // Scratch/Blockly workspace JSON
        public string? Bytecode { get; set; } // compiled for hub
        public string? ThumbnailUrl { get; set; }
        public bool IsPublic { get; set; } = false;
        public bool IsFeatured { get; set; } = false;
        public int LikeCount { get; set; } = 0;
        public int RemixCount { get; set; } = 0;
        public Guid? CourseId { get; set; }
        public Guid? OriginalProjectId { get; set; } // for remixes
    }
}
