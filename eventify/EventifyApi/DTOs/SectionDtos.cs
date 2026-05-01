namespace EventifyApi.DTOs;

// ── Request DTOs ──────────────────────────────────────────────────────────────

/// <summary>Request body for PUT /api/sections/{id}</summary>
public record UpdateSectionRequest(
    string? TextContent,
    string? ImageUrl,
    string? GalleryJson,
    bool? IsEnabled
);

/// <summary>Request body for POST /api/sections/reorder</summary>
public record ReorderSectionsRequest(int ProgramId, List<int> OrderedIds);

// ── Response DTOs ─────────────────────────────────────────────────────────────

/// <summary>Section data returned in program detail and editor</summary>
public record SectionDto(
    int Id,
    string Name,
    string Type,
    int Position,
    bool IsEnabled,
    bool IsRequired,
    string? TextContent,
    string? ImageUrl,
    string? GalleryJson
);
