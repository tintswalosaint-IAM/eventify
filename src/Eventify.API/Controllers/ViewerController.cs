// Public endpoint — anyone with the link can view a published program.
// Handles optional password protection.
using Eventify.API.Data;
using Eventify.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eventify.API.Controllers;

[ApiController]
[Route("api/view")]
public class ViewerController : ControllerBase
{
    private readonly AppDbContext _db;

    public ViewerController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/view/{slug} — fetch a published program by its slug
    // Optional header: X-Program-Password for password-protected programs
    [HttpGet("{slug}")]
    public async Task<IActionResult> GetPublished(string slug)
    {
        var program = await _db.Programs
            .Include(p => p.Sections)
            .FirstOrDefaultAsync(p => p.Slug == slug && p.IsPublished);

        if (program == null)
            return NotFound(new { error = "Program not found or not published." });

        // Check password if protection is enabled
        if (program.PasswordHash != null)
        {
            var submittedPassword = Request.Headers["X-Program-Password"].FirstOrDefault();
            if (string.IsNullOrEmpty(submittedPassword))
                return StatusCode(403, new { error = "This program is password protected.", requiresPassword = true });

            if (!BCrypt.Net.BCrypt.Verify(submittedPassword, program.PasswordHash))
                return StatusCode(403, new { error = "Incorrect password.", requiresPassword = true });
        }

        // Return only enabled sections, in order
        var dto = new ProgramDto
        {
            Id = program.Id,
            EventName = program.EventName,
            EventType = program.EventType,
            TemplateName = program.TemplateName,
            EventDate = program.EventDate.ToString("yyyy-MM-dd"),
            EventTime = program.EventTime,
            Location = program.Location,
            Description = program.Description,
            IsPublished = program.IsPublished,
            Slug = program.Slug,
            HasPassword = program.PasswordHash != null,
            CreatedAt = program.CreatedAt,
            UpdatedAt = program.UpdatedAt,
            Sections = program.Sections
                .Where(s => s.IsEnabled)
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

        return Ok(dto);
    }
}
