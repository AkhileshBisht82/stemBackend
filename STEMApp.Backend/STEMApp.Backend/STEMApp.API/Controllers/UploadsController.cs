using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace STEMApp.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]            // only admins upload lesson media
[Route("api/admin/uploads")]
public class UploadsController : ControllerBase
{
    private const long MaxBytes = 500L * 1024 * 1024;   // 500 MB per request

    private static readonly HashSet<string> ImageExt = new(StringComparer.OrdinalIgnoreCase)
        { ".png", ".jpg", ".jpeg", ".gif", ".webp" };
    private static readonly HashSet<string> VideoExt = new(StringComparer.OrdinalIgnoreCase)
        { ".mp4", ".webm" };

    private readonly IWebHostEnvironment _env;

    public UploadsController(IWebHostEnvironment env) => _env = env;

    [HttpPost("lesson-media")]
    [RequestSizeLimit(MaxBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxBytes)]
    public async Task<IActionResult> UploadLessonMedia([FromForm] List<IFormFile> files)
    {
        if (files == null || files.Count == 0)
            return BadRequest(new { message = "No files were uploaded." });

        var folder = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", "lessons");
        Directory.CreateDirectory(folder);

        var urls = new List<string>();

        foreach (var file in files)
        {
            var ext = Path.GetExtension(file.FileName);
            if (!ImageExt.Contains(ext) && !VideoExt.Contains(ext))
                return BadRequest(new { message = $"File type '{ext}' is not allowed." });

            if (file.Length == 0)
                return BadRequest(new { message = $"{file.FileName} is empty." });

            // Never trust the client's file name: generate our own
            var savedName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
            await using (var stream = System.IO.File.Create(Path.Combine(folder, savedName)))
                await file.CopyToAsync(stream);

            urls.Add($"{Request.Scheme}://{Request.Host}/uploads/lessons/{savedName}");
        }

        return Ok(new { urls });
    }
}