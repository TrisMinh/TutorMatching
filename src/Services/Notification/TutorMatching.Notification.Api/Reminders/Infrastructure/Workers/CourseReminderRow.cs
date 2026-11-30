namespace TutorMatching.Notification.Api.Reminders.Infrastructure.Workers;

public sealed record CourseReminderRow(Guid SessionId, Guid UserId, DateTimeOffset StartAtUtc);
