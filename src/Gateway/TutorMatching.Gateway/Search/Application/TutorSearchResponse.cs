namespace TutorMatching.Gateway.Search.Application;

public sealed record TutorSearchResponse(IReadOnlyList<TutorSearchItem> Items, int Page, int PageSize, int Total);
