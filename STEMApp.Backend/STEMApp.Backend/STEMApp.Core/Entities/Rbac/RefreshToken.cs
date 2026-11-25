using System;

namespace STEMApp.Core.Entities
{
    /// <summary>
    /// A rotating refresh token. Only the hash is stored. Reuse of an already
    /// rotated/revoked token revokes the entire family (all descendants of
    /// <see cref="ReplacedByTokenId"/>/<see cref="PreviousTokenId"/>).
    /// </summary>
    public class RefreshToken
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid UserId { get; set; }
        public AdminUser User { get; set; } = null!;

        public string TokenHash { get; set; } = string.Empty;
        public Guid FamilyId { get; set; }
        public Guid? PreviousTokenId { get; set; }
        public Guid? ReplacedByTokenId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public string? RevokedReason { get; set; }

        public string? CreatedByIp { get; set; }
    }
}
