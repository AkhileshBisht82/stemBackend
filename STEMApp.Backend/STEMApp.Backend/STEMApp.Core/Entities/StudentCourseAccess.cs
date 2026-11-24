using System;

namespace STEMApp.Core.Entities
{
    public class StudentCourseAccess : BaseEntity
    {
        public Guid StudentId { get; set; }
        public User Student { get; set; } = null!;

        public Guid CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public Guid? GrantedByAdminId { get; set; }
        public User? GrantedByAdmin { get; set; }

        public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
    }
}
