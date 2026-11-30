using System.Net;

namespace TutorMatching.Notification.Api.Reminders.Application;

public sealed record ReminderDetails(string Title, DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc, bool Active, Guid? StudentUserId, Guid? TutorUserId);
