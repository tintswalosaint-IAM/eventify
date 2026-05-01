// Core controller for the program lifecycle:
// create → edit sections → preview → publish → share
using Eventify.API.Data;
using Eventify.API.DTOs;
using Eventify.API.Models;
using Eventify.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eventify.API.Controllers;

[ApiController]
[Route("api/programs")]
public class ProgramsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProgramsController(AppDbContext db)
    {
        _db = db;
    }

    // --- Auth helper ---
    // Reads the userId from the Authorization header (our simple base64 token)
    private int? GetUserId()
    {
        var auth = Request.Headers["Authorization"].FirstOrDefault();
        if (auth == null) return null;
        var token = auth.Replace("Bearer ", "").Trim();
        try
        {
            var decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(token));
            return int.TryParse(decoded, out var id) ? id : null;
        }
        catch { return null; }
    }

    // --- Map model to DTO ---
    private static ProgramDto ToDto(Models.Program p) => new()
    {
        Id = p.Id,
        EventName = p.EventName,
        EventType = p.EventType,
        TemplateName = p.TemplateName,
        EventDate = p.EventDate.ToString("yyyy-MM-dd"),
        EventTime = p.EventTime,
        Location = p.Location,
        Description = p.Description,
        IsPublished = p.IsPublished,
        Slug = p.Slug,
        HasPassword = p.PasswordHash != null,
        CreatedAt = p.CreatedAt,
        UpdatedAt = p.UpdatedAt,
        Sections = p.Sections
            .OrderBy(s => s.Position)
            .Select(s => new SectionDto
            {
                Id = s.Id,
                SectionKey = s.SectionKey,
                Title = s.Title,
                SectionType = s.SectionType,
                TextContent = s.TextContent,
                ImageUrl = s.ImageUrl,
                GalleryJson = s.GalleryJson,
                Position = s.Position,
                IsEnabled = s.IsEnabled,
                IsRequired = s.IsRequired,
            }).ToList()
    };

    // GET /api/programs — list all programs for the logged-in user
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var programs = await _db.Programs
            .Where(p => p.UserId == userId)
            .Include(p => p.Sections)
            .OrderByDescending(p => p.UpdatedAt)
            .ToListAsync();

        return Ok(programs.Select(ToDto));
    }

    // GET /api/programs/{id} — get a single program (must be owner)
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var program = await _db.Programs
            .Include(p => p.Sections)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (program == null) return NotFound();
        return Ok(ToDto(program));
    }

    // POST /api/programs — create a new program from a template
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProgramRequest req)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        // Validate the template exists
        var template = TemplateService.GetTemplate(req.EventType, req.TemplateName);
        if (template == null)
            return BadRequest(new { error = $"Template '{req.TemplateName}' not found for event type '{req.EventType}'." });

        if (!DateTime.TryParse(req.EventDate, out var eventDate))
            return BadRequest(new { error = "Invalid event date format." });

        var program = new Models.Program
        {
            UserId = userId.Value,
            EventName = req.EventName,
            EventType = req.EventType,
            TemplateName = req.TemplateName,
            EventDate = eventDate,
            EventTime = req.EventTime,
            Location = req.Location,
            Description = req.Description,
        };

        _db.Programs.Add(program);
        await _db.SaveChangesAsync(); // save to get the Id

        // Build sections from the template definition
        var sections = TemplateService.BuildSections(template, program.Id);
        _db.ProgramSections.AddRange(sections);
        await _db.SaveChangesAsync();

        // Reload with sections
        await _db.Entry(program).Collection(p => p.Sections).LoadAsync();
        return CreatedAtAction(nameof(GetOne), new { id = program.Id }, ToDto(program));
    }

    // PUT /api/programs/{id} — update event details (not sections)
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProgramRequest req)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var program = await _db.Programs
            .Include(p => p.Sections)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (program == null) return NotFound();

        if (!DateTime.TryParse(req.EventDate, out var eventDate))
            return BadRequest(new { error = "Invalid event date format." });

        program.EventName = req.EventName;
        program.EventDate = eventDate;
        program.EventTime = req.EventTime;
        program.Location = req.Location;
        program.Description = req.Description;
        program.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(ToDto(program));
    }

    // DELETE /api/programs/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var program = await _db.Programs
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (program == null) return NotFound();

        _db.Programs.Remove(program); // sections cascade-delete
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // POST /api/programs/{id}/duplicate — copy a program with all its sections
    [HttpPost("{id}/duplicate")]
    public async Task<IActionResult> Duplicate(int id)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var original = await _db.Programs
            .Include(p => p.Sections)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (original == null) return NotFound();

        // Create a copy of the program
        var copy = new Models.Program
        {
            UserId = userId.Value,
            EventName = original.EventName + " (Copy)",
            EventType = original.EventType,
            TemplateName = original.TemplateName,
            EventDate = original.EventDate,
            EventTime = original.EventTime,
            Location = original.Location,
            Description = original.Description,
            IsPublished = false, // copies start unpublished
        };

        _db.Programs.Add(copy);
        await _db.SaveChangesAsync();

        // Deep-copy all sections
        var copiedSections = original.Sections.Select(s => new ProgramSection
        {
            ProgramId = copy.Id,
            SectionKey = s.SectionKey,
            Title = s.Title,
            SectionType = s.SectionType,
            TextContent = s.TextContent,
            ImageUrl = s.ImageUrl,
            GalleryJson = s.GalleryJson,
            Position = s.Position,
            IsEnabled = s.IsEnabled,
            IsRequired = s.IsRequired,
        }).ToList();

        _db.ProgramSections.AddRange(copiedSections);
        await _db.SaveChangesAsync();

        await _db.Entry(copy).Collection(p => p.Sections).LoadAsync();
        return Ok(ToDto(copy));
    }

    // POST /api/programs/{id}/publish — publish and generate a shareable slug
    [HttpPost("{id}/publish")]
    public async Task<IActionResult> Publish(int id, [FromBody] PublishRequest req)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var program = await _db.Programs
            .Include(p => p.Sections)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (program == null) return NotFound();

        // Generate a unique slug if not already set
        if (string.IsNullOrEmpty(program.Slug))
        {
            program.Slug = await GenerateUniqueSlug(program.EventName);
        }

        // Set optional password protection
        if (!string.IsNullOrWhiteSpace(req.Password))
        {
            program.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password);
        }
        else
        {
            program.PasswordHash = null; // remove password if not provided
        }

        program.IsPublished = true;
        program.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(ToDto(program));
    }

    // POST /api/programs/{id}/unpublish
    [HttpPost("{id}/unpublish")]
    public async Task<IActionResult> Unpublish(int id)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var program = await _db.Programs
            .Include(p => p.Sections)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (program == null) return NotFound();

        program.IsPublished = false;
        program.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(ToDto(program));
    }

    // --- Section endpoints ---

    // PUT /api/programs/{id}/sections/{sectionId} — update section content
    [HttpPut("{id}/sections/{sectionId}")]
    public async Task<IActionResult> UpdateSection(int id, int sectionId, [FromBody] UpdateSectionRequest req)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        // Verify ownership via the parent program
        var program = await _db.Programs.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
        if (program == null) return NotFound();

        var section = await _db.ProgramSections.FirstOrDefaultAsync(s => s.Id == sectionId && s.ProgramId == id);
        if (section == null) return NotFound();

        section.TextContent = req.TextContent;
        section.ImageUrl = req.ImageUrl;
        section.GalleryJson = req.GalleryJson;
        program.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(new SectionDto
        {
            Id = section.Id,
            SectionKey = section.SectionKey,
            Title = section.Title,
            SectionType = section.SectionType,
            TextContent = section.TextContent,
            ImageUrl = section.ImageUrl,
            GalleryJson = section.GalleryJson,
            Position = section.Position,
            IsEnabled = section.IsEnabled,
            IsRequired = section.IsRequired,
        });
    }

    // PUT /api/programs/{id}/sections/reorder — reorder sections
    [HttpPut("{id}/sections/reorder")]
    public async Task<IActionResult> ReorderSections(int id, [FromBody] ReorderSectionsRequest req)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var program = await _db.Programs
            .Include(p => p.Sections)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (program == null) return NotFound();

        // Assign new positions based on the submitted order
        for (int i = 0; i < req.SectionIds.Count; i++)
        {
            var section = program.Sections.FirstOrDefault(s => s.Id == req.SectionIds[i]);
            if (section != null) section.Position = i;
        }

        program.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(ToDto(program));
    }

    // PUT /api/programs/{id}/sections/{sectionId}/toggle — enable/disable a section
    [HttpPut("{id}/sections/{sectionId}/toggle")]
    public async Task<IActionResult> ToggleSection(int id, int sectionId, [FromBody] ToggleSectionRequest req)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        var program = await _db.Programs.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
        if (program == null) return NotFound();

        var section = await _db.ProgramSections.FirstOrDefaultAsync(s => s.Id == sectionId && s.ProgramId == id);
        if (section == null) return NotFound();

        // Required sections cannot be disabled
        if (section.IsRequired && !req.IsEnabled)
            return BadRequest(new { error = $"'{section.Title}' is a required section and cannot be disabled." });

        section.IsEnabled = req.IsEnabled;
        program.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(new { section.Id, section.IsEnabled });
    }

    // --- Slug generation ---
    private async Task<string> GenerateUniqueSlug(string eventName)
    {
        // Convert event name to URL-safe slug: "Smith's Wedding" → "smiths-wedding"
        var baseSlug = System.Text.RegularExpressions.Regex
            .Replace(eventName.ToLower(), @"[^a-z0-9\s-]", "")
            .Trim()
            .Replace(" ", "-");

        // Truncate to 40 chars and append a random 6-char suffix for uniqueness
        if (baseSlug.Length > 40) baseSlug = baseSlug[..40];

        string slug;
        bool taken;
        do
        {
            var suffix = GenerateRandomSuffix(6);
            slug = $"{baseSlug}-{suffix}";
            taken = await _db.Programs.AnyAsync(p => p.Slug == slug);
        } while (taken);

        return slug;
    }

    private static string GenerateRandomSuffix(int length)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
        var random = new Random();
        return new string(Enumerable.Range(0, length).Select(_ => chars[random.Next(chars.Length)]).ToArray());
    }
}
