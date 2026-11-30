using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace TutorMatching.Gateway;

public static class SearchCompositionEndpoints
{
    public static IEndpointRouteBuilder MapAvailableTutorSearch(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/v1/search/available-tutors", async (
            Guid? subjectId,
            DateOnly date,
            string timezone,
            int page,
            int pageSize,
            Guid? tutorId,
            string? query,
            string? sort,
            HttpContext context,
            SearchCompositionService service,
            CancellationToken cancellationToken) =>
        {
            if (query?.Length > 200 || (sort is not null && sort is not ("name" or "earliest")))
                return Results.BadRequest(new { error = "Query must be at most 200 characters; sort must be name or earliest." });
            try
            {
                var result = await service.SearchAsync(
                    subjectId,
                    date,
                    timezone,
                    page,
                    pageSize,
                    context.Request.Headers.Authorization.ToString(),
                    cancellationToken, tutorId, query, sort);
                return Results.Ok(result);
            }
            catch (ArgumentOutOfRangeException)
            {
                return Results.BadRequest(new { error = "Date is outside the supported range." });
            }
            catch (TimeZoneNotFoundException)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["timezone"] = ["Timezone must be a valid IANA or system timezone identifier."],
                });
            }
            catch (InvalidTimeZoneException)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["timezone"] = ["Timezone data is invalid on this host."],
                });
            }
            catch (HttpRequestException)
            {
                return Results.Problem(
                    title: "A search dependency is unavailable.",
                    type: "https://tutormatching.local/problems/dependency-unavailable",
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }
        })
        .RequireAuthorization(policy => policy.RequireRole("Student"))
        .WithTags("Search");
        return endpoints;
    }
}

public sealed class SearchCompositionService(IHttpClientFactory httpClientFactory, TimeProvider timeProvider)
{
    public async Task<AvailableTutorSearchResponse> SearchAsync(
        Guid? subjectId,
        DateOnly date,
        string timezone,
        int page,
        int pageSize,
        string authorization,
        CancellationToken cancellationToken,
        Guid? tutorId = null, string? query = null, string? sort = null)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var zone = TimeZoneInfo.FindSystemTimeZoneById(timezone);
        var (fromUtc, toUtc) = UtcDayRange(date, zone);

        var now = timeProvider.GetUtcNow();
        fromUtc = fromUtc > now ? fromUtc : now.AddTicks(1);
        var horizon = now.AddDays(90);
        if (fromUtc >= toUtc || fromUtc > horizon)
            return new([], page, pageSize, 0, now, false);

        var externalBusy = await ReadAsync<AvailabilityWindowResponse[]>("student", new(HttpMethod.Get,
            $"/api/v1/students/me/busy-slots?fromUtc={Uri.EscapeDataString(fromUtc.ToString("O"))}&toUtc={Uri.EscapeDataString(toUtc.ToString("O"))}"), authorization, cancellationToken);
        var matches = new List<AvailableTutor>();
        // Filter before pagination: an unavailable first page must not hide later matches.
        for (var sourcePage = 1; ; sourcePage++)
        {
            var path = $"/api/v1/tutors?page={sourcePage}&pageSize=100";
            if (subjectId is not null) path += $"&subjectId={subjectId:D}";
            if (tutorId is not null) path += $"&tutorId={tutorId:D}";
            if (!string.IsNullOrWhiteSpace(query)) path += $"&query={Uri.EscapeDataString(query.Trim())}";
            var tutors = await ReadAsync<TutorSearchResponse>("tutor", new(HttpMethod.Get, path), authorization, cancellationToken);
            if (tutors.Items.Count == 0) break;
            var payload = new { tutorIds = tutors.Items.Select(t => t.Id).ToArray(), fromUtc, toUtc };
            var bookingsTask = ReadAsync<BookedSlotResponse>("scheduling",
                new(HttpMethod.Post, "/internal/v1/slots/query") { Content = JsonContent.Create(payload) }, authorization, cancellationToken);
            var coursesTask = ReadAsync<BookedSlotResponse>("tutor",
                new(HttpMethod.Post, "/internal/v1/course-slots/query") { Content = JsonContent.Create(payload) }, authorization, cancellationToken);
            await Task.WhenAll(bookingsTask, coursesTask);
            var bookings = await bookingsTask;
            var courses = await coursesTask;
            if (bookings.StudentSlots is null || courses.StudentSlots is null)
                throw new HttpRequestException("Search dependencies must provide the current student's schedule.");
            var personal = bookings.StudentSlots.Concat(courses.StudentSlots)
                .Select(s => new BookedSlotResponseItem(Guid.Empty, s.StartAtUtc, s.EndAtUtc))
                .Concat(externalBusy.Select(s => new BookedSlotResponseItem(Guid.Empty, s.StartAtUtc, s.EndAtUtc))).ToArray();
            var tutorBusy = bookings.BookedSlots.Concat(courses.BookedSlots).ToLookup(s => s.TutorId);
            foreach (var tutor in tutors.Items)
            {
                var slots = SlotComposer.Compose(tutor.Availability, tutorBusy[tutor.Id].Concat(personal), fromUtc, toUtc)
                    .Where(s => s.StartAtUtc <= horizon).ToArray();
                if (slots.Length > 0)
                    matches.Add(new(tutor.Id, tutor.DisplayName, tutor.Bio, tutor.ExperienceYears, tutor.AvatarUrl, tutor.Subjects, slots));
            }
            if ((long)sourcePage * 100 >= tutors.Total) break;
        }
        var ordered = sort == "name"
            ? matches.OrderBy(t => t.DisplayName, StringComparer.OrdinalIgnoreCase).ThenBy(t => t.Id)
            : matches.OrderBy(t => t.AvailableSlots[0].StartAtUtc).ThenByDescending(t => t.ExperienceYears).ThenBy(t => t.Id);
        var offset = Math.Min((long)(page - 1) * pageSize, int.MaxValue);
        return new(ordered.Skip((int)offset).Take(pageSize).ToArray(), page, pageSize, matches.Count, now, false);
    }

    private async Task<T> ReadAsync<T>(string client, HttpRequestMessage request, string authorization, CancellationToken ct)
    {
        using (request)
        {
            CopyAuthorization(request, authorization);
            using var response = await httpClientFactory.CreateClient(client).SendAsync(request, ct);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>(ct)
                ?? throw new HttpRequestException("Search dependency returned an empty response.");
        }
    }

    private static (DateTimeOffset FromUtc, DateTimeOffset ToUtc) UtcDayRange(DateOnly date, TimeZoneInfo zone)
    {
        var localStart = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        var localEnd = date.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        if (zone.IsInvalidTime(localStart) || zone.IsInvalidTime(localEnd))
        {
            throw new InvalidTimeZoneException("The requested date contains an invalid local midnight.");
        }

        return (new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localStart, zone), TimeSpan.Zero),
            new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localEnd, zone), TimeSpan.Zero));
    }

    private static void CopyAuthorization(HttpRequestMessage request, string authorization)
    {
        if (AuthenticationHeaderValue.TryParse(authorization, out var value))
        {
            request.Headers.Authorization = value;
        }
    }
}

public static class SlotComposer
{
    public static IReadOnlyList<AvailableSlot> Compose(
        IEnumerable<AvailabilityWindowResponse> windows,
        IEnumerable<BookedSlotResponseItem> bookedSlots,
        DateTimeOffset fromUtc,
        DateTimeOffset toUtc)
    {
        var busy = bookedSlots.Where(s => s.EndAtUtc > s.StartAtUtc)
            .OrderBy(s => s.StartAtUtc).ToArray();
        var merged = new List<AvailabilityWindowResponse>();
        foreach (var slot in busy)
        {
            if (merged.Count > 0 && slot.StartAtUtc <= merged[^1].EndAtUtc)
                merged[^1] = merged[^1] with { EndAtUtc = slot.EndAtUtc > merged[^1].EndAtUtc ? slot.EndAtUtc : merged[^1].EndAtUtc };
            else merged.Add(new(slot.StartAtUtc, slot.EndAtUtc));
        }
        var result = new List<AvailableSlot>();
        var index = 0;
        foreach (var start in windows.SelectMany(w => Starts(w, fromUtc, toUtc)).Distinct().Order())
        {
            while (index < merged.Count && merged[index].EndAtUtc <= start) index++;
            if (index == merged.Count || merged[index].StartAtUtc >= start.AddHours(1))
                result.Add(new(start, start.AddHours(1)));
        }
        return result;
    }

    private static IEnumerable<DateTimeOffset> Starts(
        AvailabilityWindowResponse window,
        DateTimeOffset fromUtc,
        DateTimeOffset toUtc)
    {
        var start = (window.StartAtUtc < fromUtc ? fromUtc : window.StartAtUtc).ToUniversalTime();
        var minuteRemainder = start.Minute % 30;
        if (minuteRemainder != 0 || start.Second != 0 || start.Ticks % TimeSpan.TicksPerSecond != 0)
        {
            start = new DateTimeOffset(start.Year, start.Month, start.Day, start.Hour, 0, 0, TimeSpan.Zero)
                .AddMinutes(start.Minute < 30 ? 30 : 60);
        }

        var limit = window.EndAtUtc < toUtc ? window.EndAtUtc : toUtc;
        while (start.AddHours(1) <= limit)
        {
            yield return start;
            start = start.AddMinutes(30);
        }
    }
}

public sealed record TutorSearchResponse(IReadOnlyList<TutorSearchItem> Items, int Page, int PageSize, int Total);
public sealed record TutorSearchItem(
    Guid Id,
    string DisplayName,
    string Bio,
    short ExperienceYears,
    string? AvatarUrl,
    IReadOnlyList<TutorSubjectResponse> Subjects,
    IReadOnlyList<AvailabilityWindowResponse> Availability);
public sealed record TutorSubjectResponse(Guid SubjectId, int ProficiencyLevel);
public sealed record AvailabilityWindowResponse(DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc);
public sealed record BookedSlotResponse(IReadOnlyList<BookedSlotResponseItem> BookedSlots, IReadOnlyList<AvailabilityWindowResponse>? StudentSlots = null);
public sealed record BookedSlotResponseItem(Guid TutorId, DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc);
public sealed record AvailableSlot(DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc);
public sealed record AvailableTutor(
    Guid Id,
    string DisplayName,
    string Bio,
    short ExperienceYears,
    string? AvatarUrl,
    IReadOnlyList<TutorSubjectResponse> Subjects,
    IReadOnlyList<AvailableSlot> AvailableSlots);
public sealed record AvailableTutorSearchResponse(
    IReadOnlyList<AvailableTutor> Items,
    int Page,
    int PageSize,
    int Total,
    DateTimeOffset GeneratedAtUtc,
    bool Partial);
