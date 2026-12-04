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
    /// <summary>
    /// Admin/SuperAdmin-only school management: create/update/delete schools and
    /// assign a SchoolAdmin to a school.
    /// </summary>
    [ApiController]
    [Route("api/admin/schools")]
    [Authorize(Roles = Roles.TopAdmins)]
    [Produces("application/json")]
    public sealed class SchoolsController : ControllerBase
    {
        private readonly ISchoolService _schoolService;

        public SchoolsController(ISchoolService schoolService)
        {
            _schoolService = schoolService;
        }

        /// <summary>
        /// Public list of active schools (id, name, address) for use in signup forms.
        /// No authentication required.
        /// </summary>
        [HttpGet("public")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IReadOnlyList<PublicSchoolDto>), 200)]
        public async Task<IActionResult> GetPublicSchools()
        {
            return Ok(await _schoolService.GetPublicSchoolsAsync());
        }

        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<SchoolDto>), 200)]
        public async Task<IActionResult> GetSchools()
        {
            return Ok(await _schoolService.GetSchoolsAsync(GetUserId()));
        }

        [HttpGet("{schoolId:guid}")]
        [ProducesResponseType(typeof(SchoolDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetSchool(Guid schoolId)
        {
            var school = await _schoolService.GetSchoolAsync(schoolId, GetUserId());
            return school == null ? NotFound(new { message = "School not found." }) : Ok(school);
        }

        [HttpPost]
        [ProducesResponseType(typeof(SchoolDto), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreateSchool([FromBody] CreateSchoolRequest request)
        {
            try
            {
                var school = await _schoolService.CreateSchoolAsync(request, GetUserId());
                return StatusCode(201, school);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{schoolId:guid}")]
        [ProducesResponseType(typeof(SchoolDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateSchool(Guid schoolId, [FromBody] UpdateSchoolRequest request)
        {
            var school = await _schoolService.UpdateSchoolAsync(schoolId, request, GetUserId());
            return school == null ? NotFound(new { message = "School not found." }) : Ok(school);
        }

        [HttpDelete("{schoolId:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteSchool(Guid schoolId)
        {
            try
            {
                var deleted = await _schoolService.DeleteSchoolAsync(schoolId, GetUserId());
                return deleted ? NoContent() : NotFound(new { message = "School not found." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{schoolId:guid}/admin")]
        [ProducesResponseType(typeof(SchoolDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> AssignSchoolAdmin(Guid schoolId, [FromBody] AssignSchoolAdminRequest request)
        {
            try
            {
                return Ok(await _schoolService.AssignSchoolAdminAsync(schoolId, request, GetUserId()));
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

        [HttpGet("{schoolId:guid}/students")]
        [ProducesResponseType(typeof(IReadOnlyList<AdminUserListItemDto>), 200)]
        public async Task<IActionResult> GetSchoolStudents(Guid schoolId)
        {
            return Ok(await _schoolService.GetSchoolStudentsAsync(schoolId, GetUserId()));
        }

        [HttpGet("{schoolId:guid}/teachers")]
        [ProducesResponseType(typeof(IReadOnlyList<AdminUserListItemDto>), 200)]
        public async Task<IActionResult> GetSchoolTeachers(Guid schoolId)
        {
            return Ok(await _schoolService.GetSchoolTeachersAsync(schoolId, GetUserId()));
        }

        private Guid GetUserId()
        {
            var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            return Guid.Parse(claim!.Value);
        }
    }
}
