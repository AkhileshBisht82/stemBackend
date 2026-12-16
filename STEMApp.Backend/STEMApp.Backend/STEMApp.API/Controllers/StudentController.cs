using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Interfaces;
using System.Security.Claims;

namespace STEMApp.API.Controllers;

[ApiController]
[Authorize]
[Route("api/courses")]
public class StudentCoursesController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentCoursesController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    // GET api/courses/my  -> courses of the logged-in student
    [HttpGet("my")]
    [ProducesResponseType(typeof(IReadOnlyList<StudentCourseListItemDto>), 200)]
    public async Task<IActionResult> GetMyCourses()
    {
        return Ok(await _studentService.GetCoursesByStudentIdAsync(GetUserId()));
    }

    // GET api/courses/student/{studentId}  -> courses of a specific student
    [HttpGet("student/{studentId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyList<StudentCourseListItemDto>), 200)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> GetCoursesByStudentId(Guid studentId)
    {
        // A student can only see their own courses. Admin can see anyone's.
        if (studentId != GetUserId() && !User.IsInRole("Admin"))
            return Forbid();

        return Ok(await _studentService.GetCoursesByStudentIdAsync(studentId));
    }

    // GET api/courses/{courseId}  -> one course with lessons
    [HttpGet("{courseId:guid}")]
    [ProducesResponseType(typeof(StudentCourseDetailDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetCourseDetail(Guid courseId)
    {
        try
        {
            var result = await _studentService.GetCourseDetailForStudentAsync(courseId, GetUserId());
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}