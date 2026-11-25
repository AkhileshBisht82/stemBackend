using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using STEMApp.Application.DTOs;
using STEMApp.Core.Enums;

namespace STEMApp.Application.Interfaces
{
    public interface IAdminService
    {
        Task<IReadOnlyList<AdminUserListItemDto>> GetUsersAsync();
        Task<IReadOnlyList<AdminUserDto>> GetStudentsBySchoolAsync(string schoolName);
        Task<AdminUserDto?> GetUserAsync(Guid userId);
        Task ChangeUserRoleAsync(Guid userId, UserRole role, Guid actingAdminId);
        Task DeleteUserAsync(Guid userId, Guid actingAdminId);
        Task<AdminUserDto> AssignTeacherAsync(Guid studentId, Guid? teacherId);
    }
}
