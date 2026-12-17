using System;
using System.Threading.Tasks;
using STEMApp.Core.Entities;

namespace STEMApp.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {

        IRepository<User> Users { get; }
        IRepository<Kit> Kits { get; }
        IRepository<BuildingModel> BuildingModels { get; }
        IRepository<InstructionStep> InstructionSteps { get; }
        IRepository<Course> Courses { get; }
        IRepository<Lesson> Lessons { get; }
        IRepository<Project> Projects { get; }
        IRepository<UserKit> UserKits { get; }
        IRepository<UserProgress> UserProgresses { get; }
        IRepository<Badge> Badges { get; }
        IRepository<BadgeEarned> BadgeEarneds { get; }
        IRepository<Classroom> Classrooms { get; }
        IRepository<ClassroomStudent> ClassroomStudents { get; }
        IRepository<ParentStudentRelationship> ParentStudentRelationships { get; }
        IRepository<StudentCourseAccess> StudentCourseAccesses { get; }
        IRepository<CourseReview> CourseReviews { get; }
        IRepository<School> Schools { get; }
        IRepository<Payment> Payments { get; }
        IRepository<Enrollment> Enrollments { get; }
        IRepository<Assignment> Assignments { get; }
        IRepository<TeacherStudentAssignment> TeacherStudentAssignments { get; }

        Task<int> SaveChangesAsync();
    }
}
