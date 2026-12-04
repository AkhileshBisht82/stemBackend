using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using STEMApp.Application.DTOs;

namespace STEMApp.Application.Interfaces
{
    /// <summary>
    /// Manages schools, SchoolAdmin assignment, and school-scoped teacher-student
    /// assignments. Admin/SuperAdmin have unrestricted access; SchoolAdmin is
    /// restricted to their own assigned school.
    /// </summary>
    public interface ISchoolService
    {
        // Public / anonymous access

        Task<IReadOnlyList<PublicSchoolDto>> GetPublicSchoolsAsync();

        // Admin / SuperAdmin only

        Task<IReadOnlyList<SchoolDto>> GetSchoolsAsync(Guid actingAdminId);
        Task<SchoolDto> CreateSchoolAsync(CreateSchoolRequest request, Guid actingAdminId);
        Task<SchoolDto?> UpdateSchoolAsync(Guid schoolId, UpdateSchoolRequest request, Guid actingAdminId);
        Task<bool> DeleteSchoolAsync(Guid schoolId, Guid actingAdminId);
        Task<SchoolDto> AssignSchoolAdminAsync(Guid schoolId, AssignSchoolAdminRequest request, Guid actingAdminId);

        // Admin/SuperAdmin (any school) or SchoolAdmin (own school only)
        Task<SchoolDto?> GetSchoolAsync(Guid schoolId, Guid actingUserId);
        Task<IReadOnlyList<AdminUserListItemDto>> GetSchoolStudentsAsync(Guid schoolId, Guid actingUserId);
        Task<IReadOnlyList<AdminUserListItemDto>> GetSchoolTeachersAsync(Guid schoolId, Guid actingUserId);
        Task<SchoolAdminDashboardDto> GetSchoolAdminDashboardAsync(Guid actingUserId);

        // Teacher-student assignment (SchoolAdmin own school, or Admin/SuperAdmin any school)
        Task<TeacherStudentAssignmentDto> AssignTeacherToStudentAsync(AssignTeacherToStudentRequest request, Guid actingUserId);
        Task<bool> RemoveTeacherAssignmentAsync(Guid assignmentId, Guid actingUserId);
        Task<IReadOnlyList<TeacherStudentAssignmentDto>> GetStudentTeacherAssignmentsAsync(Guid studentId, Guid actingUserId);

        // Student management (SchoolAdmin own school, or Admin/SuperAdmin any school via schoolId)
        Task<AdminUserListItemDto> AddStudentAsync(AddStudentRequest request, Guid actingUserId);

        // Teacher management (SchoolAdmin own school only)
        Task<AdminUserListItemDto> AddTeacherAsync(AddTeacherRequest request, Guid actingUserId);
        Task<bool> DeleteTeacherAsync(Guid teacherId, Guid actingUserId);

        // Convenience accessors scoped to the acting SchoolAdmin's own school (no schoolId required)
        Task<IReadOnlyList<AdminUserListItemDto>> GetMySchoolTeachersAsync(Guid actingUserId);
        Task<IReadOnlyList<AdminUserListItemDto>> GetMySchoolStudentsAsync(Guid actingUserId);
    }
}
