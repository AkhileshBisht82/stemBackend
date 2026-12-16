using System;
using System.Collections.Generic;
using System.Text;

namespace STEMApp.Application.DTOs
{
    public class TeacherStudentDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Guid? TeacherId { get; set; }
    }

    public class AssignStudentRequest
    {
        public Guid StudentId { get; set; }
    }
}
