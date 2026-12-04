using System;

namespace STEMApp.Core.Entities
{
    /// <summary>
    /// Associates an identity (AdminUser) with an organization. Supports a user
    /// belonging to at most one organization today, but modeled as a join table
    /// so multi-organization membership can be added without a breaking change.
    /// </summary>
    public class OrganizationMember
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; } = null!;
        public Guid UserId { get; set; }
        public AdminUser User { get; set; } = null!;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RemovedAt { get; set; }
    }
}
