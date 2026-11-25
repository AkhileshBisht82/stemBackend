using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STEMApp.Core.Entities;
using STEMApp.Core.Interfaces;

namespace STEMApp.Infrastructure.Data.Configurations
{
    public class AdminUserConfiguration : IEntityTypeConfiguration<AdminUser>
    {
        private readonly ICurrentTenant _currentTenant;

        public AdminUserConfiguration(ICurrentTenant currentTenant) => _currentTenant = currentTenant;

        public void Configure(EntityTypeBuilder<AdminUser> builder)
        {
            builder.ToTable("AdminUsers", "identity");
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Email).HasMaxLength(320).IsRequired();
            builder.Property(u => u.DisplayName).HasMaxLength(200).IsRequired();
            builder.Property(u => u.PasswordHash).HasMaxLength(500).IsRequired();

            builder.Property(u => u.CreatedAt).HasColumnType("datetime2(3)");
            builder.Property(u => u.UpdatedAt).HasColumnType("datetime2(3)");
            builder.Property(u => u.DeletedAt).HasColumnType("datetime2(3)");

            builder.Property(u => u.RowVersion).IsRowVersion();

            builder.HasIndex(u => u.Email).IsUnique();

            builder.HasOne(u => u.Organization)
                .WithMany()
                .HasForeignKey(u => u.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Tenant-owned row (nullable OrganizationId allows platform-level staff).
            // Explicit opt-in required to see across tenants: ICurrentTenant.EnterPlatformScope().
            builder.HasQueryFilter(u =>
                u.DeletedAt == null &&
                (_currentTenant.IsPlatformScopeActive ||
                 u.OrganizationId == null ||
                 u.OrganizationId == _currentTenant.OrganizationId));
        }
    }
}
