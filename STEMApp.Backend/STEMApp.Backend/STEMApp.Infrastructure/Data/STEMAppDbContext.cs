using Microsoft.EntityFrameworkCore;
using STEMApp.Core.Entities;

namespace STEMApp.Infrastructure.Data
{
    public class STEMAppDbContext : DbContext
    {
        public STEMAppDbContext(DbContextOptions<STEMAppDbContext> options) : base(options)
        {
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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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
        }
    }
}
