using System.Text.RegularExpressions;
using EventifyApi.Data;
using Microsoft.EntityFrameworkCore;

namespace EventifyApi.Services;

/// <summary>
/// Generates unique URL slugs for published programs.
/// Format: {kebab-event-name}-{6-random-chars}
/// Example: smiths-wedding-a3f9k2
/// </summary>
public class SlugService
{
    private readonly AppDbContext _db;
    private static readonly Random _random = new();
    private const string Chars = "abcdefghijklmnopqrstuvwxyz0123456789";

    public SlugService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Generates a unique slug for the given event name.
    /// Retries up to 10 times if a collision occurs (extremely unlikely).
    /// </summary>
    public async Task<string> GenerateUniqueSlugAsync(string eventName)
    {
        for (int attempt = 0; attempt < 10; attempt++)
        {
            var slug = BuildSlug(eventName);

            // Check uniqueness in the database
            var exists = await _db.Programs.AnyAsync(p => p.Slug == slug);
            if (!exists) return slug;
        }

        // Fallback: use a full GUID suffix (virtually impossible to collide)
        return BuildSlug(eventName) + "-" + Guid.NewGuid().ToString("N")[..8];
    }

    /// <summary>
    /// Converts an event name to a URL-safe kebab-case slug with a 6-char random suffix.
    /// </summary>
    private static string BuildSlug(string eventName)
    {
        // Lowercase and replace non-alphanumeric characters with hyphens
        var kebab = Regex.Replace(eventName.ToLowerInvariant(), @"[^a-z0-9]+", "-");

        // Remove leading/trailing hyphens and truncate to 40 chars
        kebab = kebab.Trim('-');
        if (kebab.Length > 40) kebab = kebab[..40].TrimEnd('-');

        // Append 6 random alphanumeric characters
        var suffix = new string(Enumerable.Range(0, 6)
            .Select(_ => Chars[_random.Next(Chars.Length)])
            .ToArray());

        return $"{kebab}-{suffix}";
    }
}
