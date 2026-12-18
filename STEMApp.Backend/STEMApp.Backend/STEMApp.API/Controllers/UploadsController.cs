using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace STEMApp.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin,CourseAdmin")]
[Route("api/admin/uploads")]
public class UploadsController : ControllerBase
{
    private const long MaxRequest = 500L * 1024 * 1024; // 500 MB per request
    private const long MaxImage = 10L * 1024 * 1024;    // 10 MB per image
    private const long MaxVideo = 500L * 1024 * 1024;   // 500 MB per video

    private static readonly HashSet<string> ImageExt = new(StringComparer.OrdinalIgnoreCase)
        { ".png", ".jpg", ".jpeg", ".gif", ".webp" };
    private static readonly HashSet<string> VideoExt = new(StringComparer.OrdinalIgnoreCase)
        { ".mp4", ".webm" };

    private readonly IWebHostEnvironment _env;

    public UploadsController(IWebHostEnvironment env) => _env = env;

    [HttpPost("lesson-media")]
    [RequestSizeLimit(MaxRequest)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxRequest)]
    public async Task<IActionResult> UploadLessonMedia([FromForm] List<IFormFile> files)
    {
        if (files == null || files.Count == 0)
            return BadRequest(new { message = "No files were uploaded." });

        var folder = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads", "lessons");
        Directory.CreateDirectory(folder);

        var urls = new List<string>();

        foreach (var file in files)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var isImage = ImageExt.Contains(ext);
            var isVideo = VideoExt.Contains(ext);

            if (!isImage && !isVideo)
                return BadRequest(new { message = $"File type '{ext}' is not allowed. Use PNG, JPG, JPEG, GIF, WEBP, MP4 or WEBM." });

            if (file.Length == 0)
                return BadRequest(new { message = $"{file.FileName} is empty." });

            if (isImage && file.Length > MaxImage)
                return BadRequest(new { message = $"{file.FileName} is larger than 10 MB." });

            if (isVideo && file.Length > MaxVideo)
                return BadRequest(new { message = $"{file.FileName} is larger than 500 MB." });

            if (!await HasValidHeaderAsync(file, ext))
                return BadRequest(new { message = $"{file.FileName} is not a valid {ext} file." });

            // Never trust the client's file name
            var savedName = $"{Guid.NewGuid():N}{ext}";
            await using (var stream = System.IO.File.Create(Path.Combine(folder, savedName)))
                await file.CopyToAsync(stream);

            urls.Add($"{Request.Scheme}://{Request.Host}/uploads/lessons/{savedName}");
        }

        // "url" = first file (single upload), "urls" = all files
        return Ok(new { url = urls[0], urls });
    }

    // Checks the first bytes of the file, so a renamed .exe can't be uploaded as .png
    private static async Task<bool> HasValidHeaderAsync(IFormFile file, string ext)
    {
        var h = new byte[12];
        await using var s = file.OpenReadStream();
        var read = 0;
        while (read < h.Length)
        {
            var n = await s.ReadAsync(h.AsMemory(read, h.Length - read));
            if (n == 0) break;
            read += n;
        }
        if (read < 12) return false;

        bool Starts(params byte[] sig) => h.AsSpan(0, sig.Length).SequenceEqual(sig);
        bool Has(int at, string text) =>
            System.Text.Encoding.ASCII.GetString(h, at, text.Length) == text;

        return ext switch
        {
            ".png" => Starts(0x89, 0x50, 0x4E, 0x47),
            ".jpg" or ".jpeg" => Starts(0xFF, 0xD8, 0xFF),
            ".gif" => Has(0, "GIF8"),
            ".webp" => Has(0, "RIFF") && Has(8, "WEBP"),
            ".mp4" => Has(4, "ftyp"),
            ".webm" => Starts(0x1A, 0x45, 0xDF, 0xA3),
            _ => false
        };
    }
}