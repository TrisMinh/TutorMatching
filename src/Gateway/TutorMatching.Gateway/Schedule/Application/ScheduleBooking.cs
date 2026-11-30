// Dữ liệu booking nhận từ Scheduling để ghép vào lịch cá nhân.

using System.Net;

namespace TutorMatching.Gateway.Schedule.Application;

public sealed record ScheduleBooking(Guid Id,Guid TutorId,Guid SubjectId,DateTimeOffset StartAtUtc,DateTimeOffset EndAtUtc,string Status);
