using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.Tutor.Api.Profiles.Application;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using static TutorMatching.Tutor.Api.Profiles.Application.TutorHandlers;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.Tutor.Api.Profiles.Api;
public static class TutorEndpoints
{
    // Đăng ký nhóm endpoint Tutor: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
    public static IEndpointRouteBuilder MapTutorEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var publicGroup = endpoints.MapGroup("/api/v1/tutors").WithTags("Tutors");
        publicGroup.MapGet("/", async (
            Guid? subjectId,
            int page,
            int pageSize,
            Guid? tutorId,
            string? query,
            AccountDirectoryClient directory,
            TutorDbContext dbContext,
            CancellationToken cancellationToken) =>
            (await TutorHandlers.SearchAsync(subjectId, page, pageSize, tutorId, query, directory, dbContext, cancellationToken)).ToHttpResult()).AllowAnonymous();
        publicGroup.MapGet("/{id:guid}", async (
            Guid id,
            TutorDbContext dbContext,
            CancellationToken cancellationToken) =>
            (await TutorHandlers.GetByIdAsync(id, dbContext, cancellationToken)).ToHttpResult()).AllowAnonymous();
        publicGroup.MapGet("/me", async (
            ClaimsPrincipal user,
            TutorDbContext db,
            CancellationToken ct) =>
            (await TutorHandlers.GetMe(user, db, ct)).ToHttpResult()).RequireAuthorization(policy => policy.RequireRole("Tutor"));
        publicGroup.MapPut("/me", async (
            TutorProfileRequest request,
            ClaimsPrincipal principal,
            TutorDbContext dbContext,
            TimeProvider timeProvider,
            CancellationToken cancellationToken) =>
            (await TutorHandlers.UpsertProfileAsync(request, principal, dbContext, timeProvider, cancellationToken)).ToHttpResult()).RequireAuthorization(policy => policy.RequireRole("Tutor"));
        publicGroup.MapPut("/me/subjects", async (
            IReadOnlyCollection<TutorSubjectRequest> request,
            ClaimsPrincipal principal,
            TutorDbContext dbContext,
            CancellationToken cancellationToken) =>
            (await TutorHandlers.ReplaceSubjectsAsync(request, principal, dbContext, cancellationToken)).ToHttpResult()).RequireAuthorization(policy => policy.RequireRole("Tutor"));
        publicGroup.MapPut("/me/availability", async (
            IReadOnlyCollection<AvailabilityRequest> request,
            ClaimsPrincipal principal,
            TutorDbContext dbContext,
            TimeProvider timeProvider,
            CancellationToken cancellationToken) =>
            (await TutorHandlers.ReplaceAvailabilityAsync(request, principal, dbContext, timeProvider, cancellationToken)).ToHttpResult()).RequireAuthorization(policy => policy.RequireRole("Tutor"));
        endpoints.MapGet("/internal/v1/tutors/{id:guid}/contact", async (
            Guid id,
            TutorDbContext db,
            CancellationToken ct) =>
            (await TutorHandlers.GetTutorContact(id, db, ct)).ToHttpResult()).RequireAuthorization(p => p.RequireRole("Service").RequireClaim("scope", "identity.directory"));
        endpoints.MapGet("/internal/v1/tutors/{id:guid}/availability", async (
            Guid id,
            Guid subjectId,
            DateTimeOffset startAtUtc,
            ClaimsPrincipal principal,
            TutorDbContext dbContext,
            CancellationToken cancellationToken) =>
            (await TutorHandlers.ValidateAvailabilityAsync(id, subjectId, startAtUtc, principal, dbContext, cancellationToken)).ToHttpResult()).RequireAuthorization().WithTags("Internal");
        return endpoints;
    }
}
