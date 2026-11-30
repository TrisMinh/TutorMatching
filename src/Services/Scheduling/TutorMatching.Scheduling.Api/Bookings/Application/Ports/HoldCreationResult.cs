namespace TutorMatching.Scheduling.Api.Bookings.Application.Ports;

public sealed record HoldCreationResult(bool Created, BookingHold? Hold, string? HoldToken);
