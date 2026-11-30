// Yêu cầu truy vấn khoảng bận theo danh sách gia sư và giới hạn thời gian UTC.

namespace TutorMatching.Tutor.Api.Courses.Application;

public sealed record CourseSlotQuery(IReadOnlyCollection<Guid> TutorIds, DateTimeOffset FromUtc, DateTimeOffset ToUtc);
