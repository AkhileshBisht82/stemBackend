using System;

namespace STEMApp.Core.Entities
{
    /// <summary>
    /// A tenant (school/institution) in the platform. Nullable OrganizationId on
    /// tenant-owned rows is used for platform-level (non-tenant) records.
    /// </summary>
    public class Organization
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string Name { get; set; } = string.Empty;
        public string? ExternalReference { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }

        public ICollection<OrganizationMember> Members { get; set; } = new List<OrganizationMember>();
    }
}
