// Worker định kỳ gọi nghiệp vụ xử lý reminder đến hạn, tiếp tục chu kỳ sau lỗi tạm thời.

using TutorMatching.Notification.Api.Reminders.Application;
using System.Net;

namespace TutorMatching.Notification.Api.Reminders.Infrastructure.Workers;

public sealed partial class ReminderWorker(
    ProcessDueReminders processor,
    TimeProvider timeProvider,
    ILogger<ReminderWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await processor.ProcessDueRemindersAsync(stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                LogWorkerFailure(logger, exception);
            }

            await Task.Delay(TimeSpan.FromSeconds(15), timeProvider, stoppingToken);
        }
    }

    [LoggerMessage(EventId = 2101, Level = LogLevel.Error, Message = "Reminder worker cycle failed.")]
    private static partial void LogWorkerFailure(ILogger logger, Exception exception);

}
