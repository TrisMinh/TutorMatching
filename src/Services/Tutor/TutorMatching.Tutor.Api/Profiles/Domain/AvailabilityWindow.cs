// Khoảng thời gian gia sư khai báo có thể dạy; chưa trừ booking hoặc khóa học.

namespace TutorMatching.Tutor.Api.Profiles.Domain;

public sealed class AvailabilityWindow
{
    private AvailabilityWindow()
    {
    }

    public Guid Id { get; private set; }
    public Guid TutorId { get; private set; }
    public DateTimeOffset StartAtUtc { get; private set; }
    public DateTimeOffset EndAtUtc { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    public static AvailabilityWindow Create(
        Guid tutorId,
        DateTimeOffset startAtUtc,
        DateTimeOffset endAtUtc,
        DateTimeOffset now)
    {
        if (startAtUtc.Offset != TimeSpan.Zero || endAtUtc.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("Availability must be expressed in UTC.");
        }

        if (startAtUtc.Second != 0 || startAtUtc.Millisecond != 0 || startAtUtc.Minute is not (0 or 30))
        {
            throw new ArgumentException("Availability must align to the 30-minute grid.", nameof(startAtUtc));
        }

        if (endAtUtc <= startAtUtc || endAtUtc.Minute is not (0 or 30) || endAtUtc.Second != 0)
        {
            throw new ArgumentException("Availability end must be after start and align to the 30-minute grid.", nameof(endAtUtc));
        }

        return new AvailabilityWindow
        {
            Id = Guid.NewGuid(),
            TutorId = tutorId,
            StartAtUtc = startAtUtc,
            EndAtUtc = endAtUtc,
            CreatedAtUtc = now,
        };
    }
}
