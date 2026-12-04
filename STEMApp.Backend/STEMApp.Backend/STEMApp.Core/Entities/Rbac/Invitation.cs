using System;
using STEMApp.Core.Enums;

namespace STEMApp.Core.Entities
{
    /// <summary>
    /// A single-use invitation to create/activate an admin-family account.
    /// Only the salted hash of the token is stored; the raw token is only ever
    /// present in the emailed link.
    /// </summary>
    public class Invitation
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid? OrganizationId { get; set; }
        public Organization? Organization { get; set; }

        public string Email { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;

        public Guid RoleId { get; set; }
        public Role Role { get; set; } = null!;
        public ScopeType ScopeType { get; set; }
        public Guid? ScopeId { get; set; }

        public string TokenHash { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public DateTime? UsedAt { get; set; }

        public Guid InvitedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Set once the invitation is accepted and the AdminUser exists.</summary>
        public Guid? AcceptedUserId { get; set; }
    }
}
