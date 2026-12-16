using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using STEMApp.Application.DTOs;
using STEMApp.Core.Enums;

namespace STEMApp.Application.Interfaces
{
    public interface IAdminService
    {
        Task<IReadOnlyList<AdminUserListItemDto>> GetUsersAsync(Guid actingAdminId);
        Task<IReadOnlyList<AdminUserListItemDto>> GetUsersByRoleAsync(UserRole role, Guid actingAdminId);
        Task<IReadOnlyList<AdminUserDto>> GetStudentsBySchoolAsync(string schoolName, Guid actingAdminId);
        
        Task<IReadOnlyList<AdminUserDto>> GetTeachersBySchoolAsync(string schoolName, Guid actingAdminId);
        Task<AdminUserDto?> GetUserAsync(Guid userId, Guid actingAdminId);
        Task<AdminUserDto> ChangeUserRoleAsync(Guid userId, ChangeUserRoleRequest request, Guid actingAdminId);
        Task DeleteUserAsync(Guid userId, Guid actingAdminId);
        Task<AdminUserDto> AssignTeacherAsync(Guid studentId, Guid? teacherId, Guid actingAdminId);
        Task<AdminUserDto> CreateUserAsync(CreateAdminUserRequestDto request, Guid actingAdminId);
        Task<AdminUserDto> CreateAdminUserAsync(CreateAdminUserRequestDto request, Guid actingAdminId);
        Task<AdminUserDto?> GetCurrentAdminAsync(Guid actingAdminId);
        Task<IReadOnlyList<AdminUserDto>> GetAdminUsersAsync(Guid actingAdminId);
    }
}
