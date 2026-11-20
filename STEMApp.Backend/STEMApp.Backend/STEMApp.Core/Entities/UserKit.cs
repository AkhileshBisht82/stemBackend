using System;

namespace STEMApp.Core.Entities
{
    public class UserKit : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public Guid KitId { get; set; }
        public Kit Kit { get; set; } = null!;

        public string ActivationCode { get; set; } = string.Empty;
        public DateTime ActivatedAt { get; set; } = DateTime.UtcNow;
        public string? DeviceId { get; set; } // BLE MAC or unique hub ID
        public string? FirmwareVersion { get; set; }
        public DateTime? LastConnectedAt { get; set; }
    }
}
