namespace EventifyApi.Models;

/// <summary>
/// Tracks uploaded media files associated with a program.
/// Files are stored in wwwroot/uploads/.
/// </summary>
public class Media
{
    public int Id { get; set; }
    public int ProgramId { get; set; }

    /// <summary>
    /// Public URL path, e.g. /uploads/abc123.webp
    /// </summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// Original filename as uploaded by the user
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public EventProgram Program { get; set; } = null!;
}
