using Microsoft.EntityFrameworkCore;
using STEMApp.Core.Entities;
using STEMApp.Core.Interfaces;
using STEMApp.Infrastructure.Data.Configurations;

namespace STEMApp.Infrastructure.Data
{
    public class STEMAppDbContext : DbContext
    {
        private readonly ICurrentTenant _currentTenant;

        public STEMAppDbContext(DbContextOptions<STEMAppDbContext> options, ICurrentTenant currentTenant) : base(options)
        {
            _currentTenant = currentTenant;
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Kit> Kits => Set<Kit>();
        public DbSet<BuildingModel> BuildingModels => Set<BuildingModel>();
        public DbSet<InstructionStep> InstructionSteps => Set<InstructionStep>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Lesson> Lessons => Set<Lesson>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<UserKit> UserKits => Set<UserKit>();
        public DbSet<UserProgress> UserProgresses => Set<UserProgress>();
        public DbSet<Badge> Badges => Set<Badge>();
        public DbSet<BadgeEarned> BadgeEarneds => Set<BadgeEarned>();
        public DbSet<Classroom> Classrooms => Set<Classroom>();
        public DbSet<ClassroomStudent> ClassroomStudents => Set<ClassroomStudent>();
        public DbSet<ParentStudentRelationship> ParentStudentRelationships => Set<ParentStudentRelationship>();
        public DbSet<StudentCourseAccess> StudentCourseAccesses => Set<StudentCourseAccess>();
        public DbSet<CourseReview> CourseReviews => Set<CourseReview>();
        public DbSet<School> Schools => Set<School>();
        public DbSet<TeacherStudentAssignment> TeacherStudentAssignments => Set<TeacherStudentAssignment>();

        public DbSet<Organization> Organizations => Set<Organization>();
        public DbSet<OrganizationMember> OrganizationMembers => Set<OrganizationMember>();
        public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<UserRoleAssignment> UserRoleAssignments => Set<UserRoleAssignment>();
        public DbSet<Invitation> Invitations => Set<Invitation>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<Assignment> Assignments => Set<Assignment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new OrganizationConfiguration());
            modelBuilder.ApplyConfiguration(new OrganizationMemberConfiguration());
            modelBuilder.ApplyConfiguration(new AdminUserConfiguration(_currentTenant));
            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new PermissionConfiguration());
            modelBuilder.ApplyConfiguration(new RolePermissionConfiguration());
            modelBuilder.ApplyConfiguration(new UserRoleAssignmentConfiguration());
            modelBuilder.ApplyConfiguration(new InvitationConfiguration(_currentTenant));
            modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());
            modelBuilder.ApplyConfiguration(new AuditLogConfiguration());
            modelBuilder.Entity<Payment>().Property(p => p.Amount).HasPrecision(18, 2);
            modelBuilder.Entity<Payment>().HasIndex(p => p.GatewayOrderId).IsUnique();
            modelBuilder.Entity<Enrollment>().HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();
            modelBuilder.Entity<Course>().Property(c => c.Price).HasPrecision(18, 2);
            modelBuilder.Entity<Course>().Property(c => c.IsPublished).HasDefaultValue(true);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(user => user.Email).IsUnique();
                entity.Property(user => user.Email).HasMaxLength(320).IsRequired();
                entity.Property(user => user.FullName).HasMaxLength(100).IsRequired();
                entity.Property(user => user.SchoolName).HasMaxLength(200);
                entity.Property(user => user.SchoolAddress).HasMaxLength(500);
                entity.HasOne(user => user.Parent)
                    .WithMany(user => user.Children)
                    .HasForeignKey(user => user.ParentId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(user => user.Teacher)
                    .WithMany(user => user.Students)
                    .HasForeignKey(user => user.TeacherId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(user => user.School)
                    .WithMany(school => school.Users)
                    .HasForeignKey(user => user.SchoolId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<School>(entity =>
            {
                entity.HasIndex(school => school.Name).IsUnique();
                entity.Property(school => school.Name).HasMaxLength(200).IsRequired();
                entity.Property(school => school.Address).HasMaxLength(500);
            });

            modelBuilder.Entity<TeacherStudentAssignment>(entity =>
            {
                entity.HasIndex(a => new { a.StudentId, a.TeacherId }).IsUnique();
                entity.Property(a => a.Subject).HasMaxLength(100);
                entity.HasOne(a => a.School)
                    .WithMany()
                    .HasForeignKey(a => a.SchoolId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(a => a.Student)
                    .WithMany()
                    .HasForeignKey(a => a.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(a => a.Teacher)
                    .WithMany()
                    .HasForeignKey(a => a.TeacherId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(a => a.AssignedByUser)
                    .WithMany()
                    .HasForeignKey(a => a.AssignedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Kit>(entity =>
            {
                entity.HasIndex(kit => kit.Sku).IsUnique();
                entity.Property(kit => kit.Sku).HasMaxLength(100).IsRequired();
            });

            modelBuilder.Entity<UserProgress>()
                .Property(progress => progress.Percentage)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<BuildingModel>()
                .HasOne(model => model.Kit)
                .WithMany(kit => kit.Models)
                .HasForeignKey(model => model.KitId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<InstructionStep>()
                .HasOne(step => step.BuildingModel)
                .WithMany(model => model.Steps)
                .HasForeignKey(step => step.BuildingModelId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Course>()
                .HasOne(course => course.Kit)
                .WithMany(kit => kit.Courses)
                .HasForeignKey(course => course.KitId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Lesson>()
                .HasOne(lesson => lesson.Course)
                .WithMany(course => course.Lessons)
                .HasForeignKey(lesson => lesson.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentCourseAccess>(entity =>
            {
                entity.HasIndex(access => new { access.StudentId, access.CourseId }).IsUnique();
                entity.HasOne(access => access.Student)
                    .WithMany()
                    .HasForeignKey(access => access.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(access => access.Course)
                    .WithMany()
                    .HasForeignKey(access => access.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(access => access.GrantedByAdmin)
                    .WithMany()
                    .HasForeignKey(access => access.GrantedByAdminId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CourseReview>(entity =>
            {
                entity.HasIndex(review => new { review.StudentId, review.CourseId, review.ReviewedByUserId }).IsUnique();
                entity.Property(review => review.Rating).HasAnnotation("Range", new[] { 1, 5 });
                entity.ToTable(t => t.HasCheckConstraint("CK_CourseReviews_Rating_Range", "[Rating] >= 1 AND [Rating] <= 5"));
                entity.HasOne(review => review.Student)
                    .WithMany()
                    .HasForeignKey(review => review.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(review => review.Course)
                    .WithMany()
                    .HasForeignKey(review => review.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(review => review.ReviewedByUser)
                    .WithMany()
                    .HasForeignKey(review => review.ReviewedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Project>()
                .HasOne(project => project.User)
                .WithMany(user => user.Projects)
                .HasForeignKey(project => project.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserKit>()
                .HasOne(userKit => userKit.User)
                .WithMany(user => user.UserKits)
                .HasForeignKey(userKit => userKit.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserKit>()
                .HasOne(userKit => userKit.Kit)
                .WithMany(kit => kit.UserKits)
                .HasForeignKey(userKit => userKit.KitId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserProgress>()
                .HasOne(progress => progress.User)
                .WithMany(user => user.ProgressRecords)
                .HasForeignKey(progress => progress.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserProgress>()
                .HasOne(progress => progress.BuildingModel)
                .WithMany(model => model.ProgressRecords)
                .HasForeignKey(progress => progress.BuildingModelId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserProgress>()
                .HasOne(progress => progress.Course)
                .WithMany(course => course.ProgressRecords)
                .HasForeignKey(progress => progress.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserProgress>()
                .HasOne(progress => progress.Lesson)
                .WithMany()
                .HasForeignKey(progress => progress.LessonId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BadgeEarned>()
                .HasOne(earned => earned.User)
                .WithMany(user => user.BadgesEarned)
                .HasForeignKey(earned => earned.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BadgeEarned>()
                .HasOne(earned => earned.Badge)
                .WithMany(badge => badge.EarnedBy)
                .HasForeignKey(earned => earned.BadgeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Classroom>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(classroom => classroom.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ClassroomStudent>(entity =>
            {
                entity.HasIndex(membership => new { membership.ClassroomId, membership.StudentId }).IsUnique();
                entity.HasOne<Classroom>()
                    .WithMany()
                    .HasForeignKey(membership => membership.ClassroomId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(membership => membership.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ParentStudentRelationship>(entity =>
            {
                entity.HasIndex(relationship => new { relationship.ParentUserId, relationship.StudentUserId }).IsUnique();
                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(relationship => relationship.ParentUserId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(relationship => relationship.StudentUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Course>(entity =>
            {
                entity.Property(c => c.ActivationCode).HasMaxLength(50);
                entity.HasIndex(c => c.ActivationCode)
                    .IsUnique()
                    .HasFilter("[ActivationCode] IS NOT NULL");   // SQL Server: allows many nulls
            });
            modelBuilder.Entity<Payment>().Property(p => p.Amount).HasPrecision(18, 2);
            modelBuilder.Entity<Payment>().HasIndex(p => p.GatewayOrderId).IsUnique();
            modelBuilder.Entity<Enrollment>().HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();
            modelBuilder.Entity<Assignment>(e =>
            {
                e.Property(a => a.Title).IsRequired().HasMaxLength(200);
                e.HasOne(a => a.Lesson)
                 .WithMany(l => l.Assignments)
                 .HasForeignKey(a => a.LessonId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

        }
    }
}
