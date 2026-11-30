namespace TutorMatching.Student.Api.BusyTimes.Application;
public sealed record BusyTimeInput(string Label, DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc, int RepeatWeeks = 1);
