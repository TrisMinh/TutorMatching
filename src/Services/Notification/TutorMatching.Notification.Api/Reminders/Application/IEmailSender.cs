using System.Net;

namespace TutorMatching.Notification.Api.Reminders.Application;

public interface IEmailSender
{
    Task SendReminderAsync(Guid recipientUserId, Guid bookingId, CancellationToken cancellationToken);
}
