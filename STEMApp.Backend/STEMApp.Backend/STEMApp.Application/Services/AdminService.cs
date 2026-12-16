using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Entities;
using STEMApp.Core.Enums;
using STEMApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace STEMApp.Application.Services
{
    public sealed class AdminService : IAdminService
    {
        private readonly IUnitOfWork _uow;
  

        public AdminService(IUnitOfWork uow)
        {
            _uow = uow;
            

        }
        private static readonly UserRole[] SchoolAdminManageable =
    { UserRole.Student, UserRole.Teacher, UserRole.Parent };
        private static readonly UserRole[] AdminRoles =
{
    UserRole.Admin, UserRole.SchoolAdmin, UserRole.CourseAdmin, UserRole.SuperAdmin
};

        public async Task<IReadOnlyList<AdminUserDto>> GetAdminUsersAsync(Guid actingAdminId)
        {
            var actingAdmin = await GetRequiredUserAsync(actingAdminId);

            if (actingAdmin.Role != UserRole.Admin && actingAdmin.Role != UserRole.SuperAdmin)
                throw new UnauthorizedAccessException("Only Admin and SuperAdmin can view this list.");

            var users = await _uow.Users.FindAsync(u => AdminRoles.Contains(u.Role));

            return users.OrderBy(u => u.CreatedAt).Select(ToDto).ToArray();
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
       

        public async Task<IReadOnlyList<AdminUserDto>> GetTeachersBySchoolAsync(string schoolName, Guid actingAdminId)
        {
            var actingAdmin = await GetRequiredUserAsync(actingAdminId);
            var normalizedSchoolName = schoolName.Trim();

            if (actingAdmin.Role == UserRole.SchoolAdmin)
            {
                var adminSchoolName = RequireSchoolAdminSchool(actingAdmin);
                if (!string.Equals(adminSchoolName, normalizedSchoolName, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("School administrators can only view teachers from their own school.");
            }

            var teachers = await _uow.Users.FindAsync(user =>
                user.Role == UserRole.Teacher && user.SchoolName == normalizedSchoolName);
            return teachers.OrderBy(user => user.FullName).Select(ToDto).ToArray();
        }

        // public async Task<AdminUserDto?> GetUserAsync(Guid userId, Guid actingAdminId, UserRole actingRole)
        // {
        //    var actingAdmin = await GetRequiredUserAsync(actingAdminId);
        //    var user = await _uow.Users.GetByIdAsync(userId);
        //     if (user == null)
        //  return null;

        //     EnsureSchoolAdminCanAccess(actingAdmin, user);
        //    return ToDto(user);
        // }

        public async Task<IReadOnlyList<AdminUserListItemDto>> GetUsersByRoleAsync(UserRole role, Guid actingAdminId)
        {
            var actingAdmin = await GetRequiredUserAsync(actingAdminId);

            // null = no school restriction (Admin / SuperAdmin)
            string? school = actingAdmin.Role == UserRole.SchoolAdmin
                ? RequireSchoolAdminSchool(actingAdmin)
                : null;

            var users = await _uow.Users.FindAsync(u =>
                u.Role == role && (school == null || u.SchoolName == school));

            return users.OrderBy(u => u.CreatedAt).Select(ToListItemDto).ToArray();
        }

        public async Task<AdminUserDto?> GetUserAsync(Guid userId, Guid actingAdminId)
        {
            var actingAdmin = await GetRequiredUserAsync(actingAdminId);
            var user = await _uow.Users.GetByIdAsync(userId);
            if (user == null)
                return null;

            EnsureSchoolAdminCanAccess(actingAdmin, user);   // role comes from the DB, not the caller
            return ToDto(user);
        }

        public async Task<AdminUserDto?> GetCurrentAdminAsync(Guid actingAdminId)
        {
            var admin = await _uow.Users.GetByIdAsync(actingAdminId);
            return admin == null ? null : ToDto(admin);
        }




        public async Task<AdminUserDto> ChangeUserRoleAsync(Guid userId, ChangeUserRoleRequest request, Guid actingAdminId)
        {
            var role = request.Role;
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

            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var normalizedEmail = request.Email.Trim().ToLowerInvariant();
                if (!string.Equals(normalizedEmail, user.Email, StringComparison.OrdinalIgnoreCase))
                {
                    var existing = await _uow.Users.FindAsync(u => u.Email == normalizedEmail && u.Id != user.Id);
                    if (existing.Count > 0)
                        throw new InvalidOperationException("A user with this email already exists.");
                    user.Email = normalizedEmail;
                    // Admin-initiated email changes are trusted and do not require re-verification.
                    user.IsEmailVerified = true;
                }
            }

            if (!string.IsNullOrWhiteSpace(request.FullName))
                user.FullName = request.FullName.Trim();
            if (request.PhoneNumber != null)
                user.PhoneNumber = request.PhoneNumber;
            if (request.SchoolName != null)
                user.SchoolName = request.SchoolName;
            if (request.SchoolAddress != null)
                user.SchoolAddress = request.SchoolAddress;
            if (request.Age.HasValue)
                user.Age = request.Age;

            user.Role = role;
            await _uow.Users.UpdateAsync(user);
            await _uow.SaveChangesAsync();
            return ToDto(user);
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
                CreatedAt = user.CreatedAt,
                SchoolId = user.SchoolId,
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
        // ------------------------------------------------------------------------------------------------------------//
        public async Task<AdminUserDto> CreateUserAsync(CreateAdminUserRequestDto request, Guid actingAdminId)
        {

            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
                throw new ArgumentException("Password must be at least 8 characters.");
            if (!Enum.IsDefined(request.Role))
                throw new ArgumentException("The requested role is invalid.");
            if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email))
                throw new ArgumentException("Full name and email are required.");

            var actingAdmin = await GetRequiredUserAsync(actingAdminId);
            var email = request.Email.Trim().ToLowerInvariant();
            string? schoolName = request.SchoolName?.Trim();

            if (actingAdmin.Role == UserRole.SchoolAdmin)
            {
                if (request.Role == UserRole.Admin || request.Role == UserRole.SchoolAdmin)
                    throw new InvalidOperationException("School administrators cannot create administrator accounts.");

                // Force tenant: ignore whatever school the request carries
                schoolName = RequireSchoolAdminSchool(actingAdmin);
            }
            else if (request.Role == UserRole.SchoolAdmin && string.IsNullOrWhiteSpace(schoolName))
            {
                throw new ArgumentException("A school administrator must belong to a school.");
            }

            var existing = await _uow.Users.FindAsync(u => u.Email == email);
            if (existing.Count > 0)
                throw new InvalidOperationException("A user with this email already exists.");

           

            var user = new User
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName.Trim(),
                Email = email,
                PasswordHash = UserPasswordHasher.Hash(request.Password), // see note below
                PhoneNumber = request.PhoneNumber,
                SchoolName = schoolName,
                SchoolAddress = request.SchoolAddress,
                Age = request.Age,
                Role = request.Role,
               
                IsEmailVerified = false,
                CreatedAt = DateTime.UtcNow
            };

            await _uow.Users.AddAsync(user);
            await _uow.SaveChangesAsync();
            return ToDto(user);
        }

        /// <summary>
        /// Creates an administrative account (Admin, SchoolAdmin, or CourseAdmin).
        /// Only a SuperAdmin or Admin may call this. Required fields differ per role:
        /// - Admin / CourseAdmin: fullName, email, password.
        /// - SchoolAdmin: fullName, email, password, schoolName.
        /// </summary>
        public async Task<AdminUserDto> CreateAdminUserAsync(CreateAdminUserRequestDto request, Guid actingAdminId)
        {
            var actingAdmin = await GetRequiredUserAsync(actingAdminId);
            if (actingAdmin.Role != UserRole.SuperAdmin && actingAdmin.Role != UserRole.Admin)
                throw new UnauthorizedAccessException("Only a SuperAdmin or Admin can create administrator accounts.");

            if (request.Role != UserRole.Admin && request.Role != UserRole.SchoolAdmin && request.Role != UserRole.CourseAdmin)
                throw new ArgumentException("Role must be one of: Admin, SchoolAdmin, CourseAdmin.");

            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.FullName))
                errors.Add("fullName is required.");
            if (string.IsNullOrWhiteSpace(request.Email))
                errors.Add("email is required.");
            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
                errors.Add("password is required and must be at least 8 characters.");

            string? schoolName = null;
            School? school = null;
            if (request.Role == UserRole.SchoolAdmin)
            {
                if (request.SchoolId.HasValue)
                {
                    school = await _uow.Schools.GetByIdAsync(request.SchoolId.Value)
                        ?? throw new ArgumentException("The specified schoolId does not exist.");
                    schoolName = school.Name;
                }
                else
                {
                    schoolName = request.SchoolName?.Trim();
                    if (string.IsNullOrWhiteSpace(schoolName))
                        errors.Add("schoolId or schoolName is required for SchoolAdmin.");
                }
            }

            if (errors.Count > 0)
                throw new ArgumentException(string.Join(" ", errors));

            var email = request.Email.Trim().ToLowerInvariant();
            var existing = await _uow.Users.FindAsync(u => u.Email == email);
            if (existing.Count > 0)
                throw new InvalidOperationException("A user with this email already exists.");

            var user = new User
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName.Trim(),
                Email = email,
                PasswordHash = UserPasswordHasher.Hash(request.Password),
                Role = request.Role,
                SchoolId = school?.Id,
                SchoolName = schoolName,
                IsEmailVerified = true,
                CreatedAt = DateTime.UtcNow
            };

            await _uow.Users.AddAsync(user);
            await _uow.SaveChangesAsync();
            return ToDto(user);
        }

    }
}
