using System.Collections.Generic;

namespace STEMApp.Core.Entities
{
    public class Badge : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // Building, Coding, Course, Social
        public int Points { get; set; }

        public ICollection<BadgeEarned> EarnedBy { get; set; } = new List<BadgeEarned>();
    }

    public class BadgeEarned : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public Guid BadgeId { get; set; }
        public Badge Badge { get; set; } = null!;

        public DateTime EarnedAt { get; set; } = DateTime.UtcNow;
    }
}
