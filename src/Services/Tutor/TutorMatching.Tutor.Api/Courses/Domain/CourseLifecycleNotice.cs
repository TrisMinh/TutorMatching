// Thông báo liên quan đến thay đổi vòng đời khóa học và trạng thái đã đọc.

namespace TutorMatching.Tutor.Api.Courses.Domain;

public sealed class CourseLifecycleNotice
{
    public Guid Id { get; set; }
    public string CourseId { get; set; } = "";
    public Guid RecipientUserId { get; set; }
    public string Type { get; set; } = "";
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public string ActorName { get; set; } = "";
    public string? AvatarUrl { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? ReadAtUtc { get; set; }
}
