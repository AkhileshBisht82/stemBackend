namespace STEMApp.Core.Entities
{
    public class Lesson : BaseEntity
    {
        public Guid CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int LessonNumber { get; set; }
        public string? VideoUrl { get; set; }
        public int VideoDurationSeconds { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? ContentMarkdown { get; set; }
        public string? ChallengeJson { get; set; } // optional interactive challenge
        public bool IsPreview { get; set; } = false;
        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
    }

}
