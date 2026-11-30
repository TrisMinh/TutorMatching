// Bản ghi xác minh email: hash mã, thời hạn, số lần thử và thời điểm gửi.

namespace TutorMatching.Identity.Api.Verification.Domain;

public sealed class EmailVerification
{
    public Guid UserId { get; set; }
    public string CodeHash { get; set; } = string.Empty;
    public DateTimeOffset SentAtUtc { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public int FailedAttempts { get; set; }
}
