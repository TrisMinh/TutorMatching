// Một buổi trong lịch cá nhân với khoảng thời gian UTC.

using System.Net;

namespace TutorMatching.Gateway.Schedule.Application;

public sealed record ScheduleSession(Guid Id,DateTimeOffset StartAtUtc,DateTimeOffset EndAtUtc);
