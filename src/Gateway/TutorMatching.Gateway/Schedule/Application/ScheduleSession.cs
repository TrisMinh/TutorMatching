using System.Net;

namespace TutorMatching.Gateway.Schedule.Application;

public sealed record ScheduleSession(Guid Id,DateTimeOffset StartAtUtc,DateTimeOffset EndAtUtc);
