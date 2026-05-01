// Handles user registration and login.
// For the MVP we use a simple JWT-like token (base64 userId) stored in localStorage.
// This is intentionally simplified — not production-grade auth.
using Eventify.API.Data;
using Eventify.API.DTOs;
using Eventify.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eventify.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;

    public AuthController(AppDbContext db)
    {
        _db = db;
    }

    // POST /api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest(new { error = "Email and password are required." });

        if (req.Password.Length < 6)
            return BadRequest(new { error = "Password must be at least 6 characters." });

        // Check if email is already taken
        var exists = await _db.Users.AnyAsync(u => u.Email == req.Email.ToLower());
        if (exists)
            return Conflict(new { error = "An account with this email already exists." });

        // Hash the password with bcrypt before storing
        var user = new User
        {
            Name = req.Name,
            Email = req.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new AuthResponse(user.Id, user.Name, user.Email, MakeToken(user.Id)));
    }

    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email.ToLower());

        // Generic error — don't reveal whether email or password was wrong
        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized(new { error = "Invalid email or password." });

        return Ok(new AuthResponse(user.Id, user.Name, user.Email, MakeToken(user.Id)));
    }

    // Simple MVP token: base64-encoded userId.
    // Replace with proper JWT in production.
    private static string MakeToken(int userId)
        => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(userId.ToString()));
}
