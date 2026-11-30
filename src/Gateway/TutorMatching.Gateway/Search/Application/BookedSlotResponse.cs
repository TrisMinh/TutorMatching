// Các khoảng booking của gia sư và khoảng bận của học sinh nhận từ dịch vụ phụ thuộc.

using TutorMatching.Gateway.Search.Domain;

namespace TutorMatching.Gateway.Search.Application;

public sealed record BookedSlotResponse(IReadOnlyList<BookedSlotResponseItem> BookedSlots, IReadOnlyList<AvailabilityWindowResponse>? StudentSlots = null);
