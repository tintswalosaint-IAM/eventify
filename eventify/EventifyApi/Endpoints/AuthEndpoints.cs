using EventifyApi.Data;
using EventifyApi.DTOs;
using EventifyApi.Models;
using EventifyApi.Services;
using Microsoft.EntityFrameworkCore;

namespace EventifyApi.Endpoints;

/// <summary>
/// Auth endpoints: register and login.
/// POST /api/auth/register — create account
/// POST /api/auth/login    — get JWT token
/// </summary>
public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        // ── Register ──────────────────────────────────────────────────────────
        group.MapPost("/register", async (RegisterRequest req, AppDbContext db, AuthService auth) =>
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(req.Name))
                return Results.BadRequest(new { error = "Name is required" });

            if (string.IsNullOrWhiteSpace(req.Email) || !req.Email.Contains('@'))
                return Results.BadRequest(new { error = "A valid email address is required" });

            if (string.IsNullOrWhiteSpace(req.Password) || req.Password.Length < 8)
                return Results.BadRequest(new { error = "Password must be at least 8 characters" });

            // Check for duplicate email
            var existing = await db.Users.AnyAsync(u => u.Email == req.Email.ToLowerInvariant());
            if (existing)
                return Results.Conflict(new { error = "An account with this email already exists" });

            // Create user with hashed password
            var user = new User
            {
                Name = req.Name.Trim(),
                Email = req.Email.ToLowerInvariant().Trim(),
                PasswordHash = auth.HashPassword(req.Password),
                CreatedAt = DateTime.UtcNow,
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();

            var token = auth.GenerateToken(user);
            var userDto = new UserDto(user.Id, user.Name, user.Email, user.CreatedAt);

            return Results.Ok(new AuthResponse(token, userDto));
        })
        .WithSummary("Register a new account")
        .AllowAnonymous();

        // ── Login ─────────────────────────────────────────────────────────────
        group.MapPost("/login", async (LoginRequest req, AppDbContext db, AuthService auth) =>
        {
            if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
                return Results.BadRequest(new { error = "Email and password are required" });

            // Look up user by email
            var user = await db.Users.FirstOrDefaultAsync(
                u => u.Email == req.Email.ToLowerInvariant().Trim());

            // Use a generic error message — don't reveal which field is wrong
            if (user == null || !auth.VerifyPassword(req.Password, user.PasswordHash))
                return Results.Unauthorized();

            var token = auth.GenerateToken(user);
            var userDto = new UserDto(user.Id, user.Name, user.Email, user.CreatedAt);

            return Results.Ok(new AuthResponse(token, userDto));
        })
        .WithSummary("Login and receive a JWT token")
        .AllowAnonymous();
    }
}
