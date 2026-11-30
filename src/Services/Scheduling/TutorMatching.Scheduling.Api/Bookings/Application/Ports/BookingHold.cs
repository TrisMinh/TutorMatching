// Thông tin giữ chỗ tạm thời: người tham gia, giờ học, hash token, hạn dùng và các khóa Redis.

namespace TutorMatching.Scheduling.Api.Bookings.Application.Ports;

public sealed record BookingHold(
    Guid HoldId,
    Guid StudentId,
    Guid StudentUserId,
    Guid TutorId,
    Guid TutorUserId,
    Guid SubjectId,
    DateTimeOffset StartAtUtc,
    DateTimeOffset EndAtUtc,
    string TokenHash,
    DateTimeOffset ExpiresAtUtc,
    IReadOnlyList<string> LockKeys, int CancellationNoticeHours = 12);
