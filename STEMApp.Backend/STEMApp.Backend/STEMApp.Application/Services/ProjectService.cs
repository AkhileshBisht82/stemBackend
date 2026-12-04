using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Entities;
using STEMApp.Core.Interfaces;

namespace STEMApp.Application.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IUnitOfWork _uow;

        public ProjectService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ProjectDetailDto> CreateAsync(Guid userId, CreateProjectRequest request)
        {
            var project = new Project
            {
                UserId = userId,
                KitId = request.KitId,
                BuildingModelId = request.BuildingModelId,
                Title = request.Title,
                Description = request.Description,
                Mode = request.Mode,
                BlocksJson = request.BlocksJson,
                Bytecode = request.Bytecode,
                ThumbnailUrl = request.ThumbnailUrl,
                IsPublic = request.IsPublic
            };

            await _uow.Projects.AddAsync(project);
            await _uow.SaveChangesAsync();

            return await MapToDetailDto(project);
        }

        public async Task<ProjectDetailDto?> UpdateAsync(Guid userId, Guid projectId, UpdateProjectRequest request)
        {
            var project = await _uow.Projects.GetByIdAsync(projectId);
            if (project == null || project.UserId != userId)
                return null;

            if (request.Title != null) project.Title = request.Title;
            if (request.Description != null) project.Description = request.Description;
            if (request.BlocksJson != null) project.BlocksJson = request.BlocksJson;
            if (request.Bytecode != null) project.Bytecode = request.Bytecode;
            if (request.ThumbnailUrl != null) project.ThumbnailUrl = request.ThumbnailUrl;
            if (request.IsPublic.HasValue) project.IsPublic = request.IsPublic.Value;

            project.UpdatedAt = DateTime.UtcNow;
            await _uow.Projects.UpdateAsync(project);
            await _uow.SaveChangesAsync();

            return await MapToDetailDto(project);
        }

        public async Task<bool> DeleteAsync(Guid userId, Guid projectId)
        {
            var project = await _uow.Projects.GetByIdAsync(projectId);
            if (project == null || project.UserId != userId)
                return false;

            await _uow.Projects.DeleteAsync(project);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<ProjectDetailDto?> GetByIdAsync(Guid projectId, Guid? currentUserId = null)
        {
            var project = await _uow.Projects.GetByIdAsync(projectId);
            if (project == null) return null;

            // Only owner or public projects
            if (!project.IsPublic && project.UserId != currentUserId)
                return null;

            return await MapToDetailDto(project);
        }

        public async Task<IReadOnlyList<ProjectDto>> GetUserProjectsAsync(Guid userId)
        {
            var projects = await _uow.Projects.FindAsync(p => p.UserId == userId);
            var result = new List<ProjectDto>();
            foreach (var p in projects.OrderByDescending(p => p.CreatedAt))
            {
                result.Add(await MapToDto(p));
            }
            return result;
        }

        public async Task<IReadOnlyList<ProjectDto>> GetPublicProjectsAsync(int page = 1, int pageSize = 20)
        {
            var projects = await _uow.Projects.FindAsync(p => p.IsPublic);
            var paged = projects.OrderByDescending(p => p.CreatedAt)
                                .Skip((page - 1) * pageSize)
                                .Take(pageSize);

            var result = new List<ProjectDto>();
            foreach (var p in paged)
            {
                result.Add(await MapToDto(p));
            }
            return result;
        }

        public async Task<ProjectDetailDto> RemixAsync(Guid userId, Guid originalProjectId)
        {
            var original = await _uow.Projects.GetByIdAsync(originalProjectId)
                ?? throw new KeyNotFoundException("Original project not found.");

            if (!original.IsPublic && original.UserId != userId)
                throw new UnauthorizedAccessException("Cannot remix a private project.");

            var remix = new Project
            {
                UserId = userId,
                KitId = original.KitId,
                BuildingModelId = original.BuildingModelId,
                Title = original.Title + " (Remix)",
                Description = original.Description,
                Mode = original.Mode,
                BlocksJson = original.BlocksJson,
                Bytecode = original.Bytecode,
                ThumbnailUrl = original.ThumbnailUrl,
                IsPublic = false,
                OriginalProjectId = original.Id
            };

            original.RemixCount++;
            await _uow.Projects.UpdateAsync(original);
            await _uow.Projects.AddAsync(remix);
            await _uow.SaveChangesAsync();

            return await MapToDetailDto(remix);
        }

        private async Task<ProjectDto> MapToDto(Project p)
        {
            var user = await _uow.Users.GetByIdAsync(p.UserId);
            return new ProjectDto
            {
                Id = p.Id,
                UserId = p.UserId,
                UserName = user?.FullName ?? "Unknown",
                Title = p.Title,
                Description = p.Description,
                Mode = p.Mode,
                ThumbnailUrl = p.ThumbnailUrl,
                IsPublic = p.IsPublic,
                LikeCount = p.LikeCount,
                RemixCount = p.RemixCount,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            };
        }

        private async Task<ProjectDetailDto> MapToDetailDto(Project p)
        {
            var basic = await MapToDto(p);
            return new ProjectDetailDto
            {
                Id = basic.Id,
                UserId = basic.UserId,
                UserName = basic.UserName,
                Title = basic.Title,
                Description = basic.Description,
                Mode = basic.Mode,
                ThumbnailUrl = basic.ThumbnailUrl,
                IsPublic = basic.IsPublic,
                LikeCount = basic.LikeCount,
                RemixCount = basic.RemixCount,
                CreatedAt = basic.CreatedAt,
                UpdatedAt = basic.UpdatedAt,
                BlocksJson = p.BlocksJson,
                Bytecode = p.Bytecode,
                KitId = p.KitId,
                BuildingModelId = p.BuildingModelId,
                OriginalProjectId = p.OriginalProjectId
            };
        }

        public async Task<ProjectDetailDto> AdminCreateAsync(AdminCreateProjectRequest request)
        {
            var student = await _uow.Users.GetByIdAsync(request.StudentId)
                ?? throw new KeyNotFoundException("Student account not found.");
            if (student.Role != Core.Enums.UserRole.Student)
                throw new InvalidOperationException("Projects can only be assigned to student accounts.");

            var project = new Project
            {
                UserId = request.StudentId,
                KitId = request.KitId,
                BuildingModelId = request.BuildingModelId,
                Title = request.Title,
                Description = request.Description,
                Mode = request.Mode,
                BlocksJson = request.BlocksJson,
                Bytecode = request.Bytecode,
                ThumbnailUrl = request.ThumbnailUrl,
                IsPublic = request.IsPublic
            };

            await _uow.Projects.AddAsync(project);
            await _uow.SaveChangesAsync();

            return await MapToDetailDto(project);
        }

        public async Task<ProjectDetailDto?> AdminUpdateAsync(Guid projectId, AdminUpdateProjectRequest request)
        {
            var project = await _uow.Projects.GetByIdAsync(projectId);
            if (project == null) return null;

            if (request.Title != null) project.Title = request.Title;
            if (request.Description != null) project.Description = request.Description;
            if (request.BlocksJson != null) project.BlocksJson = request.BlocksJson;
            if (request.Bytecode != null) project.Bytecode = request.Bytecode;
            if (request.ThumbnailUrl != null) project.ThumbnailUrl = request.ThumbnailUrl;
            if (request.IsPublic.HasValue) project.IsPublic = request.IsPublic.Value;

            project.UpdatedAt = DateTime.UtcNow;
            await _uow.Projects.UpdateAsync(project);
            await _uow.SaveChangesAsync();

            return await MapToDetailDto(project);
        }

        public async Task<bool> AdminDeleteAsync(Guid projectId)
        {
            var project = await _uow.Projects.GetByIdAsync(projectId);
            if (project == null) return false;

            await _uow.Projects.DeleteAsync(project);
            await _uow.SaveChangesAsync();
            return true;
        }
    }
}
