using STEMApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace STEMApp.Application.DTOs
{
    public sealed class CreateAdminUserRequestDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? SchoolName { get; set; }
        public string? SchoolAddress { get; set; }
        public Guid? SchoolId { get; set; }
        public int? Age { get; set; }
        public UserRole Role { get; set; }
           // only for students
    }
}
