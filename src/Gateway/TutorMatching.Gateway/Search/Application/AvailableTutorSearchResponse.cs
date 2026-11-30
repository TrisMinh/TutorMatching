// Kết quả tìm gia sư khả dụng, gồm danh sách và thông tin phân trang/thời điểm tính.

namespace TutorMatching.Gateway.Search.Application;

public sealed record AvailableTutorSearchResponse(
    IReadOnlyList<AvailableTutor> Items,
    int Page,
    int PageSize,
    int Total,
    DateTimeOffset GeneratedAtUtc,
    bool Partial);
