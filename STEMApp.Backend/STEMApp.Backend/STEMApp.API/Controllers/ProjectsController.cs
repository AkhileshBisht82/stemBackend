using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;

namespace STEMApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        /// <summary>
        /// Create a new Scratch / Blockly project
        /// </summary>
        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(ProjectDetailDto), 201)]
        public async Task<IActionResult> Create([FromBody] CreateProjectRequest request)
        {
            var project = await _projectService.CreateAsync(GetUserId(), request);
            return CreatedAtAction(nameof(GetById), new { id = project.Id }, project);
        }

        /// <summary>
        /// Update an existing project (owner only)
        /// </summary>
        [Authorize]
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ProjectDetailDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProjectRequest request)
        {
            var project = await _projectService.UpdateAsync(GetUserId(), id, request);
            if (project == null) return NotFound();
            return Ok(project);
        }

        /// <summary>
        /// Delete a project (owner only)
        /// </summary>
        [Authorize]
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _projectService.DeleteAsync(GetUserId(), id);
            if (!success) return NotFound();
            return NoContent();
        }

        /// <summary>
        /// Get project details (public or owner)
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ProjectDetailDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(Guid id)
        {
            Guid? currentUserId = null;
            if (User.Identity?.IsAuthenticated == true)
                currentUserId = GetUserId();

            var project = await _projectService.GetByIdAsync(id, currentUserId);
            if (project == null) return NotFound();
            return Ok(project);
        }

        /// <summary>
        /// Get current user's projects
        /// </summary>
        [Authorize]
        [HttpGet("my")]
        [ProducesResponseType(typeof(IReadOnlyList<ProjectDto>), 200)]
        public async Task<IActionResult> GetMyProjects()
        {
            var projects = await _projectService.GetUserProjectsAsync(GetUserId());
            return Ok(projects);
        }

        /// <summary>
        /// Browse public community projects
        /// </summary>
        [HttpGet("public")]
        [ProducesResponseType(typeof(IReadOnlyList<ProjectDto>), 200)]
        public async Task<IActionResult> GetPublic([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var projects = await _projectService.GetPublicProjectsAsync(page, pageSize);
            return Ok(projects);
        }

        [Authorize]
        [HttpGet("course/{courseId:guid}")]
        public async Task<IActionResult> GetByCourse(Guid courseId)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var projects = await _projectService.GetByCourseIdAsync(courseId, userId);
            return Ok(projects);
        }

        /// <summary>
        /// Remix (copy) a public project
        /// </summary>
        [Authorize]
        [HttpPost("{id:guid}/remix")]
        [ProducesResponseType(typeof(ProjectDetailDto), 201)]
        public async Task<IActionResult> Remix(Guid id)
        {
            try
            {
                var remix = await _projectService.RemixAsync(GetUserId(), id);
                return CreatedAtAction(nameof(GetById), new { id = remix.Id }, remix);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private Guid GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            return Guid.Parse(claim!.Value);
        }
    }
}
