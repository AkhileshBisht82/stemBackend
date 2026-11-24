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
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _uow;
        private readonly IAuthService _authService;
        private readonly IProgressService _progressService;
        private readonly IProjectService _projectService;
        private readonly IKitService _kitService;
        private readonly ICourseService _courseService;

        public DashboardService(
            IUnitOfWork uow,
            IAuthService authService,
            IProgressService progressService,
            IProjectService projectService,
            IKitService kitService,
            ICourseService courseService)
        {
            _uow = uow;
            _authService = authService;
            _progressService = progressService;
            _projectService = projectService;
            _kitService = kitService;
            _courseService = courseService;
        }

        public async Task<StudentDashboardDto> GetStudentDashboardAsync(Guid studentId)
        {
            return new StudentDashboardDto
            {
                Student = await _authService.GetCurrentUserAsync(studentId),
                Stats = await _progressService.GetUserStatsAsync(studentId),
                RecentProgress = await GetRecentProgressAsync(studentId),
                Projects = await _projectService.GetUserProjectsAsync(studentId),
                Kits = await _kitService.GetUserKitsAsync(studentId),
                Courses = await _courseService.GetAccessibleCoursesForStudentAsync(studentId)
            };
        }

        public async Task<StudentDashboardDto> GetStudentDashboardAsync(Guid requesterId, Guid studentId)
        {
            var requester = await _uow.Users.GetByIdAsync(requesterId)
                ?? throw new KeyNotFoundException("Requesting account not found.");

            var student = await _uow.Users.GetByIdAsync(studentId);
            if (student == null || student.Role != UserRole.student)
                throw new KeyNotFoundException("Student account not found.");

            var isAuthorized = requesterId == studentId;

            if (!isAuthorized && requester.Role == UserRole.Parent)
                isAuthorized = student.ParentId == requesterId;

            if (!isAuthorized && requester.Role == UserRole.Teacher)
            {
                isAuthorized = student.TeacherId == requesterId;
                if (!isAuthorized)
                {
                    var classrooms = await _uow.Classrooms.FindAsync(classroom => classroom.TeacherId == requesterId);
                    foreach (var classroom in classrooms)
                    {
                        var memberships = await _uow.ClassroomStudents.FindAsync(item =>
                            item.ClassroomId == classroom.Id && item.StudentId == studentId);
                        if (memberships.Count > 0)
                        {
                            isAuthorized = true;
                            break;
                        }
                    }
                }
            }

            if (!isAuthorized)
                throw new UnauthorizedAccessException("You are not authorized to view this student's dashboard.");

            return await GetStudentDashboardAsync(studentId);
        }

        public async Task<ParentDashboardDto> GetParentDashboardAsync(Guid parentId)
        {
            var children = await _uow.Users.FindAsync(user => user.ParentId == parentId && user.Role == UserRole.student);
            var summaries = new List<StudentDashboardSummaryDto>();
            foreach (var child in children.OrderBy(user => user.FullName))
                summaries.Add(await GetStudentSummaryAsync(child));

            return new ParentDashboardDto { Children = summaries };
        }

        public async Task<TeacherDashboardDto> GetTeacherDashboardAsync(Guid teacherId)
        {
            var classrooms = await _uow.Classrooms.FindAsync(classroom => classroom.TeacherId == teacherId);
            var classroomDtos = new List<TeacherClassroomDto>();
            var studentsById = new Dictionary<Guid, StudentDashboardSummaryDto>();

            foreach (var classroom in classrooms.OrderBy(item => item.Name))
            {
                var memberships = await _uow.ClassroomStudents.FindAsync(item => item.ClassroomId == classroom.Id);
                var studentSummaries = new List<StudentDashboardSummaryDto>();
                foreach (var membership in memberships)
                {
                    var student = await _uow.Users.GetByIdAsync(membership.StudentId);
                    if (student == null || student.Role != UserRole.student)
                        continue;

                    var summary = await GetStudentSummaryAsync(student);
                    studentSummaries.Add(summary);
                    studentsById.TryAdd(student.Id, summary);
                }

                classroomDtos.Add(new TeacherClassroomDto
                {
                    Id = classroom.Id,
                    Name = classroom.Name,
                    Students = studentSummaries
                });
            }

            return new TeacherDashboardDto
            {
                ClassroomCount = classroomDtos.Count,
                StudentCount = studentsById.Count,
                CompletedLessons = studentsById.Values.Sum(student => student.Stats.LessonsCompleted),
                Classrooms = classroomDtos
            };
        }

        public async Task<TeacherClassroomDto> CreateClassroomAsync(Guid teacherId, CreateClassroomRequest request)
        {
            var name = request.Name.Trim();
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Classroom name is required.");

            var classroom = new Classroom { TeacherId = teacherId, Name = name };
            await _uow.Classrooms.AddAsync(classroom);
            await _uow.SaveChangesAsync();

            return new TeacherClassroomDto { Id = classroom.Id, Name = classroom.Name };
        }

        public async Task<TeacherClassroomDto> EnrollStudentAsync(Guid teacherId, Guid classroomId, EnrollStudentRequest request)
        {
            var classroom = await _uow.Classrooms.GetByIdAsync(classroomId);
            if (classroom == null || classroom.TeacherId != teacherId)
                throw new KeyNotFoundException("Classroom not found.");

            var normalizedEmail = request.Email.Trim().ToLowerInvariant();
            var users = await _uow.Users.FindAsync(user => user.Email.ToLower() == normalizedEmail);
            var student = users.FirstOrDefault(user => user.Role == UserRole.student)
                ?? throw new KeyNotFoundException("Student account not found.");

            var existing = await _uow.ClassroomStudents.FindAsync(item =>
                item.ClassroomId == classroomId && item.StudentId == student.Id);
            if (existing.Count == 0)
            {
                await _uow.ClassroomStudents.AddAsync(new ClassroomStudent
                {
                    ClassroomId = classroomId,
                    StudentId = student.Id
                });
                await _uow.SaveChangesAsync();
            }

            var summary = await GetStudentSummaryAsync(student);
            return new TeacherClassroomDto
            {
                Id = classroom.Id,
                Name = classroom.Name,
                Students = new[] { summary }
            };
        }

        public async Task LinkParentAsync(Guid studentId, LinkParentRequest request)
        {
            var student = await _uow.Users.GetByIdAsync(studentId)
                ?? throw new KeyNotFoundException("Student account not found.");
            if (student.Role != UserRole.student)
                throw new InvalidOperationException("Only student accounts can link a parent.");

            var parent = await _uow.Users.GetByIdAsync(request.ParentId)
                ?? throw new KeyNotFoundException("Parent account not found.");
            if (parent.Role != UserRole.Parent)
                throw new ArgumentException("The selected account is not a parent account.");
            if (student.ParentId.HasValue && student.ParentId != parent.Id)
                throw new InvalidOperationException("A parent is already linked to this student.");

            student.ParentId = parent.Id;
            student.ParentalConsentGiven = true;
            await _uow.Users.UpdateAsync(student);

            var existingRelationships = await _uow.ParentStudentRelationships.FindAsync(
                r => r.ParentUserId == parent.Id && r.StudentUserId == student.Id);
            var relationship = existingRelationships.FirstOrDefault();
            if (relationship == null)
            {
                await _uow.ParentStudentRelationships.AddAsync(new ParentStudentRelationship
                {
                    ParentUserId = parent.Id,
                    StudentUserId = student.Id,
                    Status = RelationshipStatus.Active,
                    RequestedAt = DateTime.UtcNow,
                    RespondedAt = DateTime.UtcNow
                });
            }
            else if (relationship.Status != RelationshipStatus.Active)
            {
                relationship.Status = RelationshipStatus.Active;
                relationship.RespondedAt = DateTime.UtcNow;
                await _uow.ParentStudentRelationships.UpdateAsync(relationship);
            }

            await _uow.SaveChangesAsync();
        }

        private async Task<StudentDashboardSummaryDto> GetStudentSummaryAsync(User student)
        {
            return new StudentDashboardSummaryDto
            {
                Student = await _authService.GetCurrentUserAsync(student.Id),
                Stats = await _progressService.GetUserStatsAsync(student.Id),
                RecentProgress = await GetRecentProgressAsync(student.Id)
            };
        }

        private async Task<IReadOnlyList<ProgressDto>> GetRecentProgressAsync(Guid studentId)
        {
            var progress = await _progressService.GetUserProgressAsync(studentId);
            return progress.OrderByDescending(item => item.UpdatedAt).Take(5).ToList();
        }
    }
}
