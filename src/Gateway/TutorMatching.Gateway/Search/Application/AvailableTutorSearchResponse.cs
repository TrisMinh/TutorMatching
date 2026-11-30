namespace TutorMatching.Gateway.Search.Application;

public sealed record AvailableTutorSearchResponse(
    IReadOnlyList<AvailableTutor> Items,
    int Page,
    int PageSize,
    int Total,
    DateTimeOffset GeneratedAtUtc,
    bool Partial);
