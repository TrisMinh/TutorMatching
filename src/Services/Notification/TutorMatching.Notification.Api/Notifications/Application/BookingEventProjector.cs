// Chuyển sự kiện booking thành thông báo và lịch nhắc; lưu dấu EventId để chống xử lý lặp.

using TutorMatching.Notification.Api.Infrastructure.Persistence;
using TutorMatching.Notification.Api.Notifications.Domain;
using TutorMatching.Notification.Api.Reminders.Domain;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace TutorMatching.Notification.Api.Notifications.Application;

public sealed class BookingEventProjector(NotificationDbContext dbContext)
{
    // Khóa theo booking và kiểm EventId đã xử lý trước khi tạo thay đổi; caller chịu trách nhiệm commit transaction.
    public async Task<bool> ApplyAsync(
        Guid eventId,
        string eventType,
        int eventVersion,
        JsonElement payload,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        // Competing consumers may receive confirmation and cancellation out of order.
        // Serialize a booking's projection on the database, across all replicas.
        if (dbContext.Database.IsRelational())
        {
            if (dbContext.Database.CurrentTransaction is null) throw new InvalidOperationException("Projection requires a transaction.");
            var bookingKey = payload.GetProperty("bookingId").GetGuid().ToString();
            await dbContext.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({bookingKey}, 0))", cancellationToken);
        }
        if (await dbContext.ProcessedEvents.AnyAsync(item => item.EventId == eventId, cancellationToken))
        {
            return false;
        }

        dbContext.ProcessedEvents.Add(new ProcessedEvent
        {
            EventId = eventId,
            EventType = eventType,
            EventVersion = eventVersion,
            ProcessedAtUtc = now,
        });

        switch (eventType)
        {
            case "BookingConfirmed":
                await AddConfirmedAsync(eventId, payload, now, cancellationToken);
                break;
            case "BookingCancelled":
                await AddCancelledAsync(eventId, payload, now, cancellationToken);
                break;
            default:
                throw new JsonException($"Unsupported event type: {eventType}");
        }

        return true;
    }

    // Tạo thông báo cho hai bên và lịch nhắc trước buổi học, tránh tạo nhắc mới nếu đã nhận hủy.
    private async Task AddConfirmedAsync(Guid eventId, JsonElement payload, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var bookingId = payload.GetProperty("bookingId").GetGuid();
        var studentUserId = payload.GetProperty("StudentUserId").GetGuid();
        var tutorUserId = payload.GetProperty("TutorUserId").GetGuid();
        var startAtUtc = payload.GetProperty("StartAtUtc").GetDateTimeOffset();
        var cancelled = await dbContext.Notifications.AnyAsync(item => item.BookingId == bookingId && item.Type == "BookingCancelled", cancellationToken);
        foreach (var recipient in new[] { studentUserId, tutorUserId })
        {
            dbContext.Notifications.Add(NotificationItem.Create(
                recipient,
                bookingId,
                eventId,
                "BookingConfirmed",
                "Booking confirmed",
                $"Your tutoring session starts at {startAtUtc:O}.",
                now));
            if (!cancelled) dbContext.ReminderSchedules.Add(ReminderSchedule.Create(
                bookingId,
                recipient,
                eventId,
                "OneHour",
                startAtUtc.AddHours(-1) > now ? startAtUtc.AddHours(-1) : now));
        }
    }

    // Hủy reminder liên quan và tạo thông báo hủy booking cho hai bên.
    private async Task AddCancelledAsync(
        Guid eventId,
        JsonElement payload,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var bookingId = payload.GetProperty("bookingId").GetGuid();
        var studentUserId = payload.GetProperty("StudentUserId").GetGuid();
        var tutorUserId = payload.GetProperty("TutorUserId").GetGuid();
        var reminders = await dbContext.ReminderSchedules
            .Where(item => item.BookingId == bookingId)
            .ToListAsync(cancellationToken);
        foreach (var reminder in reminders)
        {
            reminder.Cancel();
        }

        foreach (var recipient in new[] { studentUserId, tutorUserId })
        {
            dbContext.Notifications.Add(NotificationItem.Create(
                recipient,
                bookingId,
                eventId,
                "BookingCancelled",
                "Booking cancelled",
                "Your tutoring session has been cancelled.",
                now));
        }
    }
}

