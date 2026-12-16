
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Enums;
using System.Security.Claims;
namespace STEMApp.API.Controllers
{
    

    // TODO: set your real namespace and import UserRole, the services and the DTOs.
   

    /// <summary>
    /// Every teacher-facing endpoint in one place. The whole controller is Teacher-only,
    /// and the teacher id always comes from the JWT, never from the URL or body.
    /// </summary>
    [ApiController]
    [Route("api/teacher")]
    [Authorize(Roles = nameof(UserRole.Teacher))]
    public class TeacherController : ControllerBase
    {
        private readonly IDashboardService _dashboardService; // your existing service
        private readonly ITeacherService _teacherService;     // from TeacherService.cs

        public TeacherController(IDashboardService dashboardService, ITeacherService teacherService)
        {
            _dashboardService = dashboardService;
            _teacherService = teacherService;
        }

        private Guid GetUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }

        // ---------- Dashboard ----------

        /// <summary>GET api/teacher/dashboard</summary>
        [HttpGet("dashboard")]
        [ProducesResponseType(typeof(TeacherDashboardDto), 200)]
        public async Task<IActionResult> GetDashboard()
        {
            return Ok(await _dashboardService.GetTeacherDashboardAsync(GetUserId()));
        }

        // ---------- Students ----------

        /// <summary>GET api/teacher/students : students whose TeacherId is the logged-in teacher.</summary>
        [HttpGet("students")]
        [ProducesResponseType(typeof(IReadOnlyList<TeacherStudentDto>), 200)]
        public async Task<IActionResult> GetMyStudents()
        {
            return Ok(await _teacherService.GetStudentsByTeacherIdAsync(GetUserId()));
        }

        // ---------- Classrooms ----------

        /// <summary>POST api/teacher/classrooms</summary>
        [HttpPost("classrooms")]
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

        /// <summary>POST api/teacher/classrooms/{classroomId}/students : enroll a student by email.</summary>
        [HttpPost("classrooms/{classroomId:guid}/students")]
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
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>POST api/teacher/classrooms/{classroomId}/assign-student : assign by student id.</summary>
        [HttpPost("classrooms/{classroomId:guid}/assign-student")]
        [ProducesResponseType(typeof(TeacherStudentDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> AssignStudentToClassroom(
            Guid classroomId, [FromBody] AssignStudentRequest request)
        {
            try
            {
                var student = await _teacherService.AssignStudentToClassroomAsync(
                    GetUserId(), classroomId, request.StudentId);
                return Ok(student);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

  

    
}
