using System;

namespace STEMApp.Core.Entities
{
    public class Classroom : BaseEntity
    {
        public Guid TeacherId { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class ClassroomStudent : BaseEntity
    {
        public Guid ClassroomId { get; set; }
        public Guid StudentId { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    }
}
