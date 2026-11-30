// Liên kết học sinh với gia sư đã lưu vào danh sách yêu thích.

namespace TutorMatching.Student.Api.Profiles.Domain;

public sealed class SavedTutor
{
    public Guid StudentId {get;set;}
    public Guid TutorId {get;set;}
    public DateTimeOffset CreatedAtUtc {get;set;}
}
