namespace EventifyApi.Models;

/// <summary>
/// Represents a digital event program created by a user.
/// Named EventProgram to avoid conflict with System.Program.
/// </summary>
public class EventProgram
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TemplateId { get; set; }

    public string EventName { get; set; } = string.Empty;

    /// <summary>
    /// Event type: Funeral, Wedding, ChurchService, Celebration
    /// </summary>
    public string EventType { get; set; } = string.Empty;

    public DateTime EventDate { get; set; }
    public string? EventTime { get; set; }
    public string? Location { get; set; }
    public string? Description { get; set; }

    /// <summary>
    /// Unique URL slug — null until the program is published.
    /// Format: {kebab-event-name}-{6-random-chars}
    /// </summary>
    public string? Slug { get; set; }

    public bool IsPublished { get; set; } = false;

    /// <summary>
    /// BCrypt hash of the access password. Null means no password protection.
    /// </summary>
    public string? PasswordHash { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;
    public Template Template { get; set; } = null!;
    public List<ProgramSection> Sections { get; set; } = new();
    public List<Media> Media { get; set; } = new();
}
