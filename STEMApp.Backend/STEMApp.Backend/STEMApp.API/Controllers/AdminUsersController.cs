using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Enums;

namespace STEMApp.API.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.SchoolAdmin)}")]
    [Produces("application/json")]
    public sealed class AdminUsersController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminUsersController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<AdminUserListItemDto>), 200)]
        public async Task<IActionResult> GetUsers()
        {
            return Ok(await _adminService.GetUsersAsync(GetUserId()));
        }

        [HttpGet("students/by-school")]
        [ProducesResponseType(typeof(IReadOnlyList<AdminUserDto>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetStudentsBySchool([FromQuery] string schoolName)
        {
            if (string.IsNullOrWhiteSpace(schoolName))
                return BadRequest(new { message = "schoolName is required." });

            try
            {
                return Ok(await _adminService.GetStudentsBySchoolAsync(schoolName, GetUserId()));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{userId:guid}")]
        [ProducesResponseType(typeof(AdminUserDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetUser(Guid userId)
        {
            try
            {
                var user = await _adminService.GetUserAsync(userId, GetUserId());
                return user == null ? NotFound(new { message = "User not found." }) : Ok(user);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPut("{userId:guid}/role")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> ChangeUserRole(Guid userId, [FromBody] ChangeUserRoleRequest request)
        {
            try
            {
                await _adminService.ChangeUserRoleAsync(userId, request.Role, GetUserId());
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{userId:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteUser(Guid userId)
        {
            try
            {
                await _adminService.DeleteUserAsync(userId, GetUserId());
                return NoContent();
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

        [HttpPut("{studentId:guid}/teacher")]
        [ProducesResponseType(typeof(AdminUserDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> AssignTeacher(Guid studentId, [FromBody] AssignTeacherRequest request)
        {
            try
            {
                return Ok(await _adminService.AssignTeacherAsync(studentId, request.TeacherId, GetUserId()));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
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
