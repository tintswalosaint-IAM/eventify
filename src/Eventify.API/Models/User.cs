// Represents a registered user of the Eventify platform
namespace Eventify.API.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty; // bcrypt hash, never plain text
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation: one user can have many programs
    public List<Program> Programs { get; set; } = new();
}
