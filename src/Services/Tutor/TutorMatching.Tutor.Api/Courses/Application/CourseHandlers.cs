// Hàm chung kiểm tra dữ liệu khóa học và gọi Scheduling để phát hiện trùng booking.

using TutorMatching.Tutor.Api.Courses.Domain;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseHandlers
{
    // Kiểm tra ID, tiêu đề, sức chứa và các buổi tương lai không chồng nhau trước khi lưu khóa.
    public static string? ValidateInput(string id, CourseInput input, DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(id) || id.Length > 100)
            return "Course ID must be between 1 and 100 characters.";
        if (string.IsNullOrWhiteSpace(input.Title) || input.Title.Trim().Length > 160)
            return "Title is required and cannot exceed 160 characters.";
        if (input.Image is null || input.Category is null || input.Description is null)
            return "Image, category and description must be strings.";
        if (input.Capacity < 1)
            return "Capacity must be at least 1.";
        if (input.Sessions is null || input.Sessions.Count == 0 || input.Sessions.Any(s => s is null))
            return "At least one valid session is required.";
        if (input.Sessions.Any(s => s.StartAtUtc <= now || s.EndAtUtc <= s.StartAtUtc))
            return "Sessions must start in the future and end after their start.";
        var ordered = input.Sessions.OrderBy(s => s.StartAtUtc).ToArray();
        if (ordered.Skip(1).Where((s, i) => s.StartAtUtc < ordered[i].EndAtUtc).Any())
            return "Sessions overlap.";
        return null;
    }

    // Gọi Scheduling bằng token người dùng rồi kiểm tra các buổi khóa có giao booking Confirmed không.
    private static async Task<bool> ConflictsWithBookings(IEnumerable<CourseSessionInput> sessions, CallerContext context, IHttpClientFactory clients, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/bookings");
        request.Headers.TryAddWithoutValidation("Authorization", context.Authorization);
        using var response = await clients.CreateClient("scheduling").SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        var bookings = await response.Content.ReadFromJsonAsync<List<BookingSlot>>(ct) ?? [];
        return sessions.Any(s => bookings.Any(b => b.Status == "Confirmed" && s.StartAtUtc < b.EndAtUtc && b.StartAtUtc < s.EndAtUtc));
    }
}
