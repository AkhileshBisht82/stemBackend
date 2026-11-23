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
    [Route("api/dashboards")]
    [Authorize]
    [Produces("application/json")]
    public class DashboardsController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardsController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("student")]
        [Authorize(Roles = nameof(UserRole.student))]
        [ProducesResponseType(typeof(StudentDashboardDto), 200)]
        public async Task<IActionResult> GetStudentDashboard()
        {
            return Ok(await _dashboardService.GetStudentDashboardAsync(GetUserId()));
        }

        [HttpGet("student/{studentId:guid}")]
        [Authorize(Roles = $"{nameof(UserRole.student)},{nameof(UserRole.Parent)},{nameof(UserRole.Teacher)}")]
        [ProducesResponseType(typeof(StudentDashboardDto), 200)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetStudentDashboardById(Guid studentId)
        {
            try
            {
                return Ok(await _dashboardService.GetStudentDashboardAsync(GetUserId(), studentId));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
        }

        [HttpPost("student/parent")]
        [Authorize(Roles = nameof(UserRole.student))]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> LinkParent([FromBody] LinkParentRequest request)
        {
            try
            {
                await _dashboardService.LinkParentAsync(GetUserId(), request);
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

        [HttpGet("parent")]
        [Authorize(Roles = nameof(UserRole.Parent))]
        [ProducesResponseType(typeof(ParentDashboardDto), 200)]
        public async Task<IActionResult> GetParentDashboard()
        {
            return Ok(await _dashboardService.GetParentDashboardAsync(GetUserId()));
        }

        [HttpGet("teacher")]
        [Authorize(Roles = nameof(UserRole.Teacher))]
        [ProducesResponseType(typeof(TeacherDashboardDto), 200)]
        public async Task<IActionResult> GetTeacherDashboard()
        {
            return Ok(await _dashboardService.GetTeacherDashboardAsync(GetUserId()));
        }

        [HttpPost("teacher/classrooms")]
        [Authorize(Roles = nameof(UserRole.Teacher))]
        [ProducesResponseType(typeof(TeacherClassroomDto), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreateClassroom([FromBody] CreateClassroomRequest request)
        {
            try
            {
                var classroom = await _dashboardService.CreateClassroomAsync(GetUserId(), request);
                return StatusCode(201, classroom);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("teacher/classrooms/{classroomId:guid}/students")]
        [Authorize(Roles = nameof(UserRole.Teacher))]
        [ProducesResponseType(typeof(TeacherClassroomDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> EnrollStudent(Guid classroomId, [FromBody] EnrollStudentRequest request)
        {
            try
            {
                return Ok(await _dashboardService.EnrollStudentAsync(GetUserId(), classroomId, request));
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
