using TutorMatching.Identity.Api.Accounts.Application;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using TutorMatching.BuildingBlocks.Security;

using static TutorMatching.Identity.Api.Accounts.Application.AccountHandlers;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.Identity.Api.Accounts.Api;
public static class AccountEndpoints
{
    // Đăng ký nhóm endpoint Account: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
    public static void MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/users/me/settings", async (
            ClaimsPrincipal user,
            IdentityDbContext db,
            CancellationToken ct) =>
            (await AccountHandlers.GetMySettings(user, db, ct)).ToHttpResult()).RequireAuthorization();
        app.MapPut("/api/v1/users/me/settings", async (
            AccountPreferences input,
            ClaimsPrincipal user,
            IdentityDbContext db,
            CancellationToken ct) =>
            (await AccountHandlers.SaveSettings(input, user, db, ct)).ToHttpResult()).RequireAuthorization();
        var directory = app.MapGroup("/internal/v1/users").RequireAuthorization(p => p.RequireRole("Service").RequireClaim("scope", "identity.directory"));
        directory.MapGet("/hidden-tutors", async (
            IdentityDbContext db,
            CancellationToken ct) =>
            (await AccountHandlers.ListHiddenTutors(db, ct)).ToHttpResult());
        directory.MapGet("/{id:guid}/delivery", async (
            Guid id,
            IdentityDbContext db,
            CancellationToken ct) =>
            (await AccountHandlers.GetDeliveryPreferences(id, db, ct)).ToHttpResult());
        var auth = app.MapGroup("/api/v1/auth").RequireRateLimiting("auth");
        auth.MapPost("/forgot-password", async (
            ForgotPasswordInput input,
            IdentityDbContext db,
            IConfiguration config,
            TimeProvider clock,
            CancellationToken ct) =>
            (await AccountHandlers.ForgotPassword(input, db, config, clock, ct)).ToHttpResult()).AllowAnonymous();
        auth.MapPost("/reset-password", async (
            ResetPasswordInput input,
            IdentityDbContext db,
            IPasswordHasher<string> hasher,
            TimeProvider clock,
            CancellationToken ct) =>
            (await AccountHandlers.ResetPassword(input, db, hasher, clock, ct)).ToHttpResult()).AllowAnonymous();
    }
}
