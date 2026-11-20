using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using STEMApp.Core.Enums;

namespace STEMApp.Application.DTOs
{
    public class KitDto
    {
        public Guid Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Series { get; set; } = string.Empty;
        public KitType Type { get; set; }
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
        public int PartCount { get; set; }
        public int ModelCount { get; set; }
        public string? CoverImageUrl { get; set; }
        public int MotorCount { get; set; }
        public int SensorCount { get; set; }
        public bool SupportsScratchJr { get; set; }
        public bool SupportsScratch3 { get; set; }
    }

    public class ActivateKitRequest
    {
        [Required]
        public string ActivationCode { get; set; } = string.Empty;

        public string? DeviceId { get; set; }
    }

    public class UserKitDto
    {
        public Guid Id { get; set; }
        public Guid KitId { get; set; }
        public string KitName { get; set; } = string.Empty;
        public string ActivationCode { get; set; } = string.Empty;
        public DateTime ActivatedAt { get; set; }
        public string? FirmwareVersion { get; set; }
        public DateTime? LastConnectedAt { get; set; }
    }
}
