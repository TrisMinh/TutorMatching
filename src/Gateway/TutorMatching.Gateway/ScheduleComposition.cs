using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace TutorMatching.Gateway;

public static class ScheduleCompositionEndpoints
{
    public static void MapPersonalSchedule(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/v1/schedule/me", async (DateTimeOffset? fromUtc, DateTimeOffset? toUtc,
            HttpContext context, ScheduleCompositionService service, CancellationToken ct) =>
        {
            if (fromUtc.HasValue != toUtc.HasValue || (fromUtc.HasValue &&
                (fromUtc.Value.Offset != TimeSpan.Zero || toUtc!.Value.Offset != TimeSpan.Zero ||
                 toUtc <= fromUtc || toUtc - fromUtc > TimeSpan.FromDays(366))))
                return Results.BadRequest(new { error = "Supply both UTC bounds with a positive range of at most 366 days, or omit both." });
            if (!Guid.TryParse(context.User.FindFirst("sub")?.Value, out _)) return Results.Unauthorized();
            try
            {
                return Results.Ok(await service.ReadAsync(context.Request.Headers.Authorization.ToString(), fromUtc, toUtc, ct));
            }
            catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            { return Results.StatusCode((int)ex.StatusCode.Value); }
            catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException ||
                ex is OperationCanceledException && !ct.IsCancellationRequested)
            { return Results.Problem(statusCode:503, title:"Your schedule is temporarily unavailable. Please retry."); }
        }).RequireAuthorization(policy => policy.RequireRole("Student", "Tutor")).WithTags("Schedule");
    }
}

public sealed class ScheduleCompositionService(IHttpClientFactory clients)
{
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
public sealed record ScheduleSession(Guid Id,DateTimeOffset StartAtUtc,DateTimeOffset EndAtUtc);
public sealed record ScheduleCourse(string Id,string Title,Guid TutorId,string Instructor,string Image,string Category,
    string Description,int Capacity,int Enrolled,ScheduleSession[] Sessions,string? Status);
public sealed record ScheduleBooking(Guid Id,Guid TutorId,Guid SubjectId,DateTimeOffset StartAtUtc,DateTimeOffset EndAtUtc,string Status);
public sealed record ScheduleTutor(Guid Id,string DisplayName,string? AvatarUrl);
public sealed record ScheduleSubject(Guid Id,string Name);
