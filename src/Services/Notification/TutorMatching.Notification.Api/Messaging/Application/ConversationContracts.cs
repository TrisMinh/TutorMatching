// Các kiểu request/response cho chat; đây là nhắn tin người dùng, không phải sự kiện RabbitMQ.

using System.Net;
using Npgsql;

namespace TutorMatching.Notification.Api.Messaging.Application;
public sealed record StartConversation(Guid TutorId);
public sealed record SendMessage(string? Body, Guid ClientMessageId);
public sealed record ReadMessages(long MessageId);
public sealed record TutorContact(Guid Id, Guid UserId, string DisplayName);
public sealed class ConversationRow
{
    public Guid Id { get; init; }
    public string PeerName { get; set; } = "";
    public string PeerRole { get; init; } = "";
    public Guid TutorId { get; init; }
    public DateTimeOffset UpdatedAtUtc { get; init; }
    public string? LastMessage { get; init; }
    public int UnreadCount { get; init; }
}

public sealed record MessageRow(long Id, Guid ConversationId, Guid ClientMessageId, string Body, DateTimeOffset CreatedAtUtc, bool IsMine);
