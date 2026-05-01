using EventifyApi.Data;
using EventifyApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace EventifyApi.Endpoints;

/// <summary>
/// Template endpoints — public, no auth required.
/// GET /api/templates              — list all active templates
/// GET /api/templates?eventType=X  — filter by event type
/// </summary>
public static class TemplateEndpoints
{
    public static void MapTemplateEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/templates").WithTags("Templates");

        group.MapGet("/", async (string? eventType, AppDbContext db) =>
        {
            var query = db.Templates
                .Include(t => t.SectionDefs)
                .Where(t => t.IsActive);

            // Optional filter by event type
            if (!string.IsNullOrWhiteSpace(eventType))
                query = query.Where(t => t.EventType == eventType);

            var templates = await query
                .OrderBy(t => t.EventType)
                .ThenBy(t => t.Name)
                .ToListAsync();

            var result = templates.Select(t => new TemplateDto(
                t.Id,
                t.Name,
                t.EventType,
                t.Description,
                t.SectionDefs
                    .OrderBy(s => s.Position)
                    .Select(s => new TemplateSectionDefDto(
                        s.Id, s.Name, s.Type, s.Position, s.IsRequired, s.Placeholder))
                    .ToList()
            ));

            return Results.Ok(result);
        })
        .WithSummary("List active templates, optionally filtered by event type")
        .AllowAnonymous();
    }
}
