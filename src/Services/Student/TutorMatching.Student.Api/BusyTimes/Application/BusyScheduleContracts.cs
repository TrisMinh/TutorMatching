// Dữ liệu đầu vào và truy vấn của lịch bận cá nhân.

namespace TutorMatching.Student.Api.BusyTimes.Application;
public sealed record BusyTimeInput(string Label, DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc, int RepeatWeeks = 1);
