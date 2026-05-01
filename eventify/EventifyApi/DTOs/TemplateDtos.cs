namespace EventifyApi.DTOs;

// ── Response DTOs ─────────────────────────────────────────────────────────────

/// <summary>Template section definition shown in template preview</summary>
public record TemplateSectionDefDto(
    int Id,
    string Name,
    string Type,
    int Position,
    bool IsRequired,
    string? Placeholder
);

/// <summary>Template card shown during template selection</summary>
public record TemplateDto(
    int Id,
    string Name,
    string EventType,
    string Description,
    List<TemplateSectionDefDto> SectionDefs
);
