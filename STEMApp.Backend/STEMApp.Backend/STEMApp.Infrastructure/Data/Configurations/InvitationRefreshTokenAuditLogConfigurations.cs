using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STEMApp.Core.Entities;
using STEMApp.Core.Interfaces;

namespace STEMApp.Infrastructure.Data.Configurations
{
    public class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
    {
        private readonly ICurrentTenant _currentTenant;

        public InvitationConfiguration(ICurrentTenant currentTenant) => _currentTenant = currentTenant;

        public void Configure(EntityTypeBuilder<Invitation> builder)
        {
            builder.ToTable("Invitations", "identity");
            builder.HasKey(i => i.Id);

            builder.Property(i => i.Email).HasMaxLength(320).IsRequired();
            builder.Property(i => i.DisplayName).HasMaxLength(200).IsRequired();
            builder.Property(i => i.TokenHash).HasMaxLength(500).IsRequired();

            builder.Property(i => i.ExpiresAt).HasColumnType("datetime2(3)");
            builder.Property(i => i.UsedAt).HasColumnType("datetime2(3)");
            builder.Property(i => i.CreatedAt).HasColumnType("datetime2(3)");

            builder.HasIndex(i => i.TokenHash).IsUnique();

            builder.HasOne(i => i.Organization)
                .WithMany()
                .HasForeignKey(i => i.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Role)
                .WithMany()
                .HasForeignKey(i => i.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(i =>
                _currentTenant.IsPlatformScopeActive ||
                i.OrganizationId == null ||
                i.OrganizationId == _currentTenant.OrganizationId);
        }
    }

    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens", "identity");
            builder.HasKey(t => t.Id);

            builder.Property(t => t.TokenHash).HasMaxLength(500).IsRequired();
            builder.Property(t => t.RevokedReason).HasMaxLength(200);
            builder.Property(t => t.CreatedByIp).HasMaxLength(64);

            builder.Property(t => t.CreatedAt).HasColumnType("datetime2(3)");
            builder.Property(t => t.ExpiresAt).HasColumnType("datetime2(3)");
            builder.Property(t => t.RevokedAt).HasColumnType("datetime2(3)");

            builder.HasIndex(t => t.TokenHash).IsUnique();
            builder.HasIndex(t => t.FamilyId);

            builder.HasOne(t => t.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs", "identity");
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Action).HasMaxLength(100).IsRequired();
            builder.Property(a => a.EntityType).HasMaxLength(100).IsRequired();
            builder.Property(a => a.IpHash).HasMaxLength(128);
            builder.Property(a => a.TraceId).HasMaxLength(100);
            builder.Property(a => a.CreatedAt).HasColumnType("datetime2(3)");

            // AuditLog rows are append-only facts; no update/delete, intentionally
            // no query filter here so audit history remains complete. Organization
            // scoping for non-SuperAdmin readers is enforced in the query layer
            // (Phase 3), not via a silent global filter on an immutable ledger.
            builder.HasIndex(a => new { a.OrganizationId, a.CreatedAt });
            builder.HasIndex(a => a.ActorUserId);
        }
    }
}
