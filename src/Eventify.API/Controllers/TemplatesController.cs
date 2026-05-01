// Returns available templates for a given event type.
// The frontend uses this to show template choices during event creation.
using Eventify.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eventify.API.Controllers;

[ApiController]
[Route("api/templates")]
public class TemplatesController : ControllerBase
{
    // GET /api/templates?eventType=Funeral
    [HttpGet]
    public IActionResult GetTemplates([FromQuery] string eventType)
    {
        if (string.IsNullOrWhiteSpace(eventType))
            return BadRequest(new { error = "eventType is required." });

        var templates = TemplateService.GetTemplatesForType(eventType);

        if (!templates.Any())
            return NotFound(new { error = $"No templates found for event type '{eventType}'." });

        // Return just the names and section previews — enough for the selection UI
        var result = templates.Select(t => new
        {
            t.Name,
            t.EventType,
            SectionCount = t.Sections.Count,
            Sections = t.Sections.Select(s => new { s.Title, s.Type, s.IsRequired })
        });

        return Ok(result);
    }
}
