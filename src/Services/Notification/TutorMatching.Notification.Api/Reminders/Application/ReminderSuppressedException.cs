// Báo rằng reminder không còn nên gửi; processor hủy reminder thay vì coi là lỗi cần retry.

using System.Net;

namespace TutorMatching.Notification.Api.Reminders.Application;

public sealed class ReminderSuppressedException : Exception { }
