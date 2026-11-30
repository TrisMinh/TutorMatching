// Gọi HTTP sang Tutor để kiểm tra giờ dạy; chuyển tiếp token thay vì đọc Tutor DB.

using TutorMatching.Scheduling.Api.Bookings.Application.Ports;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace TutorMatching.Scheduling.Api.Bookings.Infrastructure.Http;

public sealed class TutorClient(HttpClient httpClient) : ITutorClient
{
    public async Task<TutorAvailabilityResult?> ValidateAvailabilityAsync(
        Guid tutorId,
        Guid subjectId,
        DateTimeOffset startAtUtc,
        string authorization,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"/internal/v1/tutors/{tutorId}/availability?subjectId={subjectId}&startAtUtc={Uri.EscapeDataString(startAtUtc.ToString("O"))}");
        request.Headers.Authorization = AuthenticationHeaderValue.Parse(authorization);
        using var response = await httpClient.SendAsync(request, cancellationToken);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<TutorAvailabilityResult>(cancellationToken)
            : null;
    }
}
