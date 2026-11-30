namespace TutorMatching.Gateway.Search.Domain;

public sealed record BookedSlotResponseItem(Guid TutorId, DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc);
