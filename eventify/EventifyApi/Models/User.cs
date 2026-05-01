namespace EventifyApi.Models;

/// <summary>
/// Represents a registered user account.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation: one user can have many programs
    public List<EventProgram> Programs { get; set; } = new();
}
