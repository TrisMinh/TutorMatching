// Thông tin buổi học và người tham gia dùng để xác định email nhắc lịch còn phù hợp.

using System.Net;

namespace TutorMatching.Notification.Api.Reminders.Application;

public sealed record ReminderDetails(string Title, DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc, bool Active, Guid? StudentUserId, Guid? TutorUserId);
