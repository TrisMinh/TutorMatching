namespace TutorMatching.Tutor.Api.Courses.Domain;

public sealed class CourseEnrollment
{
    public string CourseId { get; set; } = "";
    public Guid StudentUserId { get; set; }
    public DateTimeOffset EnrolledAtUtc { get; set; }
    public DateTimeOffset? WithdrawnAtUtc { get; set; }
}
