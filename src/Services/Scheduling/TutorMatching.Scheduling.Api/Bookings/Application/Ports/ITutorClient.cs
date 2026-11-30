namespace TutorMatching.Scheduling.Api.Bookings.Application.Ports;

public interface ITutorClient
{
    Task<TutorAvailabilityResult?> ValidateAvailabilityAsync(
        Guid tutorId,
        Guid subjectId,
        DateTimeOffset startAtUtc,
        string authorization,
        CancellationToken cancellationToken);
}
