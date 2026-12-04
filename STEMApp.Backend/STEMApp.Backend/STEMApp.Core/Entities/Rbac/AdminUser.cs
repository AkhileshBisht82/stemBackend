using System;
using System.Collections.Generic;
using STEMApp.Core.Enums;

namespace STEMApp.Core.Entities
{
    /// <summary>
    /// An administrative/staff identity. Modeled separately from the existing
    /// <see cref="User"/> (students/parents/teachers using the legacy enum role)
    /// so the live production user base and auth flow are not disrupted while
    /// the new RBAC foundation is introduced. Phase 2 wires this into JWT issuance.
    /// </summary>
    public class AdminUser
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        /// <summary>Null for platform-level staff (e.g. SuperAdmin) not tied to one school.</summary>
        public Guid? OrganizationId { get; set; }
        public Organization? Organization { get; set; }

        public string Email { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public AdminUserStatus Status { get; set; } = AdminUserStatus.Invited;
        public bool MfaEnabled { get; set; }
        public bool MustChangePassword { get; set; }
        public bool MustEnrollMfa { get; set; }

        /// <summary>Bumped whenever this user's effective permissions change, to invalidate caches/tokens.</summary>
        public int PermissionVersion { get; set; } = 1;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public ICollection<UserRoleAssignment> RoleAssignments { get; set; } = new List<UserRoleAssignment>();
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
