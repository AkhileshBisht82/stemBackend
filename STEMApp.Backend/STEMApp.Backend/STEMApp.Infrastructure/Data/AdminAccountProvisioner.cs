using Microsoft.Extensions.Configuration;
using STEMApp.Application.Services;
using STEMApp.Core.Entities;
using STEMApp.Core.Enums;
using STEMApp.Core.Interfaces;

namespace STEMApp.Infrastructure.Data
{
    public static class AdminAccountProvisioner
    {
        public static async Task ProvisionAsync(IUnitOfWork uow, IConfiguration configuration)
        {
            var email = configuration["Admin:Email"]?.Trim().ToLowerInvariant();
            var password = configuration["Admin:Password"];
            var fullName = configuration["Admin:FullName"]?.Trim();
            if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
                return;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("Configure both Admin:Email and Admin:Password to provision the administrator account.");
            if (password.Length < 12)
                throw new InvalidOperationException("Admin:Password must be at least 12 characters long.");

            var existingUsers = await uow.Users.FindAsync(user => user.Email == email);
            if (existingUsers.Count > 0)
            {
                if (existingUsers[0].Role != UserRole.Admin)
                    throw new InvalidOperationException("The configured administrator email belongs to a non-admin account; refusing to elevate it automatically.");
                return;
            }

            await uow.Users.AddAsync(new User
            {
                FullName = string.IsNullOrWhiteSpace(fullName) ? "Administrator" : fullName,
                Email = email,
                PasswordHash = UserPasswordHasher.Hash(password),
                Role = UserRole.Admin,
                IsEmailVerified = true,
                ParentalConsentGiven = true
            });
            await uow.SaveChangesAsync();
        }
    }
}
