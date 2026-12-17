using System;
using System.Collections.Generic;
using System.Text;

namespace STEMApp.Core.Entities
{
    public class Assignment : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid LessonId { get; set; }
        public Lesson Lesson { get; set; } = null!;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public int MaxScore { get; set; } = 100;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
