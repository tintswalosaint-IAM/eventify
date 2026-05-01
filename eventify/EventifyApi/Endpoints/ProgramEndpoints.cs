using EventifyApi.Data;
using EventifyApi.DTOs;
using EventifyApi.Models;
using EventifyApi.Services;
using Microsoft.EntityFrameworkCore;

namespace EventifyApi.Endpoints;

/// <summary>
/// Program CRUD endpoints — all require authentication except the public view.
/// </summary>
public static class ProgramEndpoints
{
    public static void MapProgramEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/programs").WithTags("Programs");

        // ── GET /api/programs — list user's programs ───────────────────────
        group.MapGet("/", async (HttpContext ctx, AppDbContext db) =>
        {
            var userId = AuthService.GetUserId(ctx);
            if (userId == 0) return Results.Unauthorized();

            var programs = await db.Programs
                .Where(p => p.UserId == userId)
                .Include(p => p.Template)
                .OrderByDescending(p => p.UpdatedAt)
                .ToListAsync();

            var result = programs.Select(p => new ProgramSummaryDto(
                p.Id, p.EventName, p.EventType, p.EventDate, p.EventTime,
                p.Location, p.IsPublished, p.Slug,
                p.PasswordHash != null, p.CreatedAt, p.UpdatedAt));

            return Results.Ok(result);
        })
        .WithSummary("List the authenticated user's programs")
        .RequireAuthorization();

        // ── POST /api/programs — create program ────────────────────────────
        group.MapPost("/", async (CreateProgramRequest req, HttpContext ctx, AppDbContext db) =>
        {
            var userId = AuthService.GetUserId(ctx);
            if (userId == 0) return Results.Unauthorized();

            // Validate template exists
            var template = await db.Templates
                .Include(t => t.SectionDefs)
                .FirstOrDefaultAsync(t => t.Id == req.TemplateId && t.IsActive);

            if (template == null)
                return Results.BadRequest(new { error = "Template not found or inactive" });

            if (string.IsNullOrWhiteSpace(req.EventName))
                return Results.BadRequest(new { error = "Event name is required" });

            var now = DateTime.UtcNow;

            // Create the program
            var program = new EventProgram
            {
                UserId = userId,
                TemplateId = req.TemplateId,
                EventName = req.EventName.Trim(),
                EventType = req.EventType,
                EventDate = req.EventDate,
                EventTime = req.EventTime,
                Location = req.Location,
                Description = req.Description,
                CreatedAt = now,
                UpdatedAt = now,
            };

            // Instantiate sections from the template definition
            program.Sections = template.SectionDefs
                .OrderBy(s => s.Position)
                .Select(s => new ProgramSection
                {
                    Name = s.Name,
                    Type = s.Type,
                    Position = s.Position,
                    IsEnabled = true,
                    IsRequired = s.IsRequired,
                })
                .ToList();

            db.Programs.Add(program);
            await db.SaveChangesAsync();

            return Results.Created($"/api/programs/{program.Id}",
                new { id = program.Id });
        })
        .WithSummary("Create a new program from a template")
        .RequireAuthorization();

        // ── GET /api/programs/{id} — get program detail ────────────────────
        group.MapGet("/{id:int}", async (int id, HttpContext ctx, AppDbContext db) =>
        {
            var userId = AuthService.GetUserId(ctx);
            if (userId == 0) return Results.Unauthorized();

            var program = await db.Programs
                .Include(p => p.Template)
                .Include(p => p.Sections)
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (program == null) return Results.NotFound();

            return Results.Ok(MapToDetail(program));
        })
        .WithSummary("Get a program with all sections")
        .RequireAuthorization();

        // ── PUT /api/programs/{id} — update program details ────────────────
        group.MapPut("/{id:int}", async (int id, UpdateProgramRequest req, HttpContext ctx, AppDbContext db) =>
        {
            var userId = AuthService.GetUserId(ctx);
            if (userId == 0) return Results.Unauthorized();

            var program = await db.Programs
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (program == null) return Results.NotFound();

            if (req.EventName != null) program.EventName = req.EventName.Trim();
            if (req.EventType != null) program.EventType = req.EventType;
            if (req.EventDate.HasValue) program.EventDate = req.EventDate.Value;
            if (req.EventTime != null) program.EventTime = req.EventTime;
            if (req.Location != null) program.Location = req.Location;
            if (req.Description != null) program.Description = req.Description;
            program.UpdatedAt = DateTime.UtcNow;

            await db.SaveChangesAsync();
            return Results.Ok(new { success = true });
        })
        .WithSummary("Update program details")
        .RequireAuthorization();

        // ── DELETE /api/programs/{id} — delete program ─────────────────────
        group.MapDelete("/{id:int}", async (int id, HttpContext ctx, AppDbContext db) =>
        {
            var userId = AuthService.GetUserId(ctx);
            if (userId == 0) return Results.Unauthorized();

            var program = await db.Programs
                .Include(p => p.Media)
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (program == null) return Results.NotFound();

            // Delete uploaded files from disk
            foreach (var media in program.Media)
            {
                var filePath = Path.Combine("wwwroot", media.Url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(filePath)) File.Delete(filePath);
            }

            db.Programs.Remove(program);
            await db.SaveChangesAsync();

            return Results.Ok(new { success = true });
        })
        .WithSummary("Delete a program and all its media")
        .RequireAuthorization();

        // ── POST /api/programs/{id}/duplicate ──────────────────────────────
        group.MapPost("/{id:int}/duplicate", async (int id, HttpContext ctx, AppDbContext db) =>
        {
            var userId = AuthService.GetUserId(ctx);
            if (userId == 0) return Results.Unauthorized();

            var original = await db.Programs
                .Include(p => p.Sections)
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (original == null) return Results.NotFound();

            var now = DateTime.UtcNow;

            // Deep copy the program
            var copy = new EventProgram
            {
                UserId = userId,
                TemplateId = original.TemplateId,
                EventName = original.EventName + " (Copy)",
                EventType = original.EventType,
                EventDate = original.EventDate,
                EventTime = original.EventTime,
                Location = original.Location,
                Description = original.Description,
                IsPublished = false, // copies start unpublished
                Slug = null,         // new slug will be generated on publish
                CreatedAt = now,
                UpdatedAt = now,
            };

            // Deep copy all sections
            copy.Sections = original.Sections.Select(s => new ProgramSection
            {
                Name = s.Name,
                Type = s.Type,
                Position = s.Position,
                IsEnabled = s.IsEnabled,
                IsRequired = s.IsRequired,
                TextContent = s.TextContent,
                ImageUrl = s.ImageUrl,
                GalleryJson = s.GalleryJson,
            }).ToList();

            db.Programs.Add(copy);
            await db.SaveChangesAsync();

            return Results.Ok(new { id = copy.Id });
        })
        .WithSummary("Duplicate a program with all its sections")
        .RequireAuthorization();

        // ── POST /api/programs/{id}/publish ────────────────────────────────
        group.MapPost("/{id:int}/publish", async (int id, PublishRequest? req, HttpContext ctx,
            AppDbContext db, SlugService slugService, AuthService auth) =>
        {
            var userId = AuthService.GetUserId(ctx);
            if (userId == 0) return Results.Unauthorized();

            var program = await db.Programs
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (program == null) return Results.NotFound();

            // Generate slug only on first publish — keep it stable after that
            if (string.IsNullOrEmpty(program.Slug))
                program.Slug = await slugService.GenerateUniqueSlugAsync(program.EventName);

            program.IsPublished = true;
            program.UpdatedAt = DateTime.UtcNow;

            // Optional password protection
            if (req?.Password != null)
            {
                if (req.Password.Length < 1)
                    return Results.BadRequest(new { error = "Password cannot be empty" });
                program.PasswordHash = auth.HashPassword(req.Password);
            }

            await db.SaveChangesAsync();

            return Results.Ok(new { slug = program.Slug, url = $"/p/{program.Slug}" });
        })
        .WithSummary("Publish a program and generate its shareable URL")
        .RequireAuthorization();

        // ── POST /api/programs/{id}/unpublish ──────────────────────────────
        group.MapPost("/{id:int}/unpublish", async (int id, HttpContext ctx, AppDbContext db) =>
        {
            var userId = AuthService.GetUserId(ctx);
            if (userId == 0) return Results.Unauthorized();

            var program = await db.Programs
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (program == null) return Results.NotFound();

            program.IsPublished = false;
            program.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();

            return Results.Ok(new { success = true });
        })
        .WithSummary("Unpublish a program")
        .RequireAuthorization();

        // ── GET /api/programs/public/{slug} — public view ──────────────────
        // NOTE: This route must be defined AFTER the /{id:int} routes to avoid conflicts
        group.MapGet("/public/{slug}", async (string slug, string? password, AppDbContext db, AuthService auth) =>
        {
            var program = await db.Programs
                .Include(p => p.Template)
                .Include(p => p.Sections)
                .FirstOrDefaultAsync(p => p.Slug == slug);

            // Return 404 for unpublished or non-existent programs
            if (program == null || !program.IsPublished)
                return Results.NotFound(new { error = "Program not found" });

            // Check password if protected
            if (program.PasswordHash != null)
            {
                if (string.IsNullOrEmpty(password))
                    return Results.Json(new { passwordRequired = true }, statusCode: 401);

                if (!auth.VerifyPassword(password, program.PasswordHash))
                    return Results.Json(new { error = "Incorrect password" }, statusCode: 401);
            }

            return Results.Ok(MapToDetail(program));
        })
        .WithSummary("Public view of a published program by slug")
        .AllowAnonymous();
    }

    /// <summary>Maps an EventProgram entity to the full detail DTO.</summary>
    private static ProgramDetailDto MapToDetail(EventProgram p) => new(
        p.Id,
        p.EventName,
        p.EventType,
        p.EventDate,
        p.EventTime,
        p.Location,
        p.Description,
        p.IsPublished,
        p.Slug,
        p.PasswordHash != null,
        p.TemplateId,
        p.Template?.Name ?? "",
        p.CreatedAt,
        p.UpdatedAt,
        p.Sections
            .OrderBy(s => s.Position)
            .Select(s => new SectionDto(
                s.Id, s.Name, s.Type, s.Position,
                s.IsEnabled, s.IsRequired,
                s.TextContent, s.ImageUrl, s.GalleryJson))
            .ToList()
    );
}
