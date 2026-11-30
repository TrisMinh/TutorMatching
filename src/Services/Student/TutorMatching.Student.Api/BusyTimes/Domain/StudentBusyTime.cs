// Lịch bận cá nhân theo khoảng UTC, có thể lặp lại theo tuần.

namespace TutorMatching.Student.Api.BusyTimes.Domain;

public sealed class StudentBusyTime
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Label { get; set; } = string.Empty;
    public DateTimeOffset StartAtUtc { get; set; }
    public DateTimeOffset EndAtUtc { get; set; }
    public int RepeatWeeks { get; set; } = 1;
}
