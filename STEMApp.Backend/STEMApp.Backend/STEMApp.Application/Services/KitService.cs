using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Entities;
using STEMApp.Core.Interfaces;

namespace STEMApp.Application.Services
{
    public class KitService : IKitService
    {
        private readonly IUnitOfWork _uow;

        public KitService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IReadOnlyList<KitDto>> GetAllKitsAsync()
        {
            var kits = await _uow.Kits.FindAsync(k => k.IsActive);
            return kits.Select(MapToDto).ToList();
        }

        public async Task<KitDto?> GetKitByIdAsync(Guid id)
        {
            var kit = await _uow.Kits.GetByIdAsync(id);
            return kit == null || !kit.IsActive ? null : MapToDto(kit);
        }

        public async Task<UserKitDto> ActivateKitAsync(Guid userId, ActivateKitRequest request)
        {
            // Simple activation: in real system validate against a code table or prefix
            var code = request.ActivationCode.Trim().ToUpper();
            if (string.IsNullOrWhiteSpace(code) || code.Length < 6)
                throw new ArgumentException("Invalid activation code.");

            // Find matching kit by series prefix (simplified)
            var kits = await _uow.Kits.FindAsync(k => k.IsActive);
            var kit = kits.FirstOrDefault(k =>
                !string.IsNullOrEmpty(k.ActivationCodePrefix) &&
                code.StartsWith(k.ActivationCodePrefix.ToUpper()))
                ?? kits.FirstOrDefault(); // fallback for demo

            if (kit == null)
                throw new InvalidOperationException("No matching kit found for this code.");

            // Check if already activated by this user
            var existing = await _uow.UserKits.FindAsync(uk =>
                uk.UserId == userId && uk.KitId == kit.Id);
            if (existing.Any())
                throw new InvalidOperationException("You have already activated this kit.");

            var userKit = new UserKit
            {
                UserId = userId,
                KitId = kit.Id,
                ActivationCode = code,
                DeviceId = request.DeviceId,
                ActivatedAt = DateTime.UtcNow
            };

            await _uow.UserKits.AddAsync(userKit);
            await _uow.SaveChangesAsync();

            return new UserKitDto
            {
                Id = userKit.Id,
                KitId = kit.Id,
                KitName = kit.Name,
                ActivationCode = userKit.ActivationCode,
                ActivatedAt = userKit.ActivatedAt,
                FirmwareVersion = userKit.FirmwareVersion,
                LastConnectedAt = userKit.LastConnectedAt
            };
        }

        public async Task<IReadOnlyList<UserKitDto>> GetUserKitsAsync(Guid userId)
        {
            var userKits = await _uow.UserKits.FindAsync(uk => uk.UserId == userId);
            var result = new List<UserKitDto>();

            foreach (var uk in userKits)
            {
                var kit = await _uow.Kits.GetByIdAsync(uk.KitId);
                result.Add(new UserKitDto
                {
                    Id = uk.Id,
                    KitId = uk.KitId,
                    KitName = kit?.Name ?? "Unknown",
                    ActivationCode = uk.ActivationCode,
                    ActivatedAt = uk.ActivatedAt,
                    FirmwareVersion = uk.FirmwareVersion,
                    LastConnectedAt = uk.LastConnectedAt
                });
            }
            return result;
        }

        private static KitDto MapToDto(Kit k) => new()
        {
            Id = k.Id,
            Sku = k.Sku,
            Name = k.Name,
            Description = k.Description,
            Series = k.Series,
            Type = k.Type,
            MinAge = k.MinAge,
            MaxAge = k.MaxAge,
            PartCount = k.PartCount,
            ModelCount = k.ModelCount,
            CoverImageUrl = k.CoverImageUrl,
            MotorCount = k.MotorCount,
            SensorCount = k.SensorCount,
            SupportsScratchJr = k.SupportsScratchJr,
            SupportsScratch3 = k.SupportsScratch3
        };
    }
}
