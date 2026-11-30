namespace TutorMatching.Gateway.Search.Domain;

public sealed record AvailableSlot(DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc);
