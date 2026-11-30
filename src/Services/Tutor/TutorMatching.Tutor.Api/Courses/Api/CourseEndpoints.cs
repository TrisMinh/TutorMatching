using TutorMatching.Tutor.Api.Courses.Application;
using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using static TutorMatching.Tutor.Api.Courses.Application.CourseHandlers;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.Tutor.Api.Courses.Api;
public static class CourseEndpoints
{
    // Đăng ký nhóm endpoint Course: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
    public static void MapCourseEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapCourseLifecycle();
        endpoints.MapPost("/internal/v1/course-slots/query", async (
            CourseSlotQuery request,
            ClaimsPrincipal user,
            TutorDbContext db,
            CancellationToken ct) =>
            (await CourseHandlers.QueryCourseSlots(request, user, db, ct)).ToHttpResult()).RequireAuthorization(p => p.RequireRole("Student")).WithTags("Internal");
        var reminderGroup = endpoints.MapGroup("/internal/v1/course-reminders").RequireAuthorization(p => p.RequireRole("Service").RequireClaim("scope", "reminders.read"));
        reminderGroup.MapGet("/", async (
            DateTimeOffset from,
            DateTimeOffset to,
            TutorDbContext db,
            CancellationToken ct) =>
            (await CourseHandlers.List(from, to, db, ct)).ToHttpResult());
        reminderGroup.MapGet("/{id:guid}", async (
            Guid id,
            Guid recipient,
            TutorDbContext db,
            CancellationToken ct) =>
            (await CourseHandlers.GetById(id, recipient, db, ct)).ToHttpResult());
        var group = endpoints.MapGroup("/api/v1/courses").WithTags("Courses");
        group.MapGet("/enrollment-notifications", async (
            ClaimsPrincipal user,
            TutorDbContext db,
            AccountDirectoryClient directory,
            CancellationToken ct) =>
            (await CourseHandlers.GetEnrollmentNotifications(user, db, directory, ct)).ToHttpResult()).RequireAuthorization(p => p.RequireRole("Tutor"));
        group.MapPut("/enrollment-notifications/{noticeId:guid}/read", async (
            Guid noticeId,
            ClaimsPrincipal user,
            TutorDbContext db,
            CancellationToken ct) =>
            (await CourseHandlers.ReadEnrollmentNotice(noticeId, user, db, ct)).ToHttpResult()).RequireAuthorization(p => p.RequireRole("Tutor"));
        group.MapGet("/mine", async (
            ClaimsPrincipal user,
            TutorDbContext db,
            CancellationToken ct) =>
            (await CourseHandlers.GetMine(user, db, ct)).ToHttpResult()).RequireAuthorization(p => p.RequireRole("Student", "Tutor"));
        group.MapGet("/", async (
            TutorDbContext db,
            AccountDirectoryClient directory,
            CancellationToken ct) =>
            (await CourseHandlers.ListCourses(db, directory, ct)).ToHttpResult()).AllowAnonymous();
        group.MapGet("/{id}", async (
            string id,
            TutorDbContext db,
            CancellationToken ct) =>
            (await CourseHandlers.GetCourse(id, db, ct)).ToHttpResult()).AllowAnonymous();
        group.MapPut("/{id}", async (
            string id,
            CourseInput input,
            ClaimsPrincipal user,
            TutorDbContext db,
            HttpContext context,
            IHttpClientFactory clients,
            CancellationToken ct) =>
            (await CourseHandlers.SaveCourse(id, input, user, db, context.ToCallerContext(), clients, ct)).ToHttpResult()).RequireAuthorization(p => p.RequireRole("Tutor"));
        group.MapPost("/{id}/enrollments", async (
            string id,
            ClaimsPrincipal user,
            TutorDbContext db,
            HttpContext context,
            IHttpClientFactory clients,
            StudentBusyClient busyClient,
            CancellationToken ct) =>
            (await CourseHandlers.EnrollInCourse(id, user, db, context.ToCallerContext(), clients, busyClient, ct)).ToHttpResult()).RequireAuthorization(p => p.RequireRole("Student"));
    }
}
