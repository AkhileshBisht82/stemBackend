using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STEMApp.Core.Entities;

namespace STEMApp.Infrastructure.Data.Configurations
{
    public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
    {
        public void Configure(EntityTypeBuilder<Organization> builder)
        {
            builder.ToTable("Organizations", "identity");
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Name).HasMaxLength(200).IsRequired();
            builder.Property(o => o.ExternalReference).HasMaxLength(100);
            builder.Property(o => o.CreatedAt).HasColumnType("datetime2(3)");
            builder.Property(o => o.UpdatedAt).HasColumnType("datetime2(3)");
            builder.HasQueryFilter(o => !o.IsDeleted);
        }
    }

    public class OrganizationMemberConfiguration : IEntityTypeConfiguration<OrganizationMember>
    {
        public void Configure(EntityTypeBuilder<OrganizationMember> builder)
        {
            builder.ToTable("OrganizationMembers", "identity");
            builder.HasKey(m => m.Id);
            builder.Property(m => m.JoinedAt).HasColumnType("datetime2(3)");
            builder.Property(m => m.RemovedAt).HasColumnType("datetime2(3)");

            builder.HasIndex(m => new { m.OrganizationId, m.UserId })
                .IsUnique()
                .HasFilter("[RemovedAt] IS NULL");

            builder.HasOne(m => m.Organization)
                .WithMany(o => o.Members)
                .HasForeignKey(m => m.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
