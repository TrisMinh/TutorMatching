// Bản ghi token đặt lại mật khẩu: lưu hash, hạn dùng và thời điểm đã sử dụng.

namespace TutorMatching.Identity.Api.Accounts.Domain;

public sealed class PasswordReset
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = "";
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset? UsedAtUtc { get; set; }
}
