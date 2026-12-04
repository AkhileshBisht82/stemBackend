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
            // Support both "Admin" and "SuperAdmin" configuration sections so the bootstrap
            // account is provisioned regardless of which section is populated in appsettings.
            var section = configuration.GetSection("SuperAdmin").Exists() && !string.IsNullOrWhiteSpace(configuration["SuperAdmin:Email"])
                ? "SuperAdmin"
                : "Admin";

            var email = configuration[$"{section}:Email"]?.Trim().ToLowerInvariant();
            var password = configuration[$"{section}:Password"];
            var fullName = configuration[$"{section}:FullName"]?.Trim();
            var roleValue = configuration[$"{section}:Role"];

            if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
                return;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException($"Configure both {section}:Email and {section}:Password to provision the administrator account.");
            if (password.Length < 12)
                throw new InvalidOperationException($"{section}:Password must be at least 12 characters long.");

            if (!Enum.TryParse<UserRole>(roleValue, ignoreCase: true, out var role) ||
                (role != UserRole.Admin && role != UserRole.SuperAdmin))
            {
                role = section == "SuperAdmin" ? UserRole.SuperAdmin : UserRole.Admin;
            }

            var existingUsers = await uow.Users.FindAsync(user => user.Email == email);
            if (existingUsers.Count > 0)
            {
                if (existingUsers[0].Role != UserRole.Admin && existingUsers[0].Role != UserRole.SuperAdmin)
                    throw new InvalidOperationException("The configured administrator email belongs to a non-admin account; refusing to elevate it automatically.");
                return;
            }

            await uow.Users.AddAsync(new User
            {
                FullName = string.IsNullOrWhiteSpace(fullName) ? "Administrator" : fullName,
                Email = email,
                PasswordHash = UserPasswordHasher.Hash(password),
                Role = role,
                IsEmailVerified = true,
                ParentalConsentGiven = true
            });
            await uow.SaveChangesAsync();
        }
    }
}
