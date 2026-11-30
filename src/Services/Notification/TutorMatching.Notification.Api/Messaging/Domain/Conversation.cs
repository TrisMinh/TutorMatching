namespace TutorMatching.Notification.Api.Messaging.Domain;

public sealed class Conversation
{
    public Guid Id { get; set; }
    public Guid StudentUserId { get; set; }
    public Guid TutorUserId { get; set; }
    public Guid TutorId { get; set; }
    public string StudentName { get; set; } = "";
    public string TutorName { get; set; } = "";
    public long StudentReadThrough { get; set; }
    public long TutorReadThrough { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
