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
    public sealed class SchoolService : ISchoolService
    {
        private readonly IUnitOfWork _uow;
        private readonly IAuthService _authService;

        public SchoolService(IUnitOfWork uow, IAuthService authService)
        {
            _uow = uow;
            _authService = authService;
        }

        // ---------------------------------------------------------------- Public / anonymous access

        public async Task<IReadOnlyList<PublicSchoolDto>> GetPublicSchoolsAsync()
        {
            var schools = await _uow.Schools.GetAllAsync();
            return schools
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .Select(s => new PublicSchoolDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Address = s.Address
                })
                .ToArray();
        }

        // ---------------------------------------------------------------- Admin/SuperAdmin school CRUD

        public async Task<IReadOnlyList<SchoolDto>> GetSchoolsAsync(Guid actingAdminId)
        {
            var actingUser = await GetRequiredUserAsync(actingAdminId);
            EnsureTopAdmin(actingUser);

            var schools = await _uow.Schools.GetAllAsync();
            var result = new List<SchoolDto>();
            foreach (var school in schools.OrderBy(s => s.Name))
                result.Add(await ToSchoolDtoAsync(school));
            return result;
        }

        public async Task<SchoolDto> CreateSchoolAsync(CreateSchoolRequest request, Guid actingAdminId)
        {
            var actingUser = await GetRequiredUserAsync(actingAdminId);
            EnsureTopAdmin(actingUser);

            var name = request.Name.Trim();

            // Detect an existing school with a similar name (case-insensitive, whitespace-normalized,
            // common-abbreviation-aware, fuzzy match) and reuse its school_id instead of creating
            // a duplicate. Exact-name collisions are treated as the same school as well.
            var allSchools = await _uow.Schools.GetAllAsync();
            var matchingSchool = allSchools.FirstOrDefault(s => SchoolNameMatcher.AreSimilar(s.Name, name));
            if (matchingSchool != null)
                return await ToSchoolDtoAsync(matchingSchool);

            var school = new School
            {
                Name = name,
                Address = request.Address?.Trim(),
                IsActive = true
            };

            await _uow.Schools.AddAsync(school);
            await _uow.SaveChangesAsync();
            return await ToSchoolDtoAsync(school);
        }

        public async Task<SchoolDto?> UpdateSchoolAsync(Guid schoolId, UpdateSchoolRequest request, Guid actingAdminId)
        {
            var actingUser = await GetRequiredUserAsync(actingAdminId);
            EnsureTopAdmin(actingUser);

            var school = await _uow.Schools.GetByIdAsync(schoolId);
            if (school == null) return null;

            if (!string.IsNullOrWhiteSpace(request.Name))
                school.Name = request.Name.Trim();
            if (request.Address != null)
                school.Address = request.Address.Trim();
            if (request.IsActive.HasValue)
                school.IsActive = request.IsActive.Value;

            school.UpdatedAt = DateTime.UtcNow;
            await _uow.Schools.UpdateAsync(school);
            await _uow.SaveChangesAsync();
            return await ToSchoolDtoAsync(school);
        }

        public async Task<bool> DeleteSchoolAsync(Guid schoolId, Guid actingAdminId)
        {
            var actingUser = await GetRequiredUserAsync(actingAdminId);
            EnsureTopAdmin(actingUser);

            var school = await _uow.Schools.GetByIdAsync(schoolId);
            if (school == null) return false;

            var membersCount = await _uow.Users.CountAsync(u => u.SchoolId == schoolId);
            if (membersCount > 0)
                throw new InvalidOperationException("Cannot delete a school that still has assigned users.");

            await _uow.Schools.DeleteAsync(school);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<SchoolDto> AssignSchoolAdminAsync(Guid schoolId, AssignSchoolAdminRequest request, Guid actingAdminId)
        {
            var actingUser = await GetRequiredUserAsync(actingAdminId);
            EnsureTopAdmin(actingUser);

            var school = await _uow.Schools.GetByIdAsync(schoolId)
                ?? throw new KeyNotFoundException("School not found.");

            var schoolAdmin = await _uow.Users.GetByIdAsync(request.SchoolAdminUserId)
                ?? throw new KeyNotFoundException("User not found.");

            if (schoolAdmin.Role != UserRole.SchoolAdmin)
                throw new InvalidOperationException("The selected user is not a SchoolAdmin account.");

            schoolAdmin.SchoolId = school.Id;
            schoolAdmin.SchoolName = school.Name;
            await _uow.Users.UpdateAsync(schoolAdmin);
            await _uow.SaveChangesAsync();

            return await ToSchoolDtoAsync(school);
        }

        // ---------------------------------------------------------------- Shared read access (scoped)

        public async Task<SchoolDto?> GetSchoolAsync(Guid schoolId, Guid actingUserId)
        {
            var actingUser = await GetRequiredUserAsync(actingUserId);
            var school = await _uow.Schools.GetByIdAsync(schoolId);
            if (school == null) return null;

            EnsureSchoolAccess(actingUser, schoolId);
            return await ToSchoolDtoAsync(school);
        }

        public async Task<IReadOnlyList<AdminUserListItemDto>> GetSchoolStudentsAsync(Guid schoolId, Guid actingUserId)
        {
            var actingUser = await GetRequiredUserAsync(actingUserId);
            EnsureSchoolAccess(actingUser, schoolId);

            var students = await _uow.Users.FindAsync(u => u.Role == UserRole.Student && u.SchoolId == schoolId);
            return students.OrderBy(u => u.FullName).Select(ToListItemDto).ToArray();
        }

        public async Task<IReadOnlyList<AdminUserListItemDto>> GetSchoolTeachersAsync(Guid schoolId, Guid actingUserId)
        {
            var actingUser = await GetRequiredUserAsync(actingUserId);
            EnsureSchoolAccess(actingUser, schoolId);

            var teachers = await _uow.Users.FindAsync(u => u.Role == UserRole.Teacher && u.SchoolId == schoolId);
            return teachers.OrderBy(u => u.FullName).Select(ToListItemDto).ToArray();
        }

        public async Task<SchoolAdminDashboardDto> GetSchoolAdminDashboardAsync(Guid actingUserId)
        {
            var actingUser = await GetRequiredUserAsync(actingUserId);
            if (actingUser.Role != UserRole.SchoolAdmin)
                throw new UnauthorizedAccessException("Only a SchoolAdmin can view this dashboard.");

            var schoolId = RequireSchoolAdminSchoolId(actingUser);
            var school = await _uow.Schools.GetByIdAsync(schoolId)
                ?? throw new KeyNotFoundException("Assigned school not found.");

            var students = await _uow.Users.FindAsync(u => u.Role == UserRole.Student && u.SchoolId == schoolId);
            var teachers = await _uow.Users.FindAsync(u => u.Role == UserRole.Teacher && u.SchoolId == schoolId);
            var assignments = await _uow.TeacherStudentAssignments.FindAsync(a => a.SchoolId == schoolId);

            return new SchoolAdminDashboardDto
            {
                SchoolId = school.Id,
                SchoolName = school.Name,
                TotalStudents = students.Count,
                TotalTeachers = teachers.Count,
                TotalAssignments = assignments.Count,
                Students = students.OrderBy(u => u.FullName).Select(ToListItemDto).ToArray(),
                Teachers = teachers.OrderBy(u => u.FullName).Select(ToListItemDto).ToArray()
            };
        }

        // ---------------------------------------------------------------- Teacher-student assignment

        public async Task<TeacherStudentAssignmentDto> AssignTeacherToStudentAsync(AssignTeacherToStudentRequest request, Guid actingUserId)
        {
            var actingUser = await GetRequiredUserAsync(actingUserId);

            var student = await _uow.Users.GetByIdAsync(request.StudentId)
                ?? throw new KeyNotFoundException("Student account not found.");
            if (student.Role != UserRole.Student)
                throw new InvalidOperationException("Only student accounts can be assigned a teacher.");
            if (student.SchoolId == null)
                throw new InvalidOperationException("This student is not assigned to a school.");

            var teacher = await _uow.Users.GetByIdAsync(request.TeacherId)
                ?? throw new KeyNotFoundException("Teacher account not found.");
            if (teacher.Role != UserRole.Teacher)
                throw new InvalidOperationException("Only teacher accounts can be assigned to a student.");

            EnsureSchoolAccess(actingUser, student.SchoolId.Value);

            if (teacher.SchoolId != student.SchoolId)
                throw new InvalidOperationException("The teacher must belong to the same school as the student.");

            var existing = (await _uow.TeacherStudentAssignments.FindAsync(a =>
                a.StudentId == request.StudentId && a.TeacherId == request.TeacherId)).FirstOrDefault();

            if (existing != null)
            {
                existing.Subject = request.Subject?.Trim();
                existing.AssignedAt = DateTime.UtcNow;
                existing.UpdatedAt = DateTime.UtcNow;
                await _uow.TeacherStudentAssignments.UpdateAsync(existing);
            }
            else
            {
                existing = new TeacherStudentAssignment
                {
                    SchoolId = student.SchoolId.Value,
                    StudentId = student.Id,
                    TeacherId = teacher.Id,
                    Subject = request.Subject?.Trim(),
                    AssignedByUserId = actingUserId,
                    AssignedAt = DateTime.UtcNow
                };
                await _uow.TeacherStudentAssignments.AddAsync(existing);
            }

            // Keep the simple primary-teacher link (User.TeacherId) in sync when no subject is specified.
            if (string.IsNullOrWhiteSpace(request.Subject))
            {
                student.TeacherId = teacher.Id;
                await _uow.Users.UpdateAsync(student);
            }

            await _uow.SaveChangesAsync();

            return new TeacherStudentAssignmentDto
            {
                Id = existing.Id,
                SchoolId = existing.SchoolId,
                StudentId = existing.StudentId,
                StudentName = student.FullName,
                TeacherId = existing.TeacherId,
                TeacherName = teacher.FullName,
                Subject = existing.Subject,
                AssignedAt = existing.AssignedAt
            };
        }

        // ---------------------------------------------------------------- Student management

        /// <summary>
        /// Adds a new student account scoped to the acting user's school.
        /// A SchoolAdmin's school_id is applied automatically. Admin/SuperAdmin must not
        /// be used for this; school-scoped student creation is a SchoolAdmin responsibility.
        /// </summary>
        public async Task<AdminUserListItemDto> AddStudentAsync(AddStudentRequest request, Guid actingUserId)
        {
            var actingUser = await GetRequiredUserAsync(actingUserId);
            if (actingUser.Role != UserRole.SchoolAdmin)
                throw new UnauthorizedAccessException("Only a SchoolAdmin can add students to a school.");

            var schoolId = RequireSchoolAdminSchoolId(actingUser);
            var school = await _uow.Schools.GetByIdAsync(schoolId)
                ?? throw new KeyNotFoundException("Assigned school not found.");

            var email = request.Email.Trim().ToLowerInvariant();
            var existing = await _uow.Users.FindAsync(u => u.Email == email);
            if (existing.Count > 0)
                throw new InvalidOperationException("A user with this email already exists.");

            var student = new User
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName.Trim(),
                Email = email,
                PasswordHash = UserPasswordHasher.Hash(request.Password),
                PhoneNumber = request.PhoneNumber,
                Age = request.Age,
                Role = UserRole.Student,
                SchoolId = school.Id,
                SchoolName = school.Name,
                IsEmailVerified = true,
                ParentalConsentGiven = true,
                CreatedAt = DateTime.UtcNow
            };

            await _uow.Users.AddAsync(student);
            await _uow.SaveChangesAsync();
            return ToListItemDto(student);
        }

        /// <summary>
        /// Adds a new teacher account scoped to the acting SchoolAdmin's school. The teacher
        /// is immediately visible via <see cref="GetMySchoolTeachersAsync"/> and
        /// <see cref="GetSchoolTeachersAsync"/> for assignment to students of the same school.
        /// </summary>
        public async Task<AdminUserListItemDto> AddTeacherAsync(AddTeacherRequest request, Guid actingUserId)
        {
            var actingUser = await GetRequiredUserAsync(actingUserId);
            if (actingUser.Role != UserRole.SchoolAdmin)
                throw new UnauthorizedAccessException("Only a SchoolAdmin can add teachers to a school.");

            var schoolId = RequireSchoolAdminSchoolId(actingUser);
            var school = await _uow.Schools.GetByIdAsync(schoolId)
                ?? throw new KeyNotFoundException("Assigned school not found.");

            var email = request.Email.Trim().ToLowerInvariant();
            var existing = await _uow.Users.FindAsync(u => u.Email == email);
            if (existing.Count > 0)
                throw new InvalidOperationException("A user with this email already exists.");

            var teacher = new User
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName.Trim(),
                Email = email,
                PasswordHash = UserPasswordHasher.Hash(request.Password),
                PhoneNumber = request.PhoneNumber,
                Role = UserRole.Teacher,
                SchoolId = school.Id,
                SchoolName = school.Name,
                IsEmailVerified = true,
               // IsEmailVerified = false, change it when you want to implement it
                CreatedAt = DateTime.UtcNow
            };

            await _uow.Users.AddAsync(teacher);
            await _uow.SaveChangesAsync();
            await _authService.SendVerificationCodeToUserAsync(teacher.Id);
            return ToListItemDto(teacher);
        }

        /// <summary>
        /// Deletes a teacher belonging to the acting SchoolAdmin's own school. Removes any
        /// teacher-student assignment records and clears the simple primary-teacher link
        /// (User.TeacherId) on affected students before deleting the account.
        /// </summary>
        public async Task<bool> DeleteTeacherAsync(Guid teacherId, Guid actingUserId)
        {
            var actingUser = await GetRequiredUserAsync(actingUserId);
            if (actingUser.Role != UserRole.SchoolAdmin)
                throw new UnauthorizedAccessException("Only a SchoolAdmin can delete teachers from a school.");

            var teacher = await _uow.Users.GetByIdAsync(teacherId);
            if (teacher == null) return false;

            if (teacher.Role != UserRole.Teacher)
                throw new InvalidOperationException("The selected account is not a teacher account.");

            var schoolId = RequireSchoolAdminSchoolId(actingUser);
            if (teacher.SchoolId != schoolId)
                throw new UnauthorizedAccessException("You can only delete teachers belonging to your own school.");

            var assignments = await _uow.TeacherStudentAssignments.FindAsync(a => a.TeacherId == teacherId);
            foreach (var assignment in assignments)
                await _uow.TeacherStudentAssignments.DeleteAsync(assignment);

            var assignedStudents = await _uow.Users.FindAsync(u => u.TeacherId == teacherId);
            foreach (var student in assignedStudents)
            {
                student.TeacherId = null;
                await _uow.Users.UpdateAsync(student);
            }

            await _uow.Users.DeleteAsync(teacher);
            await _uow.SaveChangesAsync();
            return true;
        }

        /// <summary>Teachers belonging to the acting user's own school (SchoolAdmin or Teacher), for populating assignment dropdowns.</summary>
        public async Task<IReadOnlyList<AdminUserListItemDto>> GetMySchoolTeachersAsync(Guid actingUserId)
        {
            var actingUser = await GetRequiredUserAsync(actingUserId);
            if (actingUser.Role != UserRole.SchoolAdmin && actingUser.Role != UserRole.Teacher)
                throw new UnauthorizedAccessException("Only a SchoolAdmin or Teacher can view their school's teachers.");

            var schoolId = actingUser.Role == UserRole.SchoolAdmin
                ? RequireSchoolAdminSchoolId(actingUser)
                : actingUser.SchoolId ?? throw new InvalidOperationException("This teacher has not been assigned to a school yet.");

            var teachers = await _uow.Users.FindAsync(u => u.Role == UserRole.Teacher && u.SchoolId == schoolId);
            return teachers.OrderBy(u => u.FullName).Select(ToListItemDto).ToArray();
        }

        /// <summary>Students belonging to the acting SchoolAdmin's own school, for populating assignment lists.</summary>
        public async Task<IReadOnlyList<AdminUserListItemDto>> GetMySchoolStudentsAsync(Guid actingUserId)
        {
            var actingUser = await GetRequiredUserAsync(actingUserId);
            if (actingUser.Role != UserRole.SchoolAdmin)
                throw new UnauthorizedAccessException("Only a SchoolAdmin can view their school's students.");

            var schoolId = RequireSchoolAdminSchoolId(actingUser);
            var students = await _uow.Users.FindAsync(u => u.Role == UserRole.Student && u.SchoolId == schoolId);
            return students.OrderBy(u => u.FullName).Select(ToListItemDto).ToArray();
        }

        public async Task<bool> RemoveTeacherAssignmentAsync(Guid assignmentId, Guid actingUserId)
        {
            var actingUser = await GetRequiredUserAsync(actingUserId);
            var assignment = await _uow.TeacherStudentAssignments.GetByIdAsync(assignmentId);
            if (assignment == null) return false;

            EnsureSchoolAccess(actingUser, assignment.SchoolId);

            await _uow.TeacherStudentAssignments.DeleteAsync(assignment);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<IReadOnlyList<TeacherStudentAssignmentDto>> GetStudentTeacherAssignmentsAsync(Guid studentId, Guid actingUserId)
        {
            var actingUser = await GetRequiredUserAsync(actingUserId);
            var student = await _uow.Users.GetByIdAsync(studentId)
                ?? throw new KeyNotFoundException("Student account not found.");

            if (student.SchoolId.HasValue)
                EnsureSchoolAccess(actingUser, student.SchoolId.Value);
            else if (actingUser.Role != UserRole.Admin && actingUser.Role != UserRole.SuperAdmin)
                throw new UnauthorizedAccessException("You are not authorized to view this student's assignments.");

            var assignments = await _uow.TeacherStudentAssignments.FindAsync(a => a.StudentId == studentId);
            var result = new List<TeacherStudentAssignmentDto>();
            foreach (var assignment in assignments.OrderByDescending(a => a.AssignedAt))
            {
                var teacher = await _uow.Users.GetByIdAsync(assignment.TeacherId);
                result.Add(new TeacherStudentAssignmentDto
                {
                    Id = assignment.Id,
                    SchoolId = assignment.SchoolId,
                    StudentId = assignment.StudentId,
                    StudentName = student.FullName,
                    TeacherId = assignment.TeacherId,
                    TeacherName = teacher?.FullName ?? "Unknown",
                    Subject = assignment.Subject,
                    AssignedAt = assignment.AssignedAt
                });
            }
            return result;
        }

        // ---------------------------------------------------------------- Helpers

        private async Task<User> GetRequiredUserAsync(Guid userId)
        {
            return await _uow.Users.GetByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found.");
        }

        private static void EnsureTopAdmin(User actingUser)
        {
            if (actingUser.Role != UserRole.Admin && actingUser.Role != UserRole.SuperAdmin)
                throw new UnauthorizedAccessException("Only Admin or SuperAdmin can manage schools.");
        }

        /// <summary>
        /// Admin/SuperAdmin may access any school. A SchoolAdmin may only access their own
        /// assigned school. Any other role is rejected.
        /// </summary>
        private static void EnsureSchoolAccess(User actingUser, Guid schoolId)
        {
            if (actingUser.Role == UserRole.Admin || actingUser.Role == UserRole.SuperAdmin)
                return;

            if (actingUser.Role != UserRole.SchoolAdmin)
                throw new UnauthorizedAccessException("You are not authorized to access school data.");

            var assignedSchoolId = RequireSchoolAdminSchoolId(actingUser);
            if (assignedSchoolId != schoolId)
                throw new UnauthorizedAccessException("You can only access data belonging to your own school.");
        }

        private static Guid RequireSchoolAdminSchoolId(User schoolAdmin)
        {
            if (schoolAdmin.SchoolId == null)
                throw new InvalidOperationException("This school administrator has not been assigned to a school yet.");
            return schoolAdmin.SchoolId.Value;
        }

        private async Task<SchoolDto> ToSchoolDtoAsync(School school)
        {
            var studentCount = await _uow.Users.CountAsync(u => u.Role == UserRole.Student && u.SchoolId == school.Id);
            var teacherCount = await _uow.Users.CountAsync(u => u.Role == UserRole.Teacher && u.SchoolId == school.Id);
            var schoolAdmin = (await _uow.Users.FindAsync(u => u.Role == UserRole.SchoolAdmin && u.SchoolId == school.Id))
                .FirstOrDefault();

            return new SchoolDto
            {
                Id = school.Id,
                Name = school.Name,
                Address = school.Address,
                IsActive = school.IsActive,
                StudentCount = studentCount,
                TeacherCount = teacherCount,
                SchoolAdminId = schoolAdmin?.Id,
                SchoolAdminName = schoolAdmin?.FullName,
                CreatedAt = school.CreatedAt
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
