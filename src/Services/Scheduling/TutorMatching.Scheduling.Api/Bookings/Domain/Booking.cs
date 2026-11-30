// Booking đã xác nhận: người tham gia, khoảng giờ, hold nguồn và chính sách hủy được lưu tại thời điểm đặt.

namespace TutorMatching.Scheduling.Api.Bookings.Domain;

public sealed class Booking
{
    private Booking()
    {
    }

    public Guid Id { get; private set; }
    public Guid StudentId { get; private set; }
    public Guid StudentUserId { get; private set; }
    public Guid TutorId { get; private set; }
    public Guid TutorUserId { get; private set; }
    public Guid SubjectId { get; private set; }
    public DateTimeOffset StartAtUtc { get; private set; }
    public DateTimeOffset EndAtUtc { get; private set; }
    public BookingStatus Status { get; private set; }
    public Guid SourceHoldId { get; private set; }
    public string? SourceHoldTokenHash { get; private set; }
    public DateTimeOffset ConfirmedAtUtc { get; private set; }
    public DateTimeOffset? CancelledAtUtc { get; private set; }
    public Guid? CancelledByUserId { get; private set; }
    public string? CancellationReason { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public int Version { get; private set; }
    public int CancellationNoticeHours { get; private set; } = 12;
    public DateTimeOffset CancellationDeadlineUtc => StartAtUtc.AddHours(-CancellationNoticeHours);

    // Lưu mức báo trước khi hủy vào booking để chính sách sau này đổi không làm đổi booking cũ.
    public void SetCancellationPolicy(int hours)
    {
        if (!new[] {0,6,12,24,48}.Contains(hours)) throw new ArgumentOutOfRangeException(nameof(hours));
        CancellationNoticeHours = hours;
    }
    public TimeSlot Slot => TimeSlot.Create(StartAtUtc, EndAtUtc);

    // Tạo booking Confirmed từ dữ liệu hold; chưa tự ghi database ở bước này.
    public static Booking ConfirmFromHold(
        Guid sourceHoldId,
        Guid studentId,
        Guid studentUserId,
        Guid tutorId,
        Guid tutorUserId,
        Guid subjectId,
        TimeSlot slot,
        DateTimeOffset now,string? tokenHash=null) => new()
        {
            Id = Guid.NewGuid(),
            SourceHoldId = sourceHoldId,
            SourceHoldTokenHash = tokenHash,
            StudentId = studentId,
            StudentUserId = studentUserId,
            TutorId = tutorId,
            TutorUserId = tutorUserId,
            SubjectId = subjectId,
            StartAtUtc = slot.StartAtUtc,
            EndAtUtc = slot.EndAtUtc,
            Status = BookingStatus.Confirmed,
            ConfirmedAtUtc = now,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            Version = 1,
        };

    // Chỉ người tham gia được đổi booking sang Cancelled; trả false nếu đã hủy trước đó.
    public bool Cancel(Guid actorUserId, string reason, DateTimeOffset now)
    {
        if (actorUserId != StudentUserId && actorUserId != TutorUserId)
        {
            throw new UnauthorizedAccessException("Only booking participants can cancel a booking.");
        }

        if (Status == BookingStatus.Cancelled)
        {
            return false;
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        Status = BookingStatus.Cancelled;
        CancelledAtUtc = now;
        CancelledByUserId = actorUserId;
        CancellationReason = reason.Trim();
        UpdatedAtUtc = now;
        Version++;
        return true;
    }
}
