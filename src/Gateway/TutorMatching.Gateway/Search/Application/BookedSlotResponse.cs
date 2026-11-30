using TutorMatching.Gateway.Search.Domain;

namespace TutorMatching.Gateway.Search.Application;

public sealed record BookedSlotResponse(IReadOnlyList<BookedSlotResponseItem> BookedSlots, IReadOnlyList<AvailabilityWindowResponse>? StudentSlots = null);
