// Thông tin một gia sư kèm các suất học còn phù hợp sau khi tổng hợp lịch.

using TutorMatching.Gateway.Search.Domain;

namespace TutorMatching.Gateway.Search.Application;

public sealed record AvailableTutor(
    Guid Id,
    string DisplayName,
    string Bio,
    short ExperienceYears,
    string? AvatarUrl,
    IReadOnlyList<TutorSubjectResponse> Subjects,
    IReadOnlyList<AvailableSlot> AvailableSlots);
