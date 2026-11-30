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
