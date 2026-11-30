// Hợp đồng gửi email nhắc lịch để nghiệp vụ không phụ thuộc trực tiếp vào SMTP.

using System.Net;

namespace TutorMatching.Notification.Api.Reminders.Application;

public interface IEmailSender
{
    Task SendReminderAsync(Guid recipientUserId, Guid bookingId, CancellationToken cancellationToken);
}
