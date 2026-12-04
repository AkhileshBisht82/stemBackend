using System;
using System.Collections.Generic;
using STEMApp.Core.Enums;

namespace STEMApp.Core.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? SchoolName { get; set; }
        public string? SchoolAddress { get; set; }
        public Guid? SchoolId { get; set; }
        public School? School { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Student;
        public int? Age { get; set; }
        public string? AvatarUrl { get; set; }
        public bool IsEmailVerified { get; set; } = false;
        public string? EmailVerificationCodeHash { get; set; }
        public DateTime? EmailVerificationExpiresAt { get; set; }
        public DateTime? EmailVerificationLastSentAt { get; set; }
        public int EmailVerificationAttempts { get; set; }
        public bool ParentalConsentGiven { get; set; } = false;
        public Guid? ParentId { get; set; }
        public User? Parent { get; set; }
        public Guid? TeacherId { get; set; }
        public User? Teacher { get; set; }


        // Navigation
        public ICollection<User> Children { get; set; } = new List<User>();
        public ICollection<User> Students { get; set; } = new List<User>();
        public ICollection<UserKit> UserKits { get; set; } = new List<UserKit>();
        public ICollection<Project> Projects { get; set; } = new List<Project>();
        public ICollection<UserProgress> ProgressRecords { get; set; } = new List<UserProgress>();
        public ICollection<BadgeEarned> BadgesEarned { get; set; } = new List<BadgeEarned>();
    }
}
