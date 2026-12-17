using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STEMApp.Application.Interfaces;

[ApiController]
[Route("api/lessons/{lessonId:guid}/assignments")]
[Authorize]
public class AssignmentsController : ControllerBase
{
    private readonly IAssignmentService _service;
    public AssignmentsController(IAssignmentService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Get(Guid lessonId) =>
        Ok(await _service.GetByLessonIdAsync(lessonId));

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> Create(Guid lessonId, CreateAssignmentRequest request)
    {
        var result = await _service.CreateAsync(lessonId, request);
        return result == null ? NotFound("Lesson not found.") : Ok(result);
    }
}