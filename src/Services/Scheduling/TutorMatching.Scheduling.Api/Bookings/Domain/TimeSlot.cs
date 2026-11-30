// Khoảng giờ học hợp lệ và phép kiểm tra giao nhau giữa hai khoảng thời gian.

namespace TutorMatching.Scheduling.Api.Bookings.Domain;

public readonly record struct TimeSlot
{
    private TimeSlot(DateTimeOffset startAtUtc, DateTimeOffset endAtUtc)
    {
        StartAtUtc = startAtUtc;
        EndAtUtc = endAtUtc;
    }

    public DateTimeOffset StartAtUtc { get; }
    public DateTimeOffset EndAtUtc { get; }

    // Kiểm tra khoảng thời gian UTC hợp lệ trước khi tạo TimeSlot.
    public static TimeSlot Create(DateTimeOffset startAtUtc, DateTimeOffset endAtUtc)
    {
        if (startAtUtc.Offset != TimeSpan.Zero || endAtUtc.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("Booking slots must be expressed in UTC.");
        }

        if (startAtUtc.Second != 0 || startAtUtc.Millisecond != 0 || startAtUtc.Minute is not (0 or 30))
        {
            throw new ArgumentException("Booking start must align to minute 00 or 30.", nameof(startAtUtc));
        }

        if (endAtUtc - startAtUtc != TimeSpan.FromMinutes(60))
        {
            throw new ArgumentException("A booking slot must last exactly 60 minutes.", nameof(endAtUtc));
        }

        return new TimeSlot(startAtUtc, endAtUtc);
    }

    // Hai khoảng giao nhau khi bắt đầu của mỗi khoảng nằm trước kết thúc khoảng kia; sát nhau không tính trùng.
    public bool Overlaps(TimeSlot other) => StartAtUtc < other.EndAtUtc && other.StartAtUtc < EndAtUtc;
}
