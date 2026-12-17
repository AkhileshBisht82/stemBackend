using System;
using System.ComponentModel.DataAnnotations;
using STEMApp.Core.Enums;

namespace STEMApp.Application.DTOs
{
    public class CreateProjectRequest
    {
        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }
        public Guid? KitId { get; set; }
        public Guid? BuildingModelId { get; set; }
        public ProgrammingMode Mode { get; set; } = ProgrammingMode.Scratch3;

        [Required]
        public string BlocksJson { get; set; } = string.Empty;

        public Guid? CourseId { get; set; }

        public string? Bytecode { get; set; }
        public string? ThumbnailUrl { get; set; }
        public bool IsPublic { get; set; } = false;
    }

    public class UpdateProjectRequest
    {
        [MaxLength(150)]
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? BlocksJson { get; set; }
        public string? Bytecode { get; set; }
        public string? ThumbnailUrl { get; set; }
        public bool? IsPublic { get; set; }
        public Guid? CourseId { get; set; }
    }

    public class AdminCreateProjectRequest
    {
        [Required]
        public Guid StudentId { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }
        public Guid? KitId { get; set; }
        public Guid? BuildingModelId { get; set; }
        public ProgrammingMode Mode { get; set; } = ProgrammingMode.Scratch3;
        public string BlocksJson { get; set; } = string.Empty;
        public string? Bytecode { get; set; }
        public string? ThumbnailUrl { get; set; }
        public bool IsPublic { get; set; } = false;
        public Guid? CourseId { get; set; }
    }

    public class AdminUpdateProjectRequest
    {
        [MaxLength(150)]
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? BlocksJson { get; set; }
        public string? Bytecode { get; set; }
        public string? ThumbnailUrl { get; set; }
        public bool? IsPublic { get; set; }

        public Guid? CourseId { get; set; }
    }

    public class ProjectDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ProgrammingMode Mode { get; set; }
        public string? ThumbnailUrl { get; set; }
        public bool IsPublic { get; set; }
        public int LikeCount { get; set; }
        public int RemixCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public Guid? CourseId { get; set; }
    }

    public class ProjectDetailDto : ProjectDto
    {
        public string BlocksJson { get; set; } = string.Empty;
        public string? Bytecode { get; set; }
        public Guid? KitId { get; set; }
        public Guid? BuildingModelId { get; set; }
        public Guid? OriginalProjectId { get; set; }
        public Guid? CourseId { get; set; }
    }
}
