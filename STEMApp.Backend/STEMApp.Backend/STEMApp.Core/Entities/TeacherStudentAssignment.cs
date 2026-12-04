using System;

namespace STEMApp.Core.Entities
{
    /// <summary>
    /// Assigns a Teacher to a Student within a single school. Created by a SchoolAdmin
    /// (or Admin/SuperAdmin) and always scoped to the student's and teacher's school.
    /// A student may have multiple teachers (e.g. one per subject); the pair
    /// (StudentId, TeacherId) is unique.
    /// </summary>
    public class TeacherStudentAssignment : BaseEntity
    {
        public Guid SchoolId { get; set; }
        public School School { get; set; } = null!;

        public Guid StudentId { get; set; }
        public User Student { get; set; } = null!;

        public Guid TeacherId { get; set; }
        public User Teacher { get; set; } = null!;

        /// <summary>Optional subject/label, e.g. "Math", "Robotics". Null = primary/general teacher.</summary>
        public string? Subject { get; set; }

        public Guid AssignedByUserId { get; set; }
        public User AssignedByUser { get; set; } = null!;

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}
