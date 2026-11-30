namespace TutorMatching.Identity.Api.Authentication.Application;
public sealed record RegisterRequest(string Email, string Password, string Role, string? FullName = null);
public sealed record LoginRequest(string Email, string Password);
public sealed record RefreshRequest(string RefreshToken);
