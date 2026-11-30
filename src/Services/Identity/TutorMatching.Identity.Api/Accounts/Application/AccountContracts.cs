// Dữ liệu đầu vào cho quên mật khẩu và đặt lại mật khẩu.

namespace TutorMatching.Identity.Api.Accounts.Application;
public sealed record ForgotPasswordInput(string Email);
public sealed record ResetPasswordInput(string Token, string Password);
