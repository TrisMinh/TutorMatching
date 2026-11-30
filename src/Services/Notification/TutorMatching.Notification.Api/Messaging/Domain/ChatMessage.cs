// Tin nhắn trong hội thoại; ClientMessageId giúp chống ghi lặp cùng lần gửi.

namespace TutorMatching.Notification.Api.Messaging.Domain;

public sealed class ChatMessage
{
    public long Id { get; set; }
    public Guid ConversationId { get; set; }
    public Guid SenderUserId { get; set; }
    public Guid ClientMessageId { get; set; }
    public string Body { get; set; } = "";
    public DateTimeOffset CreatedAtUtc { get; set; }
}
