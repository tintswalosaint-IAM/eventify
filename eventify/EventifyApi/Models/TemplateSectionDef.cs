namespace EventifyApi.Models;

/// <summary>
/// Defines a section within a template (the blueprint).
/// When a user selects a template, ProgramSection rows are created from these definitions.
/// </summary>
public class TemplateSectionDef
{
    public int Id { get; set; }
    public int TemplateId { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Section type: Text, Gallery, CoverPhoto, OrderOfService
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Display order within the template (1-based)
    /// </summary>
    public int Position { get; set; }

    /// <summary>
    /// Required sections cannot be disabled without a warning
    /// </summary>
    public bool IsRequired { get; set; } = false;

    /// <summary>
    /// Hint text shown in the editor for this section
    /// </summary>
    public string? Placeholder { get; set; }

    // Navigation
    public Template Template { get; set; } = null!;
}
