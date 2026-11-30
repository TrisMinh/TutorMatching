// Dữ liệu buổi học và người nhận lấy từ Tutor để tạo lịch nhắc khóa học.

namespace TutorMatching.Notification.Api.Reminders.Infrastructure.Workers;

public sealed record CourseReminderRow(Guid SessionId, Guid UserId, DateTimeOffset StartAtUtc);
