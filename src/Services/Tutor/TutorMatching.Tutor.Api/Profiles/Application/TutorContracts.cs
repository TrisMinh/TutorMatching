// Dữ liệu nhận vào khi sửa hồ sơ, môn dạy, lịch rảnh và kiểm tra khả dụng.

using TutorMatching.Tutor.Api.Profiles.Domain;

namespace TutorMatching.Tutor.Api.Profiles.Application;
public sealed record TutorProfileRequest(string DisplayName, string Bio, short ExperienceYears, string? AvatarUrl);
public sealed record TutorSubjectRequest(Guid SubjectId, ProficiencyLevel ProficiencyLevel);
public sealed record AvailabilityRequest(DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc);
