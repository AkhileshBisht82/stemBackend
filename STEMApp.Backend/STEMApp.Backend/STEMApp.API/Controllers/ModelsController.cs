using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;

namespace STEMApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ModelsController : ControllerBase
    {
        private readonly IModelService _modelService;

        public ModelsController(IModelService modelService)
        {
            _modelService = modelService;
        }

        /// <summary>
        /// Get all building models for a specific kit
        /// </summary>
        [HttpGet("by-kit/{kitId:guid}")]
        [ProducesResponseType(typeof(IReadOnlyList<BuildingModelDto>), 200)]
        public async Task<IActionResult> GetByKit(Guid kitId)
        {
            var models = await _modelService.GetModelsByKitAsync(kitId);
            return Ok(models);
        }

        /// <summary>
        /// Get detailed model with full step-by-step instructions
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(BuildingModelDetailDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetDetail(Guid id)
        {
            var model = await _modelService.GetModelDetailAsync(id);
            if (model == null) return NotFound();
            return Ok(model);
        }

        /// <summary>
        /// Get featured / highlighted models
        /// </summary>
        [HttpGet("featured")]
        [ProducesResponseType(typeof(IReadOnlyList<BuildingModelDto>), 200)]
        public async Task<IActionResult> GetFeatured()
        {
            var models = await _modelService.GetFeaturedModelsAsync();
            return Ok(models);
        }
    }
}
