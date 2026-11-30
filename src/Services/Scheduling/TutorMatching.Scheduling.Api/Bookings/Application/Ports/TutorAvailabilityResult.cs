namespace TutorMatching.Scheduling.Api.Bookings.Application.Ports;

public sealed record TutorAvailabilityResult(bool Valid, Guid TutorId, Guid TutorUserId);
