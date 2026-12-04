using System;

namespace STEMApp.Core.Entities
{
    /// <summary>
    /// A teacher's or course admin's review/feedback on a student's progress within a
    /// specific course. One review per (Student, Course, Reviewer) — call again to update.
    /// </summary>
    public class CourseReview : BaseEntity
    {
        public Guid StudentId { get; set; }
        public User Student { get; set; } = null!;

        public Guid CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public Guid ReviewedByUserId { get; set; }
        public User ReviewedByUser { get; set; } = null!;

        /// <summary>1-5 star rating.</summary>
        public int Rating { get; set; }

        public string? Comment { get; set; }

        public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;
    }
}
