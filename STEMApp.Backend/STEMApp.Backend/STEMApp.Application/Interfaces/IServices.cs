using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using STEMApp.Application.DTOs;

namespace STEMApp.Application.Interfaces
{
    public interface IAuthService
    {
        Task<RegistrationResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> VerifyEmailAsync(VerifyEmailRequest request);
        Task ResendVerificationCodeAsync(ResendVerificationRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<UserDto> GetCurrentUserAsync(Guid userId);
        Task SendVerificationCodeToUserAsync(Guid userId);
    }

    public interface IEmailSender
    {
        Task SendVerificationCodeAsync(string email, string fullName, string code, DateTime expiresAt);
        Task SendParentLinkRequestAsync(string studentEmail, string studentFullName, string parentFullName);
    }

    public interface IKitService
    {
        Task<IReadOnlyList<KitDto>> GetAllKitsAsync();
        Task<KitDto?> GetKitByIdAsync(Guid id);
        Task<UserKitDto> ActivateKitAsync(Guid userId, ActivateKitRequest request);
        Task<IReadOnlyList<UserKitDto>> GetUserKitsAsync(Guid userId);
    }

    public interface IModelService
    {
        Task<IReadOnlyList<BuildingModelDto>> GetModelsByKitAsync(Guid kitId);
        Task<BuildingModelDetailDto?> GetModelDetailAsync(Guid modelId);
        Task<IReadOnlyList<BuildingModelDto>> GetFeaturedModelsAsync();
    }

    public interface ICourseService
    {
        Task<IReadOnlyList<CourseDto>> GetCoursesAsync(Guid? courseId = null);
        Task<CourseDetailDto?> GetCourseDetailAsync(Guid courseId);
        Task<bool> RedeemCourseAsync(Guid userId, RedeemCourseRequest request);
        Task<IReadOnlyList<LessonDto>> GetLessonsByCourseAsync(Guid courseId);
        Task<CourseDto> CreateCourseAsync(CreateCourseRequest request);
        Task<CourseDto?> UpdateCourseAsync(Guid courseId, UpdateCourseRequest request);
        Task<bool> DeleteCourseAsync(Guid courseId);
        Task<LessonDto> CreateLessonAsync(CreateLessonRequest request);
        Task<LessonDto?> UpdateLessonAsync(Guid lessonId, UpdateLessonRequest request);
        Task<bool> DeleteLessonAsync(Guid lessonId);
        Task<StudentCourseAccessDto> GrantCourseAccessAsync(Guid actingUserId, GrantCourseAccessRequest request);
        Task<bool> RevokeCourseAccessAsync(Guid actingUserId, Guid studentId, Guid courseId);
        Task<IReadOnlyList<StudentCourseAccessDto>> GetStudentCourseAccessAsync(Guid actingUserId, Guid studentId);
        Task<IReadOnlyList<CourseDto>> GetAccessibleCoursesForStudentAsync(Guid studentId);
        Task<CourseReviewDto> SubmitCourseReviewAsync(Guid reviewerId, SubmitCourseReviewRequest request);
        Task<IReadOnlyList<CourseReviewDto>> GetCourseReviewsAsync(Guid actingUserId, Guid studentId, Guid? courseId = null);
    }

    public interface IProjectService
    {
        Task<ProjectDetailDto> CreateAsync(Guid userId, CreateProjectRequest request);
        Task<ProjectDetailDto?> UpdateAsync(Guid userId, Guid projectId, UpdateProjectRequest request);
        Task<bool> DeleteAsync(Guid userId, Guid projectId);
        Task<ProjectDetailDto?> GetByIdAsync(Guid projectId, Guid? currentUserId = null);
        Task<IReadOnlyList<ProjectDto>> GetUserProjectsAsync(Guid userId);
        Task<IReadOnlyList<ProjectDto>> GetPublicProjectsAsync(int page = 1, int pageSize = 20);
        Task<ProjectDetailDto> RemixAsync(Guid userId, Guid originalProjectId);
        Task<ProjectDetailDto> AdminCreateAsync(AdminCreateProjectRequest request);
        Task<ProjectDetailDto?> AdminUpdateAsync(Guid projectId, AdminUpdateProjectRequest request);
        Task<bool> AdminDeleteAsync(Guid projectId);
    }

    public interface IProgressService
    {
        Task<ProgressDto> UpdateProgressAsync(Guid userId, UpdateProgressRequest request);
        Task<IReadOnlyList<ProgressDto>> GetUserProgressAsync(Guid userId);
        Task<UserStatsDto> GetUserStatsAsync(Guid userId);
    }

    public interface IParentRelationshipService
    {
        Task<ParentLinkRequestResponseDto> RequestLinkAsync(Guid parentUserId, ParentLinkRequestDto request);
        Task<IReadOnlyList<ParentLinkRequestResponseDto>> GetPendingRequestsForStudentAsync(Guid studentUserId);
        Task<ParentLinkRequestResponseDto> RespondToRequestAsync(Guid studentUserId, Guid requestId, RespondToParentLinkRequest request);
        Task<IReadOnlyList<ChildSummaryDto>> GetChildrenAsync(Guid parentUserId);
    }
}
