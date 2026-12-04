using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Enums;

namespace STEMApp.API.Controllers
{
    [ApiController]
    [Route("api/admin/projects")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [Produces("application/json")]
    public sealed class AdminProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public AdminProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ProjectDetailDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> CreateProject([FromBody] AdminCreateProjectRequest request)
        {
            try
            {
                var project = await _projectService.AdminCreateAsync(request);
                return StatusCode(201, project);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{projectId:guid}")]
        [ProducesResponseType(typeof(ProjectDetailDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateProject(Guid projectId, [FromBody] AdminUpdateProjectRequest request)
        {
            var project = await _projectService.AdminUpdateAsync(projectId, request);
            return project == null ? NotFound(new { message = "Project not found." }) : Ok(project);
        }

        [HttpDelete("{projectId:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteProject(Guid projectId)
        {
            var deleted = await _projectService.AdminDeleteAsync(projectId);
            return deleted ? NoContent() : NotFound(new { message = "Project not found." });
        }
    }
}
