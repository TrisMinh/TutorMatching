// Gộp khóa học và booking đã xác nhận thành lịch cá nhân có cùng định dạng để Web hiển thị.

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace TutorMatching.Gateway.Schedule.Application;

public sealed class ScheduleCompositionService(IHttpClientFactory clients)
{
    // Lấy khóa học và booking song song, lọc khoảng ngày rồi bổ sung tên gia sư/môn để tạo lịch chung.
    public async Task<IReadOnlyList<ScheduleCourse>> ReadAsync(string authorization, DateTimeOffset? from,
        DateTimeOffset? to, CancellationToken ct)
    {
        var coursesTask = Read<ScheduleCourse[]>("tutor", "/api/v1/courses/mine", authorization, ct);
        var bookingsTask = Read<ScheduleBooking[]>("scheduling", "/api/v1/bookings", authorization, ct);
        await Task.WhenAll(coursesTask, bookingsTask);
        bool Overlaps(DateTimeOffset start, DateTimeOffset end) => from is null || start < to && end > from;
        var courses = (await coursesTask).Where(c => c.Status != "Cancelled")
            .Select(c => c with { Sessions = c.Sessions.Where(s => Overlaps(s.StartAtUtc,s.EndAtUtc)).ToArray() })
            .Where(c => c.Sessions.Length > 0).ToList();
        var bookings = (await bookingsTask).Where(b => b.Status == "Confirmed" && Overlaps(b.StartAtUtc,b.EndAtUtc)).ToArray();
        if (bookings.Length > 0)
        {
            var subjects = await Read<ScheduleSubject[]>("tutor", "/api/v1/subjects", authorization, ct);
            var tutors = new System.Collections.Concurrent.ConcurrentDictionary<Guid, ScheduleTutor>();
            await Parallel.ForEachAsync(bookings.Select(b=>b.TutorId).Distinct(),
                new ParallelOptions {MaxDegreeOfParallelism=8, CancellationToken=ct}, async (id, token) =>
                {
                    tutors[id] = await Read<ScheduleTutor>("tutor", $"/api/v1/tutors/{id}", authorization, token);
                });
            foreach (var b in bookings)
            {
                var tutor = tutors[b.TutorId];
                var title = (subjects.FirstOrDefault(s=>s.Id==b.SubjectId)?.Name ?? "Private tutoring") + " lesson";
                courses.Add(new($"booking:{b.Id}", title, b.TutorId, tutor.DisplayName,
                    tutor.AvatarUrl ?? "/assets/figma/default-avatar.svg", "Booking", "Confirmed private booking", 1, 1,
                    [new(b.Id,b.StartAtUtc,b.EndAtUtc)], "Confirmed"));
            }
        }
        return courses.OrderBy(c=>c.Sessions.Min(s=>s.StartAtUtc)).ThenBy(c=>c.Id,StringComparer.Ordinal).ToArray();
    }
    // Gọi một service với token người dùng và timeout 5 giây, yêu cầu response có dữ liệu.
    private async Task<T> Read<T>(string name,string path,string authorization,CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get,path);
        if (AuthenticationHeaderValue.TryParse(authorization,out var header)) request.Headers.Authorization=header;
        using var timeout=CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        using var response=await clients.CreateClient(name).SendAsync(request,timeout.Token);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(timeout.Token)
            ?? throw new HttpRequestException("Schedule dependency returned no data.");
    }
}
