using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Entities;
using STEMApp.Core.Enums;
using STEMApp.Core.Interfaces;

namespace STEMApp.Application.Services
{
    public sealed class AdminService : IAdminService
    {
        private readonly IUnitOfWork _uow;

        public AdminService(IUnitOfWork uow)
        {
            _uow = uow;

        }

        public async Task<IReadOnlyList<AdminUserListItemDto>> GetUsersAsync(Guid actingAdminId)
        {
            var actingAdmin = await GetRequiredUserAsync(actingAdminId);
            var users = await _uow.Users.GetAllAsync();

            if (actingAdmin.Role == UserRole.SchoolAdmin)
            {
                var schoolName = RequireSchoolAdminSchool(actingAdmin);
                users = users.Where(u => string.Equals(u.SchoolName, schoolName, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            return users.OrderBy(user => user.CreatedAt).Select(ToListItemDto).ToArray();
        }

        public async Task<IReadOnlyList<AdminUserDto>> GetStudentsBySchoolAsync(string schoolName, Guid actingAdminId)
        {
            var actingAdmin = await GetRequiredUserAsync(actingAdminId);
            var normalizedSchoolName = schoolName.Trim();

            if (actingAdmin.Role == UserRole.SchoolAdmin)
            {
                var adminSchoolName = RequireSchoolAdminSchool(actingAdmin);
                if (!string.Equals(adminSchoolName, normalizedSchoolName, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("School administrators can only view students from their own school.");
            }

            var students = await _uow.Users.FindAsync(user =>
                user.Role == UserRole.Student && user.SchoolName == normalizedSchoolName);
            return students.OrderBy(user => user.FullName).Select(ToDto).ToArray();
        }

        public async Task<AdminUserDto?> GetUserAsync(Guid userId, Guid actingAdminId)
        {
            var actingAdmin = await GetRequiredUserAsync(actingAdminId);
            var user = await _uow.Users.GetByIdAsync(userId);
            if (user == null)
                return null;

            EnsureSchoolAdminCanAccess(actingAdmin, user);
            return ToDto(user);
        }

        public async Task ChangeUserRoleAsync(Guid userId, UserRole role, Guid actingAdminId)
        {
            if (!Enum.IsDefined(role))
                throw new ArgumentException("The requested role is invalid.");

            var actingAdmin = await GetRequiredUserAsync(actingAdminId);
            var user = await GetRequiredUserAsync(userId);
            EnsureSchoolAdminCanAccess(actingAdmin, user);

            if (actingAdmin.Role == UserRole.SchoolAdmin && (role == UserRole.Admin || role == UserRole.SchoolAdmin))
                throw new InvalidOperationException("School administrators cannot grant administrator roles.");

            if (user.Id == actingAdminId && role != UserRole.Admin && role != UserRole.SchoolAdmin)
                throw new InvalidOperationException("You cannot remove your own administrator access.");

            if ((user.Role == UserRole.Admin || user.Role == UserRole.SchoolAdmin)
                && role != UserRole.Admin && role != UserRole.SchoolAdmin)
                await EnsureAnotherAdminRemainsAsync(user.Id);

            user.Role = role;
            await _uow.Users.UpdateAsync(user);
            await _uow.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(Guid userId, Guid actingAdminId)
        {
            var actingAdmin = await GetRequiredUserAsync(actingAdminId);
            var user = await GetRequiredUserAsync(userId);
            EnsureSchoolAdminCanAccess(actingAdmin, user);

            if (user.Id == actingAdminId)
                throw new InvalidOperationException("You cannot delete your own account.");

            if (user.Role == UserRole.Admin || user.Role == UserRole.SchoolAdmin)
                await EnsureAnotherAdminRemainsAsync(user.Id);

            await _uow.Users.DeleteAsync(user);
            await _uow.SaveChangesAsync();
        }

        public async Task<AdminUserDto> AssignTeacherAsync(Guid studentId, Guid? teacherId, Guid actingAdminId)
        {
            var actingAdmin = await GetRequiredUserAsync(actingAdminId);
            var student = await GetRequiredUserAsync(studentId);
            EnsureSchoolAdminCanAccess(actingAdmin, student);

            if (student.Role != UserRole.Student)
                throw new InvalidOperationException("A teacher can only be assigned to a student account.");

            if (teacherId.HasValue)
            {
                var teacher = await _uow.Users.GetByIdAsync(teacherId.Value)
                    ?? throw new KeyNotFoundException("Teacher account not found.");
                if (teacher.Role != UserRole.Teacher)
                    throw new ArgumentException("The selected account is not a teacher account.");

                EnsureSchoolAdminCanAccess(actingAdmin, teacher);
                student.TeacherId = teacher.Id;
            }
            else
            {
                student.TeacherId = null;
            }

            await _uow.Users.UpdateAsync(student);
            await _uow.SaveChangesAsync();

            return ToDto(student);
        }

        private async Task<User> GetRequiredUserAsync(Guid userId)
        {
            return await _uow.Users.GetByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found.");
        }

        private async Task EnsureAnotherAdminRemainsAsync(Guid excludedUserId)
        {
            var admins = await _uow.Users.FindAsync(user =>
                (user.Role == UserRole.Admin || user.Role == UserRole.SchoolAdmin) && user.Id != excludedUserId);
            if (admins.Count == 0)
                throw new InvalidOperationException("You cannot remove or demote the last active administrator.");
        }

        /// <summary>
        /// School administrators may only act on users belonging to their own school.
        /// Cross-tenant access is rejected with 404 (not found) at the controller to avoid
        /// revealing the existence of users in other schools.
        /// </summary>
        private static void EnsureSchoolAdminCanAccess(User actingAdmin, User target)
        {
            if (actingAdmin.Role != UserRole.SchoolAdmin)
                return;

            var schoolName = RequireSchoolAdminSchool(actingAdmin);
            if (!string.Equals(target.SchoolName, schoolName, StringComparison.OrdinalIgnoreCase))
                throw new KeyNotFoundException("User not found.");
        }

        private static string RequireSchoolAdminSchool(User schoolAdmin)
        {
            if (string.IsNullOrWhiteSpace(schoolAdmin.SchoolName))
                throw new InvalidOperationException("This school administrator account has no school configured.");
            return schoolAdmin.SchoolName;
        }

        private static AdminUserDto ToDto(User user)
        {
            return new AdminUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                SchoolName = user.SchoolName,
                SchoolAddress = user.SchoolAddress,
                Age = user.Age,
                Role = user.Role,
                IsEmailVerified = user.IsEmailVerified,
                ParentId = user.ParentId,
                TeacherId = user.TeacherId,
                CreatedAt = user.CreatedAt
            };
        }

        private static AdminUserListItemDto ToListItemDto(User user)
        {
            return new AdminUserListItemDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                IsEmailVerified = user.IsEmailVerified,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
