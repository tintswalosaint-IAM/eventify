// A single content block within a program (e.g. "Order of Service", "Photo Gallery")
namespace Eventify.API.Models;

public class ProgramSection
{
    public int Id { get; set; }
    public int ProgramId { get; set; }
    public Program Program { get; set; } = null!;

    public string SectionKey { get; set; } = string.Empty;  // e.g. "order_of_service"
    public string Title { get; set; } = string.Empty;       // display title
    public string SectionType { get; set; } = string.Empty; // "text", "gallery", "cover"

    public string? TextContent { get; set; }    // rich text / plain text content
    public string? ImageUrl { get; set; }       // single image (cover photo, etc.)
    public string? GalleryJson { get; set; }    // JSON array of image URLs for galleries

    public int Position { get; set; }           // display order (lower = first)
    public bool IsEnabled { get; set; } = true; // user can toggle sections on/off
    public bool IsRequired { get; set; } = false; // required sections can't be disabled
}
