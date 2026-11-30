// Hợp đồng lấy hồ sơ Student từ dịch vụ sở hữu dữ liệu.

namespace TutorMatching.Scheduling.Api.Bookings.Application.Ports;

public interface IStudentClient
{
    Task<StudentResult?> GetByUserIdAsync(Guid userId, string authorization, CancellationToken cancellationToken);
}
