namespace EventifyApi.Models;

/// <summary>
/// A predefined event program template (e.g. Funeral, Wedding).
/// Templates define the default sections for a program.
/// </summary>
public class Template
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Event type this template is designed for: Funeral, Wedding, ChurchService, Celebration
    /// </summary>
    public string EventType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    // Navigation: template has many section definitions
    public List<TemplateSectionDef> SectionDefs { get; set; } = new();
}
