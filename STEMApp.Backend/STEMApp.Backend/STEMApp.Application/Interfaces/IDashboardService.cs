using System;
using System.Threading.Tasks;
using STEMApp.Application.DTOs;

namespace STEMApp.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<StudentDashboardDto> GetStudentDashboardAsync(Guid studentId);
        Task<StudentDashboardDto> GetStudentDashboardAsync(Guid requesterId, Guid studentId);
        Task<ParentDashboardDto> GetParentDashboardAsync(Guid parentId);
        Task<TeacherDashboardDto> GetTeacherDashboardAsync(Guid teacherId);
        Task<TeacherClassroomDto> CreateClassroomAsync(Guid teacherId, CreateClassroomRequest request);
        Task<TeacherClassroomDto> EnrollStudentAsync(Guid teacherId, Guid classroomId, EnrollStudentRequest request);
        Task LinkParentAsync(Guid studentId, LinkParentRequest request);
    }
}
