using System;
using STEMApp.Core.Enums;

namespace STEMApp.Core.Entities
{
    /// <summary>
    /// A concrete, revocable grant of a role to a user at a specific scope
    /// (e.g. a Teacher role scoped to a specific Class, or an UserAdmin role
    /// scoped to an Organization). Soft-revoked via <see cref="RevokedAt"/> so
    /// history is preserved for audit.
    /// </summary>
    public class UserRoleAssignment
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid UserId { get; set; }
        public AdminUser User { get; set; } = null!;

        public Guid RoleId { get; set; }
        public Role Role { get; set; } = null!;

        public ScopeType ScopeType { get; set; }

        /// <summary>The scoped resource id (OrganizationId, ClassId, etc.) or null for Platform/Own/LinkedChildren.</summary>
        public Guid? ScopeId { get; set; }

        public Guid AssignedBy { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RevokedAt { get; set; }

        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
