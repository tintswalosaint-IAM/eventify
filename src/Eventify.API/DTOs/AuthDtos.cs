// Data Transfer Objects for authentication endpoints
namespace Eventify.API.DTOs;

public record RegisterRequest(string Name, string Email, string Password);

public record LoginRequest(string Email, string Password);

public record AuthResponse(int UserId, string Name, string Email, string Token);
