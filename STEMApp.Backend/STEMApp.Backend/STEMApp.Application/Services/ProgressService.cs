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
    public class ProgressService : IProgressService
    {
        private readonly IUnitOfWork _uow;

        public ProgressService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ProgressDto> UpdateProgressAsync(Guid userId, UpdateProgressRequest request)
        {
            UserProgress? progress = null;

            if (request.Type == ProgressType.ModelBuild && request.BuildingModelId.HasValue)
            {
                var existing = await _uow.UserProgresses.FindAsync(p =>
                    p.UserId == userId && p.BuildingModelId == request.BuildingModelId && p.Type == ProgressType.ModelBuild);
                progress = existing.FirstOrDefault();
            }
            else if (request.Type == ProgressType.Lesson && request.LessonId.HasValue)
            {
                var existing = await _uow.UserProgresses.FindAsync(p =>
                    p.UserId == userId && p.LessonId == request.LessonId && p.Type == ProgressType.Lesson);
                progress = existing.FirstOrDefault();
            }
            else if (request.Type == ProgressType.Course && request.CourseId.HasValue)
            {
                var existing = await _uow.UserProgresses.FindAsync(p =>
                    p.UserId == userId && p.CourseId == request.CourseId && p.Type == ProgressType.Course);
                progress = existing.FirstOrDefault();
            }

            if (progress == null)
            {
                progress = new UserProgress
                {
                    UserId = userId,
                    Type = request.Type,
                    BuildingModelId = request.BuildingModelId,
                    CourseId = request.CourseId,
                    LessonId = request.LessonId
                };
                await _uow.UserProgresses.AddAsync(progress);
            }

            progress.CompletedSteps = request.CompletedSteps;
            progress.TotalSteps = request.TotalSteps;
            progress.Percentage = request.TotalSteps > 0
                ? Math.Round((decimal)request.CompletedSteps / request.TotalSteps * 100, 2)
                : 0;
            progress.TimeSpentSeconds += request.TimeSpentSeconds;
            progress.IsCompleted = request.IsCompleted;
            if (request.IsCompleted && progress.CompletedAt == null)
                progress.CompletedAt = DateTime.UtcNow;

            progress.UpdatedAt = DateTime.UtcNow;
            await _uow.UserProgresses.UpdateAsync(progress);
            await _uow.SaveChangesAsync();

            return await MapToDto(progress);
        }

        public async Task<IReadOnlyList<ProgressDto>> GetUserProgressAsync(Guid userId)
        {
            var records = await _uow.UserProgresses.FindAsync(p => p.UserId == userId);
            var result = new List<ProgressDto>();
            foreach (var r in records)
            {
                result.Add(await MapToDto(r));
            }
            return result;
        }

        public async Task<UserStatsDto> GetUserStatsAsync(Guid userId)
        {
            var progresses = await _uow.UserProgresses.FindAsync(p => p.UserId == userId);
            var projects = await _uow.Projects.FindAsync(p => p.UserId == userId);
            var badges = await _uow.BadgeEarneds.FindAsync(b => b.UserId == userId);

            return new UserStatsDto
            {
                ModelsCompleted = progresses.Count(p => p.Type == ProgressType.ModelBuild && p.IsCompleted),
                CoursesCompleted = progresses.Count(p => p.Type == ProgressType.Course && p.IsCompleted),
                LessonsCompleted = progresses.Count(p => p.Type == ProgressType.Lesson && p.IsCompleted),
                ProjectsCreated = projects.Count,
                BadgesEarned = badges.Count,
                TotalTimeSpentMinutes = progresses.Sum(p => p.TimeSpentSeconds) / 60
            };
        }

        private async Task<ProgressDto> MapToDto(UserProgress p)
        {
            string? modelName = null;
            string? courseTitle = null;

            if (p.BuildingModelId.HasValue)
            {
                var model = await _uow.BuildingModels.GetByIdAsync(p.BuildingModelId.Value);
                modelName = model?.Name;
            }
            if (p.CourseId.HasValue)
            {
                var course = await _uow.Courses.GetByIdAsync(p.CourseId.Value);
                courseTitle = course?.Title;
            }

            return new ProgressDto
            {
                Id = p.Id,
                Type = p.Type,
                BuildingModelId = p.BuildingModelId,
                ModelName = modelName,
                CourseId = p.CourseId,
                CourseTitle = courseTitle,
                LessonId = p.LessonId,
                CompletedSteps = p.CompletedSteps,
                TotalSteps = p.TotalSteps,
                Percentage = p.Percentage,
                IsCompleted = p.IsCompleted,
                CompletedAt = p.CompletedAt,
                UpdatedAt = p.UpdatedAt ?? p.CreatedAt,
                TimeSpentSeconds = p.TimeSpentSeconds
            };
        }
    }
}
