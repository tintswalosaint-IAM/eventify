// Defines all predefined templates and their sections.
// This is the core of the template-driven system — users cannot change structure,
// only content within sections.
using Eventify.API.Models;

namespace Eventify.API.Services;

public static class TemplateService
{
    // Returns all available templates grouped by event type
    public static Dictionary<string, List<TemplateDefinition>> GetAllTemplates()
    {
        return new Dictionary<string, List<TemplateDefinition>>
        {
            ["Funeral"] = new()
            {
                new TemplateDefinition("Classic Funeral", "Funeral", FuneralSections()),
                new TemplateDefinition("Simple Memorial", "Funeral", SimpleFuneralSections()),
            },
            ["Wedding"] = new()
            {
                new TemplateDefinition("Classic Wedding", "Wedding", WeddingSections()),
                new TemplateDefinition("Garden Wedding", "Wedding", WeddingSections()),
            },
            ["ChurchService"] = new()
            {
                new TemplateDefinition("Sunday Service", "ChurchService", ChurchSections()),
                new TemplateDefinition("Special Service", "ChurchService", ChurchSections()),
            },
            ["Celebration"] = new()
            {
                new TemplateDefinition("Birthday Party", "Celebration", CelebrationSections()),
                new TemplateDefinition("Anniversary", "Celebration", CelebrationSections()),
            },
        };
    }

    // Get templates for a specific event type
    public static List<TemplateDefinition> GetTemplatesForType(string eventType)
    {
        var all = GetAllTemplates();
        return all.TryGetValue(eventType, out var templates) ? templates : new();
    }

    // Get a specific template by event type and name
    public static TemplateDefinition? GetTemplate(string eventType, string templateName)
    {
        return GetTemplatesForType(eventType)
            .FirstOrDefault(t => t.Name == templateName);
    }

    // Build ProgramSection rows from a template definition
    public static List<ProgramSection> BuildSections(TemplateDefinition template, int programId)
    {
        return template.Sections
            .Select((def, index) => new ProgramSection
            {
                ProgramId = programId,
                SectionKey = def.Key,
                Title = def.Title,
                SectionType = def.Type,
                Position = index,
                IsEnabled = true,
                IsRequired = def.IsRequired,
                TextContent = def.DefaultText,
            })
            .ToList();
    }

    // --- Section definitions per event type ---

    private static List<SectionDefinition> FuneralSections() => new()
    {
        new("cover",           "Cover Photo",       "cover",   true,  null),
        new("person_name",     "In Loving Memory",  "text",    true,  "Enter the name of the person being remembered"),
        new("birth_death",     "Birth & Death",     "text",    true,  "Born: [Date]\nPassed: [Date]"),
        new("order_of_service","Order of Service",  "text",    true,  "1. Opening Prayer\n2. Hymn\n3. Scripture Reading\n4. Eulogy\n5. Closing Prayer"),
        new("tribute",         "Tribute / Message", "text",    false, "Share a tribute or message here..."),
        new("gallery",         "Photo Gallery",     "gallery", false, null),
    };

    private static List<SectionDefinition> SimpleFuneralSections() => new()
    {
        new("cover",           "Cover Photo",       "cover",   true,  null),
        new("person_name",     "In Loving Memory",  "text",    true,  "Enter the name of the person being remembered"),
        new("birth_death",     "Birth & Death",     "text",    true,  "Born: [Date]\nPassed: [Date]"),
        new("order_of_service","Order of Service",  "text",    true,  "1. Opening Prayer\n2. Eulogy\n3. Closing Prayer"),
        new("gallery",         "Photo Gallery",     "gallery", false, null),
    };

    private static List<SectionDefinition> WeddingSections() => new()
    {
        new("cover",           "Cover Photo",       "cover",   true,  null),
        new("couple_names",    "The Couple",        "text",    true,  "[Partner 1] & [Partner 2]"),
        new("date_venue",      "Date & Venue",      "text",    true,  "Date: [Date]\nVenue: [Venue Name]"),
        new("order_ceremony",  "Order of Ceremony", "text",    true,  "1. Processional\n2. Welcome\n3. Vows\n4. Ring Exchange\n5. Pronouncement\n6. Recessional"),
        new("bridal_party",    "Bridal Party",      "text",    false, "Maid of Honour: [Name]\nBest Man: [Name]\nBridesmaids: [Names]"),
        new("gallery",         "Photo Gallery",     "gallery", false, null),
        new("thank_you",       "Thank You",         "text",    false, "We are grateful for your presence on our special day..."),
    };

    private static List<SectionDefinition> ChurchSections() => new()
    {
        new("cover",           "Service Banner",    "cover",   false, null),
        new("service_title",   "Service Title",     "text",    true,  "Enter the service title and date"),
        new("scripture",       "Scripture",         "text",    true,  "Enter the key scripture for today's service"),
        new("worship_order",   "Worship Order",     "text",    true,  "1. Opening Prayer\n2. Praise & Worship\n3. Tithes & Offerings\n4. Scripture Reading\n5. Sermon\n6. Altar Call\n7. Closing Prayer"),
        new("sermon_notes",    "Sermon Notes",      "text",    false, "Title: [Sermon Title]\nKey Points:\n1.\n2.\n3."),
        new("announcements",   "Announcements",     "text",    false, "Enter church announcements here..."),
    };

    private static List<SectionDefinition> CelebrationSections() => new()
    {
        new("cover",           "Cover Photo",       "cover",   false, null),
        new("event_title",     "Event Title",       "text",    true,  "Enter the celebration title"),
        new("date_venue",      "Date & Venue",      "text",    true,  "Date: [Date]\nVenue: [Venue Name]"),
        new("programme",       "Programme",         "text",    true,  "1. Welcome\n2. Entertainment\n3. Speeches\n4. Cake Cutting\n5. Dancing"),
        new("gallery",         "Photo Gallery",     "gallery", false, null),
        new("message",         "Special Message",   "text",    false, "Add a special message or dedication here..."),
    };
}

// --- Value objects ---

public record TemplateDefinition(
    string Name,
    string EventType,
    List<SectionDefinition> Sections
);

public record SectionDefinition(
    string Key,
    string Title,
    string Type,        // "text" | "cover" | "gallery"
    bool IsRequired,
    string? DefaultText
);
