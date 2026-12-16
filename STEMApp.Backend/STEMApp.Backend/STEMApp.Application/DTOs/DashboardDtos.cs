using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace STEMApp.Application.DTOs
{
    public class StudentDashboardDto
    {
        public UserDto Student { get; set; } = new();
        public UserStatsDto Stats { get; set; } = new();
        public IReadOnlyList<ProgressDto> RecentProgress { get; set; } = Array.Empty<ProgressDto>();
        public IReadOnlyList<ProjectDto> Projects { get; set; } = Array.Empty<ProjectDto>();
        public IReadOnlyList<UserKitDto> Kits { get; set; } = Array.Empty<UserKitDto>();
        public IReadOnlyList<CourseDto> Courses { get; set; } = Array.Empty<CourseDto>();
    }

    public class StudentDashboardSummaryDto
    {
        public UserDto Student { get; set; } = new();
        public UserStatsDto Stats { get; set; } = new();
        public IReadOnlyList<ProgressDto> RecentProgress { get; set; } = Array.Empty<ProgressDto>();
    }

    public class ParentDashboardDto
    {
        public IReadOnlyList<StudentDashboardSummaryDto> Children { get; set; } = Array.Empty<StudentDashboardSummaryDto>();
    }

    public class TeacherDashboardDto
    {
        public int ClassroomCount { get; set; }
        public int StudentCount { get; set; }
        public int CompletedLessons { get; set; }
        public IReadOnlyList<TeacherClassroomDto> Classrooms { get; set; } = Array.Empty<TeacherClassroomDto>();
    }

    public class TeacherClassroomDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public IReadOnlyList<StudentDashboardSummaryDto> Students { get; set; } = Array.Empty<StudentDashboardSummaryDto>();
    }

    public class CreateClassroomRequest
    {
        [Required, StringLength(100, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;
    }

    public class EnrollStudentRequest
    { 
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class LinkParentRequest
    {
        [Required]
        public Guid ParentId { get; set; }
    }
}
