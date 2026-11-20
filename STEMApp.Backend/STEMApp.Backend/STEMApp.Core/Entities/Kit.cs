using System.Collections.Generic;
using STEMApp.Core.Enums;

namespace STEMApp.Core.Entities
{
    public class Kit : BaseEntity
    {
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Series { get; set; } = string.Empty; // Robot Master, SuperBot, Smart Robot etc.
        public KitType Type { get; set; }
        public int MinAge { get; set; } = 6;
        public int MaxAge { get; set; } = 14;
        public int PartCount { get; set; }
        public int ModelCount { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? ActivationCodePrefix { get; set; }
        public bool IsActive { get; set; } = true;

        // Hardware capabilities
        public int MotorCount { get; set; }
        public int SensorCount { get; set; }
        public bool HasBluetooth { get; set; } = true;
        public bool SupportsScratchJr { get; set; }
        public bool SupportsScratch3 { get; set; } = true;

        // Navigation
        public ICollection<BuildingModel> Models { get; set; } = new List<BuildingModel>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<UserKit> UserKits { get; set; } = new List<UserKit>();
    }
}
