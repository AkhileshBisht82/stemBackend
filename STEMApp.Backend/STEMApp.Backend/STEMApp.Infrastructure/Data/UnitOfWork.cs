using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using STEMApp.Core.Entities;
using STEMApp.Core.Interfaces;

namespace STEMApp.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly STEMAppDbContext _dbContext;

        public UnitOfWork(STEMAppDbContext dbContext)
        {
            _dbContext = dbContext;
            Users = new EfRepository<User>(dbContext);
            Kits = new EfRepository<Kit>(dbContext);
            BuildingModels = new EfRepository<BuildingModel>(dbContext);
            InstructionSteps = new EfRepository<InstructionStep>(dbContext);
            Courses = new EfRepository<Course>(dbContext);
            Lessons = new EfRepository<Lesson>(dbContext);
            Projects = new EfRepository<Project>(dbContext);
            UserKits = new EfRepository<UserKit>(dbContext);
            UserProgresses = new EfRepository<UserProgress>(dbContext);
            Badges = new EfRepository<Badge>(dbContext);
            BadgeEarneds = new EfRepository<BadgeEarned>(dbContext);
            Classrooms = new EfRepository<Classroom>(dbContext);
            ClassroomStudents = new EfRepository<ClassroomStudent>(dbContext);
            ParentStudentRelationships = new EfRepository<ParentStudentRelationship>(dbContext);
            StudentCourseAccesses = new EfRepository<StudentCourseAccess>(dbContext);
            CourseReviews = new EfRepository<CourseReview>(dbContext);
            Schools = new EfRepository<School>(dbContext);
            TeacherStudentAssignments = new EfRepository<TeacherStudentAssignment>(dbContext);
            Payments = new EfRepository<Payment>(dbContext);
            Enrollments = new EfRepository<Enrollment>(dbContext);
            Assignments = new EfRepository<Assignment>(dbContext);
        }

        public IRepository<User> Users { get; }
        public IRepository<Kit> Kits { get; }
        public IRepository<BuildingModel> BuildingModels { get; }
        public IRepository<InstructionStep> InstructionSteps { get; }
        public IRepository<Course> Courses { get; }
        public IRepository<Lesson> Lessons { get; }
        public IRepository<Project> Projects { get; }
        public IRepository<UserKit> UserKits { get; }
        public IRepository<UserProgress> UserProgresses { get; }
        public IRepository<Badge> Badges { get; }
        public IRepository<BadgeEarned> BadgeEarneds { get; }
        public IRepository<Classroom> Classrooms { get; }
        public IRepository<ClassroomStudent> ClassroomStudents { get; }
        public IRepository<ParentStudentRelationship> ParentStudentRelationships { get; }
        public IRepository<StudentCourseAccess> StudentCourseAccesses { get; }
        public IRepository<CourseReview> CourseReviews { get; }
        public IRepository<School> Schools { get; }
        public IRepository<TeacherStudentAssignment> TeacherStudentAssignments { get; }
        public IRepository<Payment> Payments { get; }
        public IRepository<Enrollment> Enrollments { get; }
        public IRepository<Assignment> Assignments { get; }

        public Task<int> SaveChangesAsync()
        {
            return _dbContext.SaveChangesAsync();
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}