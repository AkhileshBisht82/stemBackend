using STEMApp.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace STEMApp.Application.Interfaces
{
    public interface ITeacherService
    {
        /// <summary>Students whose TeacherId equals the given teacher, ordered by name.</summary>
        Task<IReadOnlyList<TeacherStudentDto>> GetStudentsByTeacherIdAsync(Guid teacherId);

        /// <summary>
        /// Assigns one of the teacher's students to one of the teacher's classrooms.
        /// Throws KeyNotFoundException if the classroom or student is not found (or not theirs),
        /// and ArgumentException if the student id is empty.
        /// </summary>
        Task<TeacherStudentDto> AssignStudentToClassroomAsync(Guid teacherId, Guid classroomId, Guid studentId);
    }
}
