using EventifyApi.Models;

namespace EventifyApi.Data;

/// <summary>
/// Seeds the database with default templates on first run.
/// Called from Program.cs at startup — only runs if no templates exist.
/// </summary>
public static class SeedData
{
    public static void Initialize(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Ensure the database and tables exist
        db.Database.EnsureCreated();

        // Skip seeding if templates already exist
        if (db.Templates.Any()) return;

        var templates = new List<Template>
        {
            // ── Funeral Template ──────────────────────────────────────────────
            new Template
            {
                Name = "Funeral Service",
                EventType = "Funeral",
                Description = "A dignified program for memorial and funeral services",
                IsActive = true,
                SectionDefs = new List<TemplateSectionDef>
                {
                    new() { Name = "Cover Photo", Type = "CoverPhoto", Position = 1, IsRequired = true,
                            Placeholder = "Upload a photo of the person being remembered" },
                    new() { Name = "Person's Name", Type = "Text", Position = 2, IsRequired = true,
                            Placeholder = "Enter the full name of the person being remembered" },
                    new() { Name = "Birth & Death Dates", Type = "Text", Position = 3, IsRequired = true,
                            Placeholder = "e.g. Born: January 1, 1940 — Passed: December 25, 2023" },
                    new() { Name = "Order of Service", Type = "OrderOfService", Position = 4, IsRequired = true,
                            Placeholder = "List each part of the service on a new line, e.g.\nOpening Prayer\nHymn: Amazing Grace\nEulogy\nCommittal" },
                    new() { Name = "Tribute / Message", Type = "Text", Position = 5, IsRequired = false,
                            Placeholder = "A personal tribute, poem, or message from the family" },
                    new() { Name = "Photo Gallery", Type = "Gallery", Position = 6, IsRequired = false,
                            Placeholder = "Upload photos to share memories" },
                }
            },

            // ── Wedding Template ──────────────────────────────────────────────
            new Template
            {
                Name = "Wedding Ceremony",
                EventType = "Wedding",
                Description = "An elegant program for wedding ceremonies",
                IsActive = true,
                SectionDefs = new List<TemplateSectionDef>
                {
                    new() { Name = "Cover Photo", Type = "CoverPhoto", Position = 1, IsRequired = true,
                            Placeholder = "Upload an engagement photo or venue photo" },
                    new() { Name = "Couple Names", Type = "Text", Position = 2, IsRequired = true,
                            Placeholder = "e.g. Sarah Johnson & Michael Williams" },
                    new() { Name = "Date & Venue", Type = "Text", Position = 3, IsRequired = true,
                            Placeholder = "e.g. Saturday, June 15, 2024\nSt. Mary's Church, London" },
                    new() { Name = "Order of Ceremony", Type = "OrderOfService", Position = 4, IsRequired = true,
                            Placeholder = "List each part of the ceremony on a new line, e.g.\nProcessional\nWelcome\nReadings\nExchange of Vows\nRecessional" },
                    new() { Name = "Bridal Party", Type = "Text", Position = 5, IsRequired = false,
                            Placeholder = "List the wedding party members and their roles" },
                    new() { Name = "Photo Gallery", Type = "Gallery", Position = 6, IsRequired = false,
                            Placeholder = "Share photos from the day" },
                    new() { Name = "Thank-You Message", Type = "Text", Position = 7, IsRequired = false,
                            Placeholder = "A thank-you note to guests from the couple" },
                }
            },

            // ── Church Service Template ───────────────────────────────────────
            new Template
            {
                Name = "Church Service",
                EventType = "ChurchService",
                Description = "A structured program for Sunday services and special services",
                IsActive = true,
                SectionDefs = new List<TemplateSectionDef>
                {
                    new() { Name = "Service Title", Type = "Text", Position = 1, IsRequired = true,
                            Placeholder = "e.g. Sunday Morning Worship — January 7, 2024" },
                    new() { Name = "Scripture", Type = "Text", Position = 2, IsRequired = false,
                            Placeholder = "e.g. John 3:16 — For God so loved the world..." },
                    new() { Name = "Worship Order", Type = "OrderOfService", Position = 3, IsRequired = true,
                            Placeholder = "List each part of the service on a new line, e.g.\nCall to Worship\nOpening Hymn\nPrayer\nSermon\nOffering\nBenediction" },
                    new() { Name = "Sermon Notes", Type = "Text", Position = 4, IsRequired = false,
                            Placeholder = "Space for sermon notes or key points" },
                    new() { Name = "Announcements", Type = "Text", Position = 5, IsRequired = false,
                            Placeholder = "Church announcements and upcoming events" },
                }
            },

            // ── Birthday / Celebration Template ───────────────────────────────
            new Template
            {
                Name = "Birthday & Celebration",
                EventType = "Celebration",
                Description = "A fun program for birthdays, anniversaries, and celebrations",
                IsActive = true,
                SectionDefs = new List<TemplateSectionDef>
                {
                    new() { Name = "Cover Photo", Type = "CoverPhoto", Position = 1, IsRequired = true,
                            Placeholder = "Upload a photo of the celebrant" },
                    new() { Name = "Celebrant Name", Type = "Text", Position = 2, IsRequired = true,
                            Placeholder = "e.g. Happy 50th Birthday, James!" },
                    new() { Name = "Event Details", Type = "Text", Position = 3, IsRequired = true,
                            Placeholder = "Date, time, and venue details" },
                    new() { Name = "Program / Schedule", Type = "OrderOfService", Position = 4, IsRequired = false,
                            Placeholder = "List the event schedule on a new line, e.g.\n6:00 PM — Arrival & Drinks\n7:00 PM — Dinner\n8:30 PM — Speeches\n9:00 PM — Dancing" },
                    new() { Name = "Message", Type = "Text", Position = 5, IsRequired = false,
                            Placeholder = "A personal message or tribute" },
                    new() { Name = "Photo Gallery", Type = "Gallery", Position = 6, IsRequired = false,
                            Placeholder = "Share your favourite memories" },
                }
            },
        };

        db.Templates.AddRange(templates);
        db.SaveChanges();

        Console.WriteLine("✅ Seed data: 4 templates created.");
    }
}
