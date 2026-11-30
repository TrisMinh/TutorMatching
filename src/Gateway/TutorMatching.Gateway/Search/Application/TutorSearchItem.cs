// Dữ liệu hồ sơ, môn dạy và lịch rảnh của một gia sư phục vụ tổng hợp tìm kiếm.

using TutorMatching.Gateway.Search.Domain;

namespace TutorMatching.Gateway.Search.Application;

public sealed record TutorSearchItem(
    Guid Id,
    string DisplayName,
    string Bio,
    short ExperienceYears,
    string? AvatarUrl,
    IReadOnlyList<TutorSubjectResponse> Subjects,
    IReadOnlyList<AvailabilityWindowResponse> Availability);
