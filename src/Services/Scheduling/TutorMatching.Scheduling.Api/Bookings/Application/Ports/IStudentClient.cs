namespace TutorMatching.Scheduling.Api.Bookings.Application.Ports;

public interface IStudentClient
{
    Task<StudentResult?> GetByUserIdAsync(Guid userId, string authorization, CancellationToken cancellationToken);
}
