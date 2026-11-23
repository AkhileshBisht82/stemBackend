using System;
using System.ComponentModel.DataAnnotations;
using STEMApp.Core.Enums;

namespace STEMApp.Application.DTOs
{
    public class ParentLinkRequestDto
    {
        [Required, EmailAddress]
        public string StudentEmail { get; set; } = string.Empty;
    }

    public class ParentLinkRequestResponseDto
    {
        public Guid Id { get; set; }
        public Guid ParentUserId { get; set; }
        public Guid StudentUserId { get; set; }
        public string StudentFullName { get; set; } = string.Empty;
        public string StudentEmail { get; set; } = string.Empty;
        public RelationshipStatus Status { get; set; }
        public DateTime RequestedAt { get; set; }
        public DateTime? RespondedAt { get; set; }
    }

    public class RespondToParentLinkRequest
    {
        [Required]
        public bool Accept { get; set; }
    }

    public class ChildSummaryDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public RelationshipStatus Status { get; set; }
    }
}
