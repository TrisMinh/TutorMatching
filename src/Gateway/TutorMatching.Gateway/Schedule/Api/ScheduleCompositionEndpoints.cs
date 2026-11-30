using TutorMatching.Gateway.Schedule.Application;
using System.Net;

namespace TutorMatching.Gateway.Schedule.Api;

public static class ScheduleCompositionEndpoints
{
    // Đăng ký nhóm endpoint ScheduleComposition: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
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
