using System.Text.Json.Serialization;

namespace TutorMatching.Notification.Api.Notifications.Domain;

public sealed class NotificationItem
{
    private NotificationItem()
    {
    }

    public Guid Id { get; private set; }
    public Guid RecipientUserId { get; private set; }
    public Guid BookingId { get; private set; }
    public string Type { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public ReadStatus Status { get; private set; }
    public Guid SourceEventId { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? ReadAtUtc { get; private set; }

    public static NotificationItem Create(
        Guid recipientUserId,
        Guid bookingId,
        Guid sourceEventId,
        string type,
        string title,
        string body,
        DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        return new NotificationItem
        {
            Id = Guid.NewGuid(),
            RecipientUserId = recipientUserId,
            BookingId = bookingId,
            SourceEventId = sourceEventId,
            Type = type,
            Title = title,
            Body = body,
            Status = ReadStatus.Unread,
            CreatedAtUtc = now,
        };
    }

    public bool MarkRead(Guid actorUserId, DateTimeOffset now)
    {
        if (actorUserId != RecipientUserId)
        {
            throw new UnauthorizedAccessException("Only the recipient can mark this notification as read.");
        }

        if (Status == ReadStatus.Read)
        {
            return false;
        }

        Status = ReadStatus.Read;
        ReadAtUtc = now;
        return true;
    }
}
