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
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        /// <summary>
        /// Get all courses (optionally filter by kit)
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<CourseDto>), 200)]
        public async Task<IActionResult> GetAll([FromQuery] Guid? kitId = null)
        {
            var courses = await _courseService.GetCoursesAsync(kitId);
            return Ok(courses);
        }

        /// <summary>
        /// Get course details + list of lessons
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(CourseDetailDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetDetail(Guid id)
        {
            var course = await _courseService.GetCourseDetailAsync(id);
            if (course == null) return NotFound();
            return Ok(course);
        }

        /// <summary>
        /// Get lessons of a course
        /// </summary>
        [HttpGet("{id:guid}/lessons")]
        [ProducesResponseType(typeof(IReadOnlyList<LessonDto>), 200)]
        public async Task<IActionResult> GetLessons(Guid id)
        {
            var lessons = await _courseService.GetLessonsByCourseAsync(id);
            return Ok(lessons);
        }

        /// <summary>
        /// Redeem / unlock a course using the code from the physical kit card
        /// </summary>
        [Authorize]
        [HttpPost("redeem")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Redeem([FromBody] RedeemCourseRequest request)
        {
            try
            {
                var success = await _courseService.RedeemCourseAsync(GetUserId(), request);
                return Ok(new { success, message = "Course unlocked successfully." });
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
