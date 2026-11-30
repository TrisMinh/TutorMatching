// Một buổi thuộc khóa học, lưu thời gian bắt đầu/kết thúc ở UTC.

namespace TutorMatching.Tutor.Api.Courses.Domain;

public sealed class CourseSession
{
    public Guid Id { get; set; }
    public string CourseId { get; set; } = "";
    public DateTimeOffset StartAtUtc { get; set; }
    public DateTimeOffset EndAtUtc { get; set; }
}
