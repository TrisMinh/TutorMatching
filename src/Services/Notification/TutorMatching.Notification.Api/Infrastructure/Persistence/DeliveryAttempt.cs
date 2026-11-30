// Nhật ký từng lần gửi reminder, gồm trạng thái và lỗi để theo dõi retry.

namespace TutorMatching.Notification.Api.Infrastructure.Persistence;

public sealed class DeliveryAttempt
{
    public Guid Id { get; init; }
    public Guid? NotificationId { get; init; }
    public Guid? ReminderId { get; init; }
    public string Channel { get; init; } = string.Empty;
    public int AttemptNo { get; init; }
    public string Status { get; init; } = string.Empty;
    public string? ProviderMessageId { get; init; }
    public string? ErrorCode { get; init; }
    public DateTimeOffset StartedAtUtc { get; init; }
    public DateTimeOffset? CompletedAtUtc { get; init; }
}
