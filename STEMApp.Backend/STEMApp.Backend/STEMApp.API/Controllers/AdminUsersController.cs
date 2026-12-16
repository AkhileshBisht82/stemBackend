using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Entities;
using STEMApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace STEMApp.API.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "Admin,SchoolAdmin,CourseAdmin,SuperAdmin,Teacher")]
    [Produces("application/json")]
    public sealed class AdminUsersController : ControllerBase
    {
        private readonly IAdminService _adminService;


        public AdminUsersController(IAdminService adminService)
        {
            _adminService = adminService;
        }
       
        //-------------------------------------------------------------------------------------//

        //[HttpGet]
        //[ProducesResponseType(typeof(IReadOnlyList<AdminUserListItemDto>), 200)]
        //public async Task<IActionResult> GetUsers()
        //{
        //    return Ok(await _adminService.GetUsersAsync(GetUserId()));
        //}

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
        

        [HttpGet("teachers/by-school")]
        [ProducesResponseType(typeof(IReadOnlyList<AdminUserDto>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetTeachersBySchool([FromQuery] string schoolName)
        {
            if (string.IsNullOrWhiteSpace(schoolName))
                return BadRequest(new { message = "schoolName is required." });

            try
            {
                return Ok(await _adminService.GetTeachersBySchoolAsync(schoolName, GetUserId()));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        //[HttpGet("{userId:guid}")]
        //[Authorize(Roles = "Admin,SchoolAdmin,CourseAdmin,SuperAdmin")]
        ////[ProducesResponseType(typeof(AdminUserDto), 200)]
        ////[ProducesResponseType(404)]
        //public async Task<IActionResult> GetUser()
        //{
        //    try
        //    {
        //        var user = await _adminService.GetUserAsync( GetUserId(),GetUserRole());
        //        return user == null ? NotFound(new { message = "User not found." }) : Ok(user);
        //    }
        //    catch (KeyNotFoundException ex)
        //    {
        //        return NotFound(new { message = ex.Message });
        //    }
        //}

        [HttpPut("{userId:guid}")]
        [ProducesResponseType(typeof(AdminUserDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [Authorize(Roles = "Admin,SchoolAdmin,CourseAdmin,SuperAdmin")]
        public async Task<IActionResult> ChangeUserRole(Guid userId, [FromBody] ChangeUserRoleRequest request)
        {
            try
            {
                var updated = await _adminService.ChangeUserRoleAsync(userId, request, GetUserId());
                return Ok(updated);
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
        [Authorize(Roles = "Admin,SchoolAdmin,CourseAdmin,SuperAdmin")]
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
        //--------------------------------------------------------------------------------------------------//
        [Authorize(Roles = "Admin,SchoolAdmin,CourseAdmin,SuperAdmin")]
        [HttpGet("by-role/{role}")]
        public async Task<IActionResult> GetByRole(UserRole role)
        {
            var actingAdminId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return Ok(await _adminService.GetUsersByRoleAsync(role, actingAdminId));
        }
        protected UserRole GetUserRole()
        {
            var value = User.FindFirst(ClaimTypes.Role)?.Value;

            if (!Enum.TryParse<UserRole>(value, out var role) || !Enum.IsDefined(role))
                throw new UnauthorizedAccessException("Invalid or missing role claim.");

            return role;
        }

        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("admins")]
        [ProducesResponseType(typeof(IReadOnlyList<AdminUserDto>), 200)]
        public async Task<IActionResult> GetAdminUsers()
        {
            var users = await _adminService.GetAdminUsersAsync(GetUserId());
            return Ok(users);
        }


        [HttpGet("me")]
       
        public async Task<IActionResult> GetUser()
        {
            var user = await _adminService.GetCurrentAdminAsync(GetUserId());
            return user == null ? NotFound(new { message = "User not found." }) : Ok(user);
        }


        /// <summary>
        /// Creates an administrator account (Admin, SchoolAdmin, or CourseAdmin).
        /// Only a SuperAdmin or Admin may call this endpoint. Required fields depend on the
        /// requested role: SchoolAdmin additionally requires schoolName.
        /// </summary>
        [Authorize(Roles = "SuperAdmin,Admin")]
        [HttpPost("users")]
        [ProducesResponseType(typeof(AdminUserDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> CreateUser([FromBody] CreateAdminUserRequestDto request)
        {
            try
            {
                var created = await _adminService.CreateAdminUserAsync(request, GetUserId());
                return CreatedAtAction(nameof(GetUser), new { userId = created.Id }, created);
            }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (UnauthorizedAccessException ex) { return Forbid(ex.Message); }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
        }
    }
}
