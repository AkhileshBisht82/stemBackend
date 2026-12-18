using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/admin/media")]
[Authorize(Roles = "Admin,CourseAdmin")]
public class MediaController : ControllerBase
{
    private const long MaxImage = 5L * 1024 * 1024;
    private const long MaxVideo = 100L * 1024 * 1024;
    private const long MaxRequest = MaxVideo + 1024 * 1024;
    private readonly string _folder;

    public MediaController(IWebHostEnvironment env)
    {
        var root = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
        _folder = Path.Combine(root, "uploads");
    }

    [HttpPost]
    [RequestSizeLimit(MaxRequest)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxRequest)]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file is null || file.Length == 0) return BadRequest("No file selected.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var isVideo = ext is ".mp4" or ".webm";

        if (file.Length > (isVideo ? MaxVideo : MaxImage))
            return BadRequest(isVideo ? "Video limit is 100 MB." : "Image limit is 5 MB.");

        if (!await IsValidAsync(file, ext))
            return BadRequest("Only JPG, PNG, WEBP, MP4 or WEBM files are allowed.");

        Directory.CreateDirectory(_folder);
        var name = $"{Guid.NewGuid():N}{ext}";

        await using var stream = System.IO.File.Create(Path.Combine(_folder, name));
        await file.CopyToAsync(stream);

        return Ok(new { url = $"/uploads/{name}", type = isVideo ? "video" : "image" });
    }

    private static async Task<bool> IsValidAsync(IFormFile file, string ext)
    {
        var h = new byte[12];
        await using var s = file.OpenReadStream();
        if (await s.ReadAtLeastAsync(h, 12, throwOnEndOfStream: false) < 12) return false;

        bool At(int i, params byte[] sig) => h.AsSpan(i, sig.Length).SequenceEqual(sig);

        return ext switch
        {
            ".jpg" or ".jpeg" => At(0, 0xFF, 0xD8, 0xFF),
            ".png" => At(0, 0x89, 0x50, 0x4E, 0x47),
            ".webp" => At(0, "RIFF"u8.ToArray()) && At(8, "WEBP"u8.ToArray()),
            ".mp4" => At(4, "ftyp"u8.ToArray()),
            ".webm" => At(0, 0x1A, 0x45, 0xDF, 0xA3),
            _ => false
        };
    }
}