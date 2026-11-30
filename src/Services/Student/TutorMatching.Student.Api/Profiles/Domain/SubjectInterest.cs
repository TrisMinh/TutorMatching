// Một môn học mà học sinh quan tâm, kèm mức ưu tiên.

namespace TutorMatching.Student.Api.Profiles.Domain;

public sealed class SubjectInterest
{
    private SubjectInterest()
    {
    }

    public Guid StudentId { get; private set; }
    public Guid SubjectId { get; private set; }
    public short Priority { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    public static SubjectInterest Create(
        Guid studentId,
        Guid subjectId,
        int priority,
        DateTimeOffset now)
    {
        if (priority is < 1 or > 5)
        {
            throw new ArgumentOutOfRangeException(nameof(priority), "Priority must be between 1 and 5.");
        }

        return new SubjectInterest
        {
            StudentId = studentId,
            SubjectId = subjectId,
            Priority = (short)priority,
            CreatedAtUtc = now,
        };
    }
}
