using EventifyApi.Data;
using EventifyApi.DTOs;
using EventifyApi.Services;
using Microsoft.EntityFrameworkCore;

namespace EventifyApi.Endpoints;

/// <summary>
/// Section editing endpoints — all require authentication.
/// PUT  /api/sections/{id}    — update section content
/// POST /api/sections/reorder — reorder sections within a program
/// </summary>
public static class SectionEndpoints
{
    public static void MapSectionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/sections").WithTags("Sections");

        // ── PUT /api/sections/{id} — update section content ────────────────
        group.MapPut("/{id:int}", async (int id, UpdateSectionRequest req, HttpContext ctx, AppDbContext db) =>
        {
            var userId = AuthService.GetUserId(ctx);
            if (userId == 0) return Results.Unauthorized();

            // Load section and verify ownership via the program
            var section = await db.ProgramSections
                .Include(s => s.Program)
                .FirstOrDefaultAsync(s => s.Id == id && s.Program.UserId == userId);

            if (section == null) return Results.NotFound();

            // Apply updates (only update fields that were provided)
            if (req.TextContent != null) section.TextContent = req.TextContent;
            if (req.ImageUrl != null) section.ImageUrl = req.ImageUrl;
            if (req.GalleryJson != null) section.GalleryJson = req.GalleryJson;
            if (req.IsEnabled.HasValue) section.IsEnabled = req.IsEnabled.Value;

            // Update the parent program's UpdatedAt timestamp
            section.Program.UpdatedAt = DateTime.UtcNow;

            await db.SaveChangesAsync();

            return Results.Ok(new { success = true });
        })
        .WithSummary("Update section content (auto-save)")
        .RequireAuthorization();

        // ── POST /api/sections/reorder — reorder sections ──────────────────
        group.MapPost("/reorder", async (ReorderSectionsRequest req, HttpContext ctx, AppDbContext db) =>
        {
            var userId = AuthService.GetUserId(ctx);
            if (userId == 0) return Results.Unauthorized();

            // Verify the program belongs to the user
            var program = await db.Programs
                .Include(p => p.Sections)
                .FirstOrDefaultAsync(p => p.Id == req.ProgramId && p.UserId == userId);

            if (program == null) return Results.NotFound();

            // Validate that all provided IDs belong to this program
            var sectionIds = program.Sections.Select(s => s.Id).ToHashSet();
            if (!req.OrderedIds.All(id => sectionIds.Contains(id)))
                return Results.BadRequest(new { error = "Invalid section IDs" });

            // Update positions based on the new order
            for (int i = 0; i < req.OrderedIds.Count; i++)
            {
                var section = program.Sections.First(s => s.Id == req.OrderedIds[i]);
                section.Position = i + 1; // 1-based positions
            }

            program.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();

            return Results.Ok(new { success = true });
        })
        .WithSummary("Reorder sections within a program")
        .RequireAuthorization();
    }
}
