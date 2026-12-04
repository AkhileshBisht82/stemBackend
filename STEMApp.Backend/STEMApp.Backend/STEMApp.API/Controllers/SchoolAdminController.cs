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
    /// SchoolAdmin dashboard and teacher-student assignment, scoped to the acting
    /// user's own school. Admin/SuperAdmin may also use these endpoints for any school.
    /// </summary>
    [ApiController]
    [Route("api/school-admin")]
    [Authorize(Roles = "SchoolAdmin,Admin,SuperAdmin,Teacher")]
    [Produces("application/json")]
    public sealed class SchoolAdminController : ControllerBase
    {
        private readonly ISchoolService _schoolService;

        public SchoolAdminController(ISchoolService schoolService)
        {
            _schoolService = schoolService;
        }

        /// <summary>Dashboard showing only the calling SchoolAdmin's own school data.</summary>
        [HttpGet("dashboard")]
        [Authorize(Roles = nameof(UserRole.SchoolAdmin))]
        [ProducesResponseType(typeof(SchoolAdminDashboardDto), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetDashboard()
        {
            try
            {
                return Ok(await _schoolService.GetSchoolAdminDashboardAsync(GetUserId()));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        [HttpPost("assignments")]
        [ProducesResponseType(typeof(TeacherStudentAssignmentDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> AssignTeacherToStudent([FromBody] AssignTeacherToStudentRequest request)
        {
            try
            {
                return Ok(await _schoolService.AssignTeacherToStudentAsync(request, GetUserId()));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        /// <summary>Adds a new student to the calling SchoolAdmin's own school.</summary>
        [HttpPost("students")]
        [Authorize(Roles = nameof(UserRole.SchoolAdmin))]
        [ProducesResponseType(typeof(AdminUserListItemDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> AddStudent([FromBody] AddStudentRequest request)
        {
            try
            {
                var student = await _schoolService.AddStudentAsync(request, GetUserId());
                return StatusCode(201, student);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        /// <summary>Lists students belonging to the calling SchoolAdmin's own school.</summary>
        [HttpGet("students")]
        [Authorize(Roles = nameof(UserRole.SchoolAdmin))]
        [ProducesResponseType(typeof(IReadOnlyList<AdminUserListItemDto>), 200)]
        public async Task<IActionResult> GetMyStudents()
        {
            try
            {
                return Ok(await _schoolService.GetMySchoolStudentsAsync(GetUserId()));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        /// <summary>Adds a new teacher to the calling SchoolAdmin's own school.</summary>
        [HttpPost("teachers")]
        [Authorize(Roles = nameof(UserRole.SchoolAdmin))]
        [ProducesResponseType(typeof(AdminUserListItemDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> AddTeacher([FromBody] AddTeacherRequest request)
        {
            try
            {
                var teacher = await _schoolService.AddTeacherAsync(request, GetUserId());
                return StatusCode(201, teacher);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        /// <summary>Lists teachers belonging to the calling user's own school (SchoolAdmin or Teacher), for assignment dropdowns.</summary>
        [HttpGet("teachers")]
        //[Authorize(Roles = "SchoolAdmin,Teacher")]
        [Authorize(Roles = "SchoolAdmin,Teacher")]
        [ProducesResponseType(typeof(IReadOnlyList<AdminUserListItemDto>), 200)]
        public async Task<IActionResult> GetMyTeachers()
        {
            try
            {
                return Ok(await _schoolService.GetMySchoolTeachersAsync(GetUserId()));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        /// <summary>Deletes a teacher belonging to the calling SchoolAdmin's own school.</summary>
        [HttpDelete("teachers/{teacherId:guid}")]
        [Authorize(Roles = nameof(UserRole.SchoolAdmin))]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteTeacher(Guid teacherId)
        {
            try
            {
                var deleted = await _schoolService.DeleteTeacherAsync(teacherId, GetUserId());
                return deleted ? NoContent() : NotFound(new { message = "Teacher not found." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        [HttpDelete("assignments/{assignmentId:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> RemoveAssignment(Guid assignmentId)
        {
            try
            {
                var removed = await _schoolService.RemoveTeacherAssignmentAsync(assignmentId, GetUserId());
                return removed ? NoContent() : NotFound(new { message = "Assignment not found." });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        [HttpGet("students/{studentId:guid}/teachers")]
        [ProducesResponseType(typeof(IReadOnlyList<TeacherStudentAssignmentDto>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetStudentTeachers(Guid studentId)
        {
            try
            {
                return Ok(await _schoolService.GetStudentTeacherAssignmentsAsync(studentId, GetUserId()));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        private Guid GetUserId()
        {
            var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            return Guid.Parse(claim!.Value);
        }
    }
}
