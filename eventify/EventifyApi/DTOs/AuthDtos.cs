namespace EventifyApi.DTOs;

// ── Request DTOs ──────────────────────────────────────────────────────────────

/// <summary>Request body for POST /api/auth/register</summary>
public record RegisterRequest(string Name, string Email, string Password);

/// <summary>Request body for POST /api/auth/login</summary>
public record LoginRequest(string Email, string Password);

// ── Response DTOs ─────────────────────────────────────────────────────────────

/// <summary>Returned user info (never includes password hash)</summary>
public record UserDto(int Id, string Name, string Email, DateTime CreatedAt);

/// <summary>Response for both register and login</summary>
public record AuthResponse(string Token, UserDto User);
