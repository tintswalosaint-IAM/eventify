namespace EventifyApi.Models;

/// <summary>
/// A content section within a specific event program.
/// Created from TemplateSectionDef when a user selects a template.
/// </summary>
public class ProgramSection
{
    public int Id { get; set; }
    public int ProgramId { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Section type: Text, Gallery, CoverPhoto, OrderOfService
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Display order within the program (1-based)
    /// </summary>
    public int Position { get; set; }

    /// <summary>
    /// Whether this section is visible in the published program
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// Required sections show a warning if disabled
    /// </summary>
    public bool IsRequired { get; set; } = false;

    /// <summary>
    /// Content for Text and OrderOfService sections
    /// </summary>
    public string? TextContent { get; set; }

    /// <summary>
    /// URL for CoverPhoto sections
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// JSON array of image URLs for Gallery sections, e.g. ["/uploads/a.jpg", "/uploads/b.jpg"]
    /// </summary>
    public string? GalleryJson { get; set; }

    // Navigation
    public EventProgram Program { get; set; } = null!;
}
