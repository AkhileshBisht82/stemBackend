using System;
using System.ComponentModel.DataAnnotations;

namespace STEMApp.Application.DTOs
{
    public class SchoolDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public bool IsActive { get; set; }
        public int StudentCount { get; set; }
        public int TeacherCount { get; set; }
        public Guid? SchoolAdminId { get; set; }
        public string? SchoolAdminName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PublicSchoolDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
    }

    public class CreateSchoolRequest
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Address { get; set; }
    }

    public class UpdateSchoolRequest
    {
        [MaxLength(200)]
        public string? Name { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        public bool? IsActive { get; set; }
    }

    public class AssignSchoolAdminRequest
    {
        [Required]
        public Guid SchoolAdminUserId { get; set; }
    }

    public class AssignTeacherToStudentRequest
    {
        [Required]
        public Guid StudentId { get; set; }

        [Required]
        public Guid TeacherId { get; set; }

        [MaxLength(100)]
        public string? Subject { get; set; }
    }

    public class AddStudentRequest
    {
        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        public int? Age { get; set; }

        [MaxLength(30)]
        public string? PhoneNumber { get; set; }
    }

    public class AddTeacherRequest
    {
        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? PhoneNumber { get; set; }
    }

    public class TeacherStudentAssignmentDto
    {
        public Guid Id { get; set; }
        public Guid SchoolId { get; set; }
        public Guid StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public Guid TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public string? Subject { get; set; }
        public DateTime AssignedAt { get; set; }
    }

    public class SchoolAdminDashboardDto
    {
        public Guid SchoolId { get; set; }
        public string SchoolName { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalAssignments { get; set; }
        public System.Collections.Generic.IReadOnlyList<AdminUserListItemDto> Students { get; set; }
            = Array.Empty<AdminUserListItemDto>();
        public System.Collections.Generic.IReadOnlyList<AdminUserListItemDto> Teachers { get; set; }
            = Array.Empty<AdminUserListItemDto>();
    }
}
