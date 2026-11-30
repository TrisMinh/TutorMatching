// Trang kết quả hồ sơ gia sư nhận từ Tutor trước khi lọc thời gian khả dụng.

namespace TutorMatching.Gateway.Search.Application;

public sealed record TutorSearchResponse(IReadOnlyList<TutorSearchItem> Items, int Page, int PageSize, int Total);
