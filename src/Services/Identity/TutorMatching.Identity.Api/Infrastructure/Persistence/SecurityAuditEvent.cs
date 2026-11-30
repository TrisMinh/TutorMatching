// Cấu trúc lưu dấu sự kiện bảo mật; khai báo bảng không đồng nghĩa mọi thao tác đã ghi audit.

namespace TutorMatching.Identity.Api.Infrastructure.Persistence;

public sealed class SecurityAuditEvent
{
    public Guid Id { get; init; }
    public Guid? UserId { get; init; }
    public string EventType { get; init; } = string.Empty;
    public string? IpHash { get; init; }
    public string? UserAgentHash { get; init; }
    public DateTimeOffset OccurredAtUtc { get; init; }
}
