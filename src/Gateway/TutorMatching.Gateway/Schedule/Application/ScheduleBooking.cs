using System.Net;

namespace TutorMatching.Gateway.Schedule.Application;

public sealed record ScheduleBooking(Guid Id,Guid TutorId,Guid SubjectId,DateTimeOffset StartAtUtc,DateTimeOffset EndAtUtc,string Status);
