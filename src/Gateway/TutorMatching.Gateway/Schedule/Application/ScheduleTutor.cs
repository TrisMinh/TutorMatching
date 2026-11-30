using System.Net;

namespace TutorMatching.Gateway.Schedule.Application;

public sealed record ScheduleTutor(Guid Id,string DisplayName,string? AvatarUrl);
