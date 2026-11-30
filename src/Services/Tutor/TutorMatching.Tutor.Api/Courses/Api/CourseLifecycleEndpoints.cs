using TutorMatching.Tutor.Api.Courses.Application;
using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using System.Security.Claims;
using TutorMatching.BuildingBlocks.Security;
using static TutorMatching.Tutor.Api.Courses.Application.CourseLifecycleHandlers;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.Tutor.Api.Courses.Api;
public static class CourseLifecycleEndpoints
{
    // Đăng ký nhóm endpoint CourseLifecycle: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
    public static void MapCourseLifecycle(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/courses").RequireAuthorization();
        group.MapPut("/{id}/status", async (
            string id,
            CourseStatusInput input,
            ClaimsPrincipal user,
            TutorDbContext db,
            TimeProvider clock,
            CancellationToken ct) =>
            (await CourseLifecycleHandlers.ChangeStatus(id, input, user, db, clock, ct)).ToHttpResult()).RequireAuthorization(p => p.RequireRole("Tutor"));
        group.MapDelete("/{id}/enrollments/me", async (
            string id,
            ClaimsPrincipal user,
            TutorDbContext db,
            TimeProvider clock,
            CancellationToken ct) =>
            (await CourseLifecycleHandlers.Withdraw(id, user, db, clock, ct)).ToHttpResult()).RequireAuthorization(p => p.RequireRole("Student"));
        group.MapGet("/lifecycle-notifications", async (
            ClaimsPrincipal user,
            TutorDbContext db,
            AccountDirectoryClient directory,
            CancellationToken ct) =>
            (await CourseLifecycleHandlers.GetLifecycleNotifications(user, db, directory, ct)).ToHttpResult());
        group.MapPut("/lifecycle-notifications/{id:guid}/read", async (
            Guid id,
            ClaimsPrincipal user,
            TutorDbContext db,
            TimeProvider clock,
            CancellationToken ct) =>
            (await CourseLifecycleHandlers.ReadLifecycleNotice(id, user, db, clock, ct)).ToHttpResult());
    }
}
