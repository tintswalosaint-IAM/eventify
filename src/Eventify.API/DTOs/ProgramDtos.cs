// Data Transfer Objects for program and section endpoints
namespace Eventify.API.DTOs;

// --- Program ---

public record CreateProgramRequest(
    string EventName,
    string EventType,      // "Funeral" | "Wedding" | "ChurchService" | "Celebration"
    string TemplateName,
    string EventDate,      // ISO date string
    string EventTime,
    string Location,
    string? Description
);

public record UpdateProgramRequest(
    string EventName,
    string EventDate,
    string EventTime,
    string Location,
    string? Description
);

public record PublishRequest(string? Password); // optional access password

public class ProgramDto
{
    public int Id { get; set; }
    public string EventName { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string TemplateName { get; set; } = string.Empty;
    public string EventDate { get; set; } = string.Empty;
    public string EventTime { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsPublished { get; set; }
    public string? Slug { get; set; }
    public bool HasPassword { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<SectionDto> Sections { get; set; } = new();
}

// --- Section ---

public record UpdateSectionRequest(
    string? TextContent,
    string? ImageUrl,
    string? GalleryJson
);

public record ReorderSectionsRequest(List<int> SectionIds); // ordered list of IDs

public record ToggleSectionRequest(bool IsEnabled);

public class SectionDto
{
    public int Id { get; set; }
    public string SectionKey { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string SectionType { get; set; } = string.Empty;
    public string? TextContent { get; set; }
    public string? ImageUrl { get; set; }
    public string? GalleryJson { get; set; }
    public int Position { get; set; }
    public bool IsEnabled { get; set; }
    public bool IsRequired { get; set; }
}
