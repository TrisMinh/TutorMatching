// Gọi HTTP sang Student để lấy hồ sơ; chuyển tiếp token thay vì đọc Student DB.

using TutorMatching.Scheduling.Api.Bookings.Application.Ports;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using TutorMatching.BuildingBlocks.Security;

namespace TutorMatching.Scheduling.Api.Bookings.Infrastructure.Http;

public sealed class StudentClient(HttpClient httpClient, IConfiguration configuration) : IStudentClient
{
    public async Task<StudentResult?> GetByUserIdAsync(
        Guid userId,
        string authorization,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/internal/v1/students/by-user/{userId}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AccountDirectoryClient.CreateToken(configuration, "student.profile"));
        using var response = await httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<StudentResult>(cancellationToken)
            : null;
    }
}
