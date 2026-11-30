using TutorMatching.Student.Api.BusyTimes.Application;
using TutorMatching.Student.Api.Infrastructure.Persistence;
using System.Security.Claims;
using static TutorMatching.Student.Api.BusyTimes.Application.BusyScheduleHandlers;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.Student.Api.BusyTimes.Api;
public static class BusyScheduleEndpoints
{
    // Đăng ký nhóm endpoint BusySchedule: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
    public static IEndpointRouteBuilder MapBusySchedule(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/students/me").RequireAuthorization(p => p.RequireRole("Student"));
        group.MapGet("/busy-times", async (
            ClaimsPrincipal user,
            StudentDbContext db,
            CancellationToken ct) =>
            (await BusyScheduleHandlers.ListBusyTimes(user, db, ct)).ToHttpResult());
        group.MapPost("/busy-times", async (
            BusyTimeInput input,
            ClaimsPrincipal user,
            StudentDbContext db,
            CancellationToken ct) =>
            (await BusyScheduleHandlers.CreateBusyTime(input, user, db, ct)).ToHttpResult());
        group.MapPut("/busy-times/{id:guid}", async (
            Guid id,
            BusyTimeInput input,
            ClaimsPrincipal user,
            StudentDbContext db,
            CancellationToken ct) =>
            (await BusyScheduleHandlers.UpdateBusyTime(id, input, user, db, ct)).ToHttpResult());
        group.MapDelete("/busy-times/{id:guid}", async (
            Guid id,
            ClaimsPrincipal user,
            StudentDbContext db,
            CancellationToken ct) =>
            (await BusyScheduleHandlers.DeleteBusyTime(id, user, db, ct)).ToHttpResult());
        group.MapGet("/busy-slots", async (
            DateTimeOffset fromUtc,
            DateTimeOffset toUtc,
            ClaimsPrincipal user,
            StudentDbContext db,
            CancellationToken ct) =>
            (await BusyScheduleHandlers.QueryBusySlots(fromUtc, toUtc, user, db, ct)).ToHttpResult());
        return endpoints;
    }
}
