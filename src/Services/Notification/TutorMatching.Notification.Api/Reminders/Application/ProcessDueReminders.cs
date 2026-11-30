// Nhận quyền xử lý reminder đến hạn bằng khóa hàng, gửi email và ghi nhận kết quả/thử lại.

using TutorMatching.Notification.Api.Infrastructure.Persistence;
using TutorMatching.Notification.Api.Reminders.Domain;
using System.Net;
using Microsoft.EntityFrameworkCore;

namespace TutorMatching.Notification.Api.Reminders.Application;

public sealed partial class ProcessDueReminders(IServiceScopeFactory scopeFactory, TimeProvider timeProvider, ILogger<ProcessDueReminders> logger)
{
    // Lấy reminder đến hạn bằng SKIP LOCKED, nhận lease và giữ khóa hàng trong lần gửi có giới hạn thời gian.
    public async Task ProcessDueRemindersAsync(CancellationToken cancellationToken)
    {
        for (var index = 0; index < 20; index++)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
            var now = timeProvider.GetUtcNow();
            await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
            var due = await dbContext.ReminderSchedules
                .FromSqlInterpolated($$"""
                    SELECT * FROM reminder_schedules
                    WHERE scheduled_for_utc <= {{now}}
                      AND next_attempt_at_utc <= {{now}}
                      AND (status = 'Pending' OR (status = 'Processing' AND lease_until_utc <= {{now}}))
                    ORDER BY scheduled_for_utc
                    FOR UPDATE SKIP LOCKED
                    LIMIT 1
                    """)
                .ToListAsync(cancellationToken);
            var reminder = due.SingleOrDefault();
            if (reminder is null) return;
            if (!reminder.TryClaim(now, TimeSpan.FromMinutes(2))) return;
            // Keep the row lock through bounded delivery. Another replica cannot take
            // the same reminder while this owner is sending or waiting to commit.
            await DeliverAsync(dbContext, reminder, scope.ServiceProvider.GetRequiredService<IEmailSender>(), cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
    }

    // Gửi email, lưu lịch sử lần gửi; reminder không còn phù hợp thì hủy, lỗi khác thì cập nhật retry hữu hạn.
    private async Task DeliverAsync(NotificationDbContext dbContext, ReminderSchedule reminder, IEmailSender emailSender, CancellationToken cancellationToken)
    {
        var startedAt = timeProvider.GetUtcNow();
        try
        {
            using var sendTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            sendTimeout.CancelAfter(TimeSpan.FromSeconds(10));
            await emailSender.SendReminderAsync(reminder.RecipientUserId, reminder.BookingId, sendTimeout.Token);
            reminder.MarkSent();
            dbContext.DeliveryAttempts.Add(new DeliveryAttempt
            {
                Id = Guid.NewGuid(),
                ReminderId = reminder.Id,
                Channel = "Email",
                AttemptNo = reminder.Attempts + 1,
                Status = "Sent",
                StartedAtUtc = startedAt,
                CompletedAtUtc = timeProvider.GetUtcNow(),
            });
        }
        catch (ReminderSuppressedException) { reminder.Cancel(); }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            reminder.MarkFailed(exception.Message, timeProvider.GetUtcNow(), maxAttempts: 5);
            dbContext.DeliveryAttempts.Add(new DeliveryAttempt
            {
                Id = Guid.NewGuid(),
                ReminderId = reminder.Id,
                Channel = "Email",
                AttemptNo = reminder.Attempts,
                Status = "Failed",
                ErrorCode = exception.GetType().Name,
                StartedAtUtc = startedAt,
                CompletedAtUtc = timeProvider.GetUtcNow(),
            });
            LogDeliveryFailure(logger, exception, reminder.Id);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    [LoggerMessage(EventId = 2102, Level = LogLevel.Warning, Message = "Reminder {reminderId} delivery failed.")]
    private static partial void LogDeliveryFailure(ILogger logger, Exception exception, Guid reminderId);
}
