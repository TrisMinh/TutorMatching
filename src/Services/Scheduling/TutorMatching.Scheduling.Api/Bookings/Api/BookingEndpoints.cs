using TutorMatching.Scheduling.Api.Bookings.Application.Ports;
using TutorMatching.Scheduling.Api.Bookings.Application;
using TutorMatching.Scheduling.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using static TutorMatching.Scheduling.Api.Bookings.Application.BookingHandlers;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.Scheduling.Api.Bookings.Api;
public static class BookingEndpoints
{
    // Đăng ký nhóm endpoint Booking: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
    public static IEndpointRouteBuilder MapBookingEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/bookings").WithTags("Bookings").RequireAuthorization();
        group.MapPost("/holds", async (
            CreateHoldRequest request,
            ClaimsPrincipal principal,
            HttpContext httpContext,
            SchedulingDbContext dbContext,
            IBookingHoldStore holdStore,
            ITutorClient tutorClient,
            StudentBusyClient busyClient,
            IStudentClient studentClient,
            AccountDirectoryClient directory,
            TimeProvider timeProvider,
            CancellationToken cancellationToken) =>
            (await BookingHandlers.CreateHoldAsync(request, principal, httpContext.ToCallerContext(), dbContext, holdStore, tutorClient, busyClient, studentClient, directory, timeProvider, cancellationToken)).ToHttpResult()).RequireAuthorization(policy => policy.RequireRole("Student"));
        group.MapDelete("/holds/{holdId:guid}", async (
            Guid holdId,
            string holdToken,
            ClaimsPrincipal principal,
            IBookingHoldStore holdStore,
            CancellationToken cancellationToken) =>
            (await BookingHandlers.ReleaseHoldAsync(holdId, holdToken, principal, holdStore, cancellationToken)).ToHttpResult()).RequireAuthorization(policy => policy.RequireRole("Student"));
        group.MapPost("/", async (
            ConfirmBookingRequest request,
            ClaimsPrincipal principal,
            HttpContext httpContext,
            SchedulingDbContext dbContext,
            IBookingHoldStore holdStore,
            ITutorClient tutorClient,
            StudentBusyClient busyClient,
            TimeProvider timeProvider,
            ILoggerFactory loggerFactory,
            CancellationToken cancellationToken) =>
            (await BookingHandlers.ConfirmAsync(request, principal, httpContext.ToCallerContext(), dbContext, holdStore, tutorClient, busyClient, timeProvider, loggerFactory, cancellationToken)).ToHttpResult()).RequireAuthorization(policy => policy.RequireRole("Student"));
        group.MapGet("/", async (
            ClaimsPrincipal principal,
            SchedulingDbContext dbContext,
            CancellationToken cancellationToken) =>
            (await BookingHandlers.ListAsync(principal, dbContext, cancellationToken)).ToHttpResult());
        group.MapGet("/{bookingId:guid}/student-profile", async (
            Guid bookingId,
            ClaimsPrincipal user,
            HttpContext context,
            SchedulingDbContext db,
            IStudentClient students,
            CancellationToken ct) =>
            (await BookingHandlers.GetBookingStudentProfile(bookingId, user, context.ToCallerContext(), db, students, ct)).ToHttpResult()).RequireAuthorization(p => p.RequireRole("Tutor"));
        group.MapGet("/{bookingId:guid}", async (
            Guid bookingId,
            ClaimsPrincipal user,
            HttpContext context,
            SchedulingDbContext db,
            IStudentClient students,
            CancellationToken ct) =>
            (await BookingHandlers.GetBooking(bookingId, user, context.ToCallerContext(), db, students, ct)).ToHttpResult());
        group.MapDelete("/{bookingId:guid}", async (
            Guid bookingId,
            string reasonCode,
            ClaimsPrincipal principal,
            HttpContext httpContext,
            SchedulingDbContext dbContext,
            TimeProvider timeProvider,
            CancellationToken cancellationToken) =>
            (await BookingHandlers.CancelAsync(bookingId, reasonCode, principal, httpContext.ToCallerContext(), dbContext, timeProvider, cancellationToken)).ToHttpResult());
        endpoints.MapPost("/internal/v1/slots/query", async (
            SlotQueryRequest request,
            ClaimsPrincipal user,
            SchedulingDbContext dbContext,
            CancellationToken cancellationToken) =>
            (await BookingHandlers.QueryBookedSlotsAsync(request, user, dbContext, cancellationToken)).ToHttpResult()).RequireAuthorization().WithTags("Internal");
        endpoints.MapGet("/internal/v1/reminders/{id:guid}", async (
            Guid id,
            SchedulingDbContext db,
            CancellationToken ct) =>
            (await BookingHandlers.GetBookingReminder(id, db, ct)).ToHttpResult()).RequireAuthorization(p => p.RequireRole("Service").RequireClaim("scope", "reminders.read"));
        return endpoints;
    }
}
