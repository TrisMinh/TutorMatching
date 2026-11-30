// Dữ liệu khóa học: gia sư phụ trách, sức chứa, trạng thái, các buổi và đăng ký.

namespace TutorMatching.Tutor.Api.Courses.Domain;

public sealed class Course
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public Guid TutorId { get; set; }
    public string Image { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public int Capacity { get; set; }
    public string Status { get; set; } = "Open";
    public int Version { get; set; } = 1;
    public string? CancellationReason { get; set; }
    public DateTimeOffset? CancelledAtUtc { get; set; }
    public List<CourseSession> Sessions { get; set; } = [];
    public List<CourseEnrollment> Enrollments { get; set; } = [];
}
