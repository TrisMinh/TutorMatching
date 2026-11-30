// Hợp đồng tạo/đọc/giải phóng hold; nghiệp vụ dùng interface, Redis là lớp triển khai.

namespace TutorMatching.Scheduling.Api.Bookings.Application.Ports;

public interface IBookingHoldStore
{
    Task<HoldCreationResult> TryCreateAsync(
        Guid studentId,
        Guid studentUserId,
        Guid tutorId,
        Guid tutorUserId,
        Guid subjectId,
        DateTimeOffset startAtUtc,
        CancellationToken cancellationToken, int cancellationNoticeHours = 12);

    Task<BookingHold?> GetAsync(Guid holdId, CancellationToken cancellationToken);

    Task ReleaseAsync(BookingHold hold, CancellationToken cancellationToken);
}
