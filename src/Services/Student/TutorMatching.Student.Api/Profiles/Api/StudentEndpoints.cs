using TutorMatching.Student.Api.Infrastructure.Persistence;
using TutorMatching.Student.Api.Profiles.Application;
using System.Security.Claims;
using static TutorMatching.Student.Api.Profiles.Application.StudentHandlers;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.Student.Api.Profiles.Api;
public static class StudentEndpoints
{
    // Đăng ký nhóm endpoint Student: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
    public static IEndpointRouteBuilder MapStudentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/students").WithTags("Students").RequireAuthorization(policy => policy.RequireRole("Student"));
        group.MapGet("/me", async (
            ClaimsPrincipal principal,
            StudentDbContext dbContext,
            StudentProfileBootstrap bootstrap,
            CancellationToken cancellationToken) =>
            (await StudentHandlers.GetMeAsync(principal, dbContext, bootstrap, cancellationToken)).ToHttpResult());
        group.MapPut("/me", async (
            StudentProfileRequest request,
            ClaimsPrincipal principal,
            StudentDbContext dbContext,
            TimeProvider timeProvider,
            CancellationToken cancellationToken) =>
            (await StudentHandlers.UpsertAsync(request, principal, dbContext, timeProvider, cancellationToken)).ToHttpResult());
        group.MapPut("/me/interests", async (
            IReadOnlyCollection<SubjectInterestRequest> request,
            ClaimsPrincipal principal,
            StudentDbContext dbContext,
            TimeProvider timeProvider,
            CancellationToken cancellationToken) =>
            (await StudentHandlers.ReplaceInterestsAsync(request, principal, dbContext, timeProvider, cancellationToken)).ToHttpResult());
        group.MapGet("/me/saved-tutors", async (
            ClaimsPrincipal user,
            StudentDbContext db,
            CancellationToken ct) =>
            (await StudentHandlers.ListSavedTutors(user, db, ct)).ToHttpResult());
        group.MapPut("/me/saved-tutors/{tutorId:guid}", async (
            Guid tutorId,
            ClaimsPrincipal user,
            StudentDbContext db,
            StudentProfileBootstrap bootstrap,
            IHttpClientFactory clients,
            IConfiguration config,
            CancellationToken ct) =>
            (await StudentHandlers.SaveTutor(tutorId, user, db, bootstrap, clients, config, ct)).ToHttpResult());
        group.MapDelete("/me/saved-tutors/{tutorId:guid}", async (
            Guid tutorId,
            ClaimsPrincipal user,
            StudentDbContext db,
            CancellationToken ct) =>
            (await StudentHandlers.UnsaveTutor(tutorId, user, db, ct)).ToHttpResult());
        endpoints.MapGet("/internal/v1/students/by-user/{userId:guid}", async (
            Guid userId,
            StudentDbContext dbContext,
            StudentProfileBootstrap bootstrap,
            CancellationToken cancellationToken) =>
            (await StudentHandlers.GetByUserIdAsync(userId, dbContext, bootstrap, cancellationToken)).ToHttpResult()).RequireAuthorization(policy => policy.RequireRole("Service").RequireClaim("scope", "student.profile")).WithTags("Internal");
        return endpoints;
    }
}
