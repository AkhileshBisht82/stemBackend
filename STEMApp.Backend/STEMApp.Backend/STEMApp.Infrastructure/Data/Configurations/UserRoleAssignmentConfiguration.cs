using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using STEMApp.Core.Entities;

namespace STEMApp.Infrastructure.Data.Configurations
{
    public class UserRoleAssignmentConfiguration : IEntityTypeConfiguration<UserRoleAssignment>
    {
        public void Configure(EntityTypeBuilder<UserRoleAssignment> builder)
        {
            builder.ToTable("UserRoleAssignments", "identity");
            builder.HasKey(a => a.Id);

            builder.Property(a => a.AssignedAt).HasColumnType("datetime2(3)");
            builder.Property(a => a.RevokedAt).HasColumnType("datetime2(3)");
            builder.Property(a => a.RowVersion).IsRowVersion();

            // Unique active assignment per user+role+scope (NULL ScopeId coalesced).
            builder.HasIndex(a => new { a.UserId, a.RoleId, a.ScopeType, a.ScopeId })
                .IsUnique()
                .HasFilter("[RevokedAt] IS NULL");

            builder.HasOne(a => a.User)
                .WithMany(u => u.RoleAssignments)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Role)
                .WithMany(r => r.Assignments)
                .HasForeignKey(a => a.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
