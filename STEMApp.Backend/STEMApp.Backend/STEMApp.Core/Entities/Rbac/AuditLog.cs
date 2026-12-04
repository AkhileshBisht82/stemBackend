using System;

namespace STEMApp.Core.Entities
{
    /// <summary>
    /// Immutable audit trail entry written for every mutating admin action.
    /// Sensitive fields in Before/After JSON payloads must be redacted by the
    /// caller prior to persistence.
    /// </summary>
    public class AuditLog
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        public Guid? OrganizationId { get; set; }

        public Guid ActorUserId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public Guid? EntityId { get; set; }

        public string? BeforeJson { get; set; }
        public string? AfterJson { get; set; }

        public string? IpHash { get; set; }
        public string? TraceId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
