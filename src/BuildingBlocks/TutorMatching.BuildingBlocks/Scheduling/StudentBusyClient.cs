using System.Net.Http.Headers;
using System.Net.Http.Json;
namespace TutorMatching.BuildingBlocks.Scheduling;
public sealed record BusySlot(DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc);
public sealed class StudentBusyClient(HttpClient client)
{
    public async Task<IReadOnlyList<BusySlot>> GetSlotsAsync(DateTimeOffset from, DateTimeOffset to, string authorization, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get,
            $"/api/v1/students/me/busy-slots?fromUtc={Uri.EscapeDataString(from.ToString("O"))}&toUtc={Uri.EscapeDataString(to.ToString("O"))}");
        if (AuthenticationHeaderValue.TryParse(authorization, out var header)) request.Headers.Authorization = header;
        using var response = await client.SendAsync(request, ct); response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BusySlot[]>(ct) ?? throw new HttpRequestException("Student schedule response is empty.");
    }
}
