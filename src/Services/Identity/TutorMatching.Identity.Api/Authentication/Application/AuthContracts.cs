// Các kiểu đầu vào của API đăng ký, đăng nhập và làm mới/thu hồi phiên.

namespace TutorMatching.Identity.Api.Authentication.Application;
public sealed record RegisterRequest(string Email, string Password, string Role, string? FullName = null);
public sealed record LoginRequest(string Email, string Password);
public sealed record RefreshRequest(string RefreshToken);
