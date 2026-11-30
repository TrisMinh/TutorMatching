// Đăng ký học sinh vào khóa học, có thông tin rút đăng ký để giữ lịch sử.

namespace TutorMatching.Tutor.Api.Courses.Domain;

public sealed class CourseEnrollment
{
    public string CourseId { get; set; } = "";
    public Guid StudentUserId { get; set; }
    public DateTimeOffset EnrolledAtUtc { get; set; }
    public DateTimeOffset? WithdrawnAtUtc { get; set; }
}
