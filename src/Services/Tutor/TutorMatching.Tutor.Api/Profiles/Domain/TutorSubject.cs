// Liên kết gia sư với một môn dạy và mức độ thành thạo.

namespace TutorMatching.Tutor.Api.Profiles.Domain;

public sealed class TutorSubject
{
    private TutorSubject()
    {
    }

    public Guid TutorId { get; private set; }
    public Guid SubjectId { get; private set; }
    public ProficiencyLevel ProficiencyLevel { get; private set; }

    public static TutorSubject Create(Guid tutorId, Guid subjectId, ProficiencyLevel level) => new()
    {
        TutorId = tutorId,
        SubjectId = subjectId,
        ProficiencyLevel = level,
    };
}
