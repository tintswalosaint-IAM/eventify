namespace EventifyApi.DTOs;

// ── Request DTOs ──────────────────────────────────────────────────────────────

/// <summary>Request body for POST /api/programs</summary>
public record CreateProgramRequest(
    string EventName,
    string EventType,
    DateTime EventDate,
    string? EventTime,
    string? Location,
    string? Description,
    int TemplateId
);

/// <summary>Request body for PUT /api/programs/{id}</summary>
public record UpdateProgramRequest(
    string? EventName,
    string? EventType,
    DateTime? EventDate,
    string? EventTime,
    string? Location,
    string? Description
);

/// <summary>Request body for POST /api/programs/{id}/publish (optional password)</summary>
public record PublishRequest(string? Password);

// ── Response DTOs ─────────────────────────────────────────────────────────────

/// <summary>Summary card shown on the dashboard</summary>
public record ProgramSummaryDto(
    int Id,
    string EventName,
    string EventType,
    DateTime EventDate,
    string? EventTime,
    string? Location,
    bool IsPublished,
    string? Slug,
    bool IsPasswordProtected,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

/// <summary>Full program detail including sections</summary>
public record ProgramDetailDto(
    int Id,
    string EventName,
    string EventType,
    DateTime EventDate,
    string? EventTime,
    string? Location,
    string? Description,
    bool IsPublished,
    string? Slug,
    bool IsPasswordProtected,
    int TemplateId,
    string TemplateName,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<SectionDto> Sections
);
