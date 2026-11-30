// Thông báo cho gia sư về đăng ký khóa học.

namespace TutorMatching.Tutor.Api.Courses.Domain;

public sealed class EnrollmentNotice
{
    public Guid Id { get; set; }
    public string CourseId { get; set; } = "";
    public Guid StudentUserId { get; set; }
    public Guid TutorUserId { get; set; }
    public string StudentName { get; set; } = "";
    public string? AvatarUrl { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? ReadAtUtc { get; set; }
}
