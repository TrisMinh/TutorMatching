namespace TutorMatching.Gateway.Search.Domain;

public sealed record AvailabilityWindowResponse(DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc);
