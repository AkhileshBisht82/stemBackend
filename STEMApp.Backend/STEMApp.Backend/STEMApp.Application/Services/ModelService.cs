using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Interfaces;

namespace STEMApp.Application.Services
{
    public class ModelService : IModelService
    {
        private readonly IUnitOfWork _uow;

        public ModelService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IReadOnlyList<BuildingModelDto>> GetModelsByKitAsync(Guid kitId)
        {
            var models = await _uow.BuildingModels.FindAsync(m => m.KitId == kitId && m.IsActive);
            return models.OrderBy(m => m.SortOrder).Select(MapToDto).ToList();
        }

        public async Task<BuildingModelDetailDto?> GetModelDetailAsync(Guid modelId)
        {
            var model = await _uow.BuildingModels.GetByIdAsync(modelId);
            if (model == null || !model.IsActive) return null;

            var steps = await _uow.InstructionSteps.FindAsync(s => s.BuildingModelId == modelId);
            var orderedSteps = steps.OrderBy(s => s.StepNumber).Select(s => new InstructionStepDto
            {
                Id = s.Id,
                StepNumber = s.StepNumber,
                Title = s.Title,
                Description = s.Description,
                ImageUrl = s.ImageUrl,
                VideoUrl = s.VideoUrl,
                PartsJson = s.PartsJson,
                HighlightPartsJson = s.HighlightPartsJson
            }).ToList();

            var dto = MapToDto(model);
            return new BuildingModelDetailDto
            {
                Id = dto.Id,
                KitId = dto.KitId,
                Name = dto.Name,
                Description = dto.Description,
                Category = dto.Category,
                Difficulty = dto.Difficulty,
                EstimatedMinutes = dto.EstimatedMinutes,
                StepCount = dto.StepCount,
                ThumbnailUrl = dto.ThumbnailUrl,
                CoverImageUrl = dto.CoverImageUrl,
                Model3DUrl = dto.Model3DUrl,
                IsFeatured = dto.IsFeatured,
                Steps = orderedSteps
            };
        }

        public async Task<IReadOnlyList<BuildingModelDto>> GetFeaturedModelsAsync()
        {
            var models = await _uow.BuildingModels.FindAsync(m => m.IsFeatured && m.IsActive);
            return models.OrderBy(m => m.SortOrder).Select(MapToDto).ToList();
        }

        private static BuildingModelDto MapToDto(Core.Entities.BuildingModel m) => new()
        {
            Id = m.Id,
            KitId = m.KitId,
            Name = m.Name,
            Description = m.Description,
            Category = m.Category,
            Difficulty = m.Difficulty,
            EstimatedMinutes = m.EstimatedMinutes,
            StepCount = m.StepCount,
            ThumbnailUrl = m.ThumbnailUrl,
            CoverImageUrl = m.CoverImageUrl,
            Model3DUrl = m.Model3DUrl,
            IsFeatured = m.IsFeatured
        };
    }
}
