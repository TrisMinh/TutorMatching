namespace TutorMatching.Tutor.Api.Courses.Application;

public sealed record CourseSlotQuery(IReadOnlyCollection<Guid> TutorIds, DateTimeOffset FromUtc, DateTimeOffset ToUtc);
