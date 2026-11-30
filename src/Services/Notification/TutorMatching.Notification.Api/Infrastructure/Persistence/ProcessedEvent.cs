// Lưu EventId đã xử lý để lần giao lại không tạo trùng thông báo/reminder.

namespace TutorMatching.Notification.Api.Infrastructure.Persistence;

public sealed class ProcessedEvent
{
    public Guid EventId { get; init; }
    public string EventType { get; init; } = string.Empty;
    public int EventVersion { get; init; }
    public DateTimeOffset ProcessedAtUtc { get; init; }
}
