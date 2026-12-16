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
    [Route("api/admin/courses")]
    [Authorize(Roles = "Admin,SchoolAdmin,CourseAdmin,SuperAdmin")]
    [Produces("application/json")]
    public sealed class AdminCoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public AdminCoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpPost]
      
        [ProducesResponseType(typeof(CourseDto), 201)]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request)
        {
            var course = await _courseService.CreateCourseAsync(request);
            return StatusCode(201, course);
        }

        [HttpPut("{courseId:guid}")]
        [ProducesResponseType(typeof(CourseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateCourse(Guid courseId, [FromBody] UpdateCourseRequest request)
        {
            var course = await _courseService.UpdateCourseAsync(courseId, request);
            return course == null ? NotFound(new { message = "Course not found." }) : Ok(course);
        }

        [HttpDelete("{courseId:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteCourse(Guid courseId)
        {
            var deleted = await _courseService.DeleteCourseAsync(courseId);
            return deleted ? NoContent() : NotFound(new { message = "Course not found." });
        }

        [HttpPost("lessons")]
        [ProducesResponseType(typeof(LessonDto), 201)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> CreateLesson([FromBody] CreateLessonRequest request)
        {
            try
            {
                var lesson = await _courseService.CreateLessonAsync(request);
                return StatusCode(201, lesson);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPut("lessons/{lessonId:guid}")]
        [ProducesResponseType(typeof(LessonDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateLesson(Guid lessonId, [FromBody] UpdateLessonRequest request)
        {
            var lesson = await _courseService.UpdateLessonAsync(lessonId, request);
            return lesson == null ? NotFound(new { message = "Lesson not found." }) : Ok(lesson);
        }

        [HttpDelete("lessons/{lessonId:guid}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteLesson(Guid lessonId)
        {
            var deleted = await _courseService.DeleteLessonAsync(lessonId);
            return deleted ? NoContent() : NotFound(new { message = "Lesson not found." });
        }

        [HttpPost("access")]
        [Authorize(Roles = Roles.CourseAssigners)]
        [ProducesResponseType(typeof(StudentCourseAccessDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GrantCourseAccess([FromBody] GrantCourseAccessRequest request)
        {
            try
            {
                return Ok(await _courseService.GrantCourseAccessAsync(GetUserId(), request));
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

        [HttpDelete("access/{studentId:guid}/{courseId:guid}")]
        [Authorize(Roles = Roles.CourseAssigners)]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> RevokeCourseAccess(Guid studentId, Guid courseId)
        {
            try
            {
                var revoked = await _courseService.RevokeCourseAccessAsync(GetUserId(), studentId, courseId);
                return revoked ? NoContent() : NotFound(new { message = "Course access grant not found." });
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

        [HttpGet("access/{studentId:guid}")]
        [Authorize(Roles = Roles.CourseAssigners)]
        [ProducesResponseType(typeof(IReadOnlyList<StudentCourseAccessDto>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetStudentCourseAccess(Guid studentId)
        {
            try
            {
                return Ok(await _courseService.GetStudentCourseAccessAsync(GetUserId(), studentId));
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

        [HttpPost("reviews")]
        [Authorize(Roles = Roles.CourseAssigners)]
        [ProducesResponseType(typeof(CourseReviewDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> SubmitCourseReview([FromBody] SubmitCourseReviewRequest request)
        {
            try
            {
                return Ok(await _courseService.SubmitCourseReviewAsync(GetUserId(), request));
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

        [HttpGet("reviews/{studentId:guid}")]
        [Authorize(Roles = Roles.CourseAssigners)]
        [ProducesResponseType(typeof(IReadOnlyList<CourseReviewDto>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetCourseReviews(Guid studentId, [FromQuery] Guid? courseId)
        {
            try
            {
                return Ok(await _courseService.GetCourseReviewsAsync(GetUserId(), studentId, courseId));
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

        private Guid GetUserId()
        {
            var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            return Guid.Parse(claim!.Value);
        }
    }
}
