// Tổng hợp lịch rảnh Tutor, booking Scheduling, buổi học khóa và lịch bận Student để tìm gia sư khả dụng.

using TutorMatching.Gateway.Search.Domain;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace TutorMatching.Gateway.Search.Application;

public sealed class SearchCompositionService(IHttpClientFactory httpClientFactory, TimeProvider timeProvider)
{
    // Đổi ngày địa phương sang UTC, lấy lịch từ các service, loại giờ bận rồi mới sắp xếp/phân trang kết quả.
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

    // Gọi service với token của người dùng và đọc JSON; dữ liệu thiếu/lỗi thì báo lỗi thay vì suy đoán lịch rảnh.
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

    // Tính hai mốc UTC của ngày theo múi giờ người dùng, kiểm tra mốc giờ địa phương không hợp lệ.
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

    // Gắn Authorization hợp lệ vào request gửi tiếp đến service.
    private static void CopyAuthorization(HttpRequestMessage request, string authorization)
    {
        if (AuthenticationHeaderValue.TryParse(authorization, out var value))
        {
            request.Headers.Authorization = value;
        }
    }
}
