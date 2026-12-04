using System;
using System.ComponentModel.DataAnnotations;
using STEMApp.Core.Enums;

namespace STEMApp.Application.DTOs
{
    public class RegisterRequest
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Phone]
        public string? PhoneNumber { get; set; }
        public int? Age { get; set; }
        [MaxLength(200)]
        public string? SchoolName { get; set; }
        [MaxLength(500)]
        public string? SchoolAddress { get; set; }
        public Guid? SchoolId { get; set; }
        public UserRole Role { get; set; } = UserRole.Student;
        public Guid? ParentId { get; set; }
        public Guid? TeacherId { get; set; }
    }

    public class LoginRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class VerifyEmailRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, RegularExpression("^[0-9]{6}$")]
        public string Code { get; set; } = string.Empty;
    }

    public class ResendVerificationRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class RegistrationResponse
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public bool IsEmailVerified { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class AuthResponse
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }

    public class UserDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? SchoolName { get; set; }
        public string? SchoolAddress { get; set; }
        public UserRole Role { get; set; }
        public int? Age { get; set; }
        public string? AvatarUrl { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool ParentalConsentGiven { get; set; }
        public Guid? TeacherId { get; set; }
        public DateTime CreatedAt { get; set; }
            public Guid? SchoolId { get; set; }
    }
}
