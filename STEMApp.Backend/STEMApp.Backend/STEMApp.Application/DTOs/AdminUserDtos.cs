using System;
using System.ComponentModel.DataAnnotations;
using STEMApp.Core.Enums;

namespace STEMApp.Application.DTOs
{
    public class AdminUserDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? SchoolName { get; set; }
        public string? SchoolAddress { get; set; }
        public int? Age { get; set; }
        public UserRole Role { get; set; }
        public bool IsEmailVerified { get; set; }
        public Guid? ParentId { get; set; }
        public Guid? TeacherId { get; set; }
        public DateTime CreatedAt { get; set; }
         public Guid? SchoolId { get; set; }
    }

    public class AdminUserListItemDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public bool IsEmailVerified { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AssignTeacherRequest
    {
        public Guid? TeacherId { get; set; }
        
    }

    public class ChangeUserRoleRequest
    {
        [EnumDataType(typeof(UserRole))]
        public UserRole Role { get; set; }

        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? SchoolName { get; set; }
        public string? SchoolAddress { get; set; }
        public int? Age { get; set; }
    }
}
