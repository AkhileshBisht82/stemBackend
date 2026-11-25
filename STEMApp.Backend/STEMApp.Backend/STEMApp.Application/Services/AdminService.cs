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

        public async Task<IReadOnlyList<AdminUserListItemDto>> GetUsersAsync()
        {
            var users = await _uow.Users.GetAllAsync();
            return users.OrderBy(user => user.CreatedAt).Select(ToListItemDto).ToArray();
        }

        public async Task<IReadOnlyList<AdminUserDto>> GetStudentsBySchoolAsync(string schoolName)
        {
            var normalizedSchoolName = schoolName.Trim();
            var students = await _uow.Users.FindAsync(user =>
                user.Role == UserRole.student && user.SchoolName == normalizedSchoolName);
            return students.OrderBy(user => user.FullName).Select(ToDto).ToArray();
        }

        public async Task<AdminUserDto?> GetUserAsync(Guid userId)
        {
            var user = await _uow.Users.GetByIdAsync(userId);
            return user == null ? null : ToDto(user);
        }

        public async Task ChangeUserRoleAsync(Guid userId, UserRole role, Guid actingAdminId)
        {
            if (!Enum.IsDefined(role))
                throw new ArgumentException("The requested role is invalid.");

            var user = await GetRequiredUserAsync(userId);
            if (user.Id == actingAdminId && role != UserRole.Admin)
                throw new InvalidOperationException("You cannot remove your own administrator access.");

            if (user.Role == UserRole.Admin && role != UserRole.Admin)
                await EnsureAnotherAdminRemainsAsync(user.Id);

            user.Role = role;
            await _uow.Users.UpdateAsync(user);
            await _uow.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(Guid userId, Guid actingAdminId)
        {
            var user = await GetRequiredUserAsync(userId);
            if (user.Id == actingAdminId)
                throw new InvalidOperationException("You cannot delete your own account.");

            if (user.Role == UserRole.Admin)
                await EnsureAnotherAdminRemainsAsync(user.Id);

            await _uow.Users.DeleteAsync(user);
            await _uow.SaveChangesAsync();
        }

        public async Task<AdminUserDto> AssignTeacherAsync(Guid studentId, Guid? teacherId)
        {
            var student = await GetRequiredUserAsync(studentId);
            if (student.Role != UserRole.student)
                throw new InvalidOperationException("A teacher can only be assigned to a student account.");

            if (teacherId.HasValue)
            {
                var teacher = await _uow.Users.GetByIdAsync(teacherId.Value)
                    ?? throw new KeyNotFoundException("Teacher account not found.");
                if (teacher.Role != UserRole.Teacher)
                    throw new ArgumentException("The selected account is not a teacher account.");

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
            var admins = await _uow.Users.FindAsync(user => user.Role == UserRole.Admin && user.Id != excludedUserId);
            if (admins.Count == 0)
                throw new InvalidOperationException("You cannot remove or demote the last active administrator.");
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
