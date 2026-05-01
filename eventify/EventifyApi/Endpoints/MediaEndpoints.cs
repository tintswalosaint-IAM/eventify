using EventifyApi.Data;
using EventifyApi.Models;
using EventifyApi.Services;

namespace EventifyApi.Endpoints;

/// <summary>
/// Media upload endpoint — requires authentication.
/// POST /api/media/upload — upload an image, returns { url }
/// </summary>
public static class MediaEndpoints
{
    // Accepted MIME types and their magic byte signatures
    private static readonly Dictionary<string, byte[]> MagicBytes = new()
    {
        { "image/jpeg", new byte[] { 0xFF, 0xD8, 0xFF } },
        { "image/png",  new byte[] { 0x89, 0x50, 0x4E, 0x47 } },
        { "image/webp", new byte[] { 0x52, 0x49, 0x46, 0x46 } }, // RIFF header (WebP)
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public static void MapMediaEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/media").WithTags("Media");

        // ── POST /api/media/upload ─────────────────────────────────────────
        group.MapPost("/upload", async (HttpContext ctx, AppDbContext db, IWebHostEnvironment env) =>
        {
            var userId = AuthService.GetUserId(ctx);
            if (userId == 0) return Results.Unauthorized();

            // Parse multipart form
            if (!ctx.Request.HasFormContentType)
                return Results.BadRequest(new { error = "Request must be multipart/form-data" });

            var form = await ctx.Request.ReadFormAsync();
            var file = form.Files.FirstOrDefault();

            if (file == null)
                return Results.BadRequest(new { error = "No file provided" });

            // Check file size
            if (file.Length > MaxFileSizeBytes)
                return Results.StatusCode(413); // 413 Payload Too Large

            // Read the first 12 bytes to detect file type by magic bytes
            var header = new byte[12];
            await using var stream = file.OpenReadStream();
            var bytesRead = await stream.ReadAsync(header, 0, header.Length);

            // Validate magic bytes — reject files that don't match known image formats
            var detectedType = DetectImageType(header, bytesRead);
            if (detectedType == null)
                return Results.StatusCode(415); // 415 Unsupported Media Type

            // For WebP, also verify the "WEBP" marker at bytes 8-11
            if (detectedType == "image/webp" && bytesRead >= 12)
            {
                var webpMarker = System.Text.Encoding.ASCII.GetString(header, 8, 4);
                if (webpMarker != "WEBP")
                    return Results.StatusCode(415);
            }

            // Generate a unique filename preserving the original extension
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext)) ext = detectedType == "image/png" ? ".png" : ".jpg";
            var fileName = $"{Guid.NewGuid():N}{ext}";

            // Ensure uploads directory exists
            var uploadsDir = Path.Combine(env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsDir);

            // Save the file (reset stream to beginning first)
            var filePath = Path.Combine(uploadsDir, fileName);
            stream.Seek(0, SeekOrigin.Begin);
            await using var fileStream = File.Create(filePath);
            await stream.CopyToAsync(fileStream);

            var url = $"/uploads/{fileName}";

            // Get programId from form if provided (for tracking)
            if (int.TryParse(form["programId"], out var programId))
            {
                // Verify program ownership
                var program = await db.Programs.FindAsync(programId);
                if (program != null && program.UserId == userId)
                {
                    db.Media.Add(new Media
                    {
                        ProgramId = programId,
                        Url = url,
                        FileName = file.FileName,
                        UploadedAt = DateTime.UtcNow,
                    });
                    await db.SaveChangesAsync();
                }
            }

            return Results.Ok(new { url });
        })
        .WithSummary("Upload an image file (JPEG, PNG, or WebP, max 5 MB)")
        .RequireAuthorization()
        .DisableAntiforgery(); // Required for multipart form uploads in minimal API
    }

    /// <summary>
    /// Detects image type by inspecting magic bytes.
    /// Returns the MIME type string, or null if not a recognised image format.
    /// </summary>
    private static string? DetectImageType(byte[] header, int bytesRead)
    {
        foreach (var (mimeType, magic) in MagicBytes)
        {
            if (bytesRead >= magic.Length && header.Take(magic.Length).SequenceEqual(magic))
                return mimeType;
        }
        return null;
    }
}
