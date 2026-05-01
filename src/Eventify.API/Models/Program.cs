// Represents a digital event program created by a user
namespace Eventify.API.Models;

public class Program
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public string EventName { get; set; } = string.Empty;

    // Event type determines which template sections are available
    // Values: "Funeral", "Wedding", "ChurchService", "Celebration"
    public string EventType { get; set; } = string.Empty;

    public string TemplateName { get; set; } = string.Empty; // e.g. "Classic Funeral"
    public DateTime EventDate { get; set; }
    public string EventTime { get; set; } = string.Empty;    // e.g. "14:00"
    public string Location { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Publishing
    public bool IsPublished { get; set; } = false;
    public string? Slug { get; set; }           // unique URL slug, set on publish
    public string? PasswordHash { get; set; }   // optional access password (bcrypt hash)

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation: a program has many ordered sections
    public List<ProgramSection> Sections { get; set; } = new();
}
