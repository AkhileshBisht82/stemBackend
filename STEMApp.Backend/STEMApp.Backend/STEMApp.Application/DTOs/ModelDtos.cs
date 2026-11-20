using System;
using System.Collections.Generic;
using STEMApp.Core.Enums;

namespace STEMApp.Application.DTOs
{
    public class BuildingModelDto
    {
        public Guid Id { get; set; }
        public Guid KitId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DifficultyLevel Difficulty { get; set; }
        public int EstimatedMinutes { get; set; }
        public int StepCount { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? Model3DUrl { get; set; }
        public bool IsFeatured { get; set; }
    }

    public class InstructionStepDto
    {
        public Guid Id { get; set; }
        public int StepNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? VideoUrl { get; set; }
        public string? PartsJson { get; set; }
        public string? HighlightPartsJson { get; set; }
    }

    public class BuildingModelDetailDto : BuildingModelDto
    {
        public List<InstructionStepDto> Steps { get; set; } = new();
    }
}
