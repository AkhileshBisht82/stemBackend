using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Entities;
using STEMApp.Core.Enums;
using STEMApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace STEMApp.Application.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly IUnitOfWork _uow;

        public TeacherService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IReadOnlyList<TeacherStudentDto>> GetStudentsByTeacherIdAsync(Guid teacherId)
        {
            var students = await _uow.Users.FindAsync(user =>
                user.Role == UserRole.Student && user.TeacherId == teacherId);

            return students
                .OrderBy(student => student.FullName)
                .Select(ToDto)
                .ToList();
        }

        public async Task<TeacherStudentDto> AssignStudentToClassroomAsync(
            Guid teacherId, Guid classroomId, Guid studentId)
        {
            if (studentId == Guid.Empty)
                throw new ArgumentException("Student id is required.");

            // Classroom must exist and belong to this teacher.
            var classroom = await _uow.Classrooms.GetByIdAsync(classroomId);
            if (classroom == null || classroom.TeacherId != teacherId)
                throw new KeyNotFoundException("Classroom not found.");

            // Student must exist, be a student, and be one of this teacher's students.
            var student = await _uow.Users.GetByIdAsync(studentId);
            if (student == null || student.Role != UserRole.Student || student.TeacherId != teacherId)
                throw new KeyNotFoundException("Student not found.");

            // Idempotent: assigning twice is a no-op.
            var existing = await _uow.ClassroomStudents.FindAsync(item =>
                item.ClassroomId == classroomId && item.StudentId == studentId);

            if (!existing.Any())
            {
                await _uow.ClassroomStudents.AddAsync(new ClassroomStudent
                {
                    ClassroomId = classroomId,
                    StudentId = studentId
                });
                await _uow.SaveChangesAsync();
            }

            return ToDto(student);
        }

        private static TeacherStudentDto ToDto(User student) => new()
        {
            Id = student.Id,
            FullName = student.FullName,
            Email = student.Email,
            TeacherId = student.TeacherId
        };
    }
}
