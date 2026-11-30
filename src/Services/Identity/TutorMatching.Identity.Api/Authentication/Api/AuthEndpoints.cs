using TutorMatching.Identity.Api.Authentication.Application;
using TutorMatching.Identity.Api.Authentication.Infrastructure.Security;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using TutorMatching.Identity.Api.Verification.Application;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

using static TutorMatching.Identity.Api.Authentication.Application.AuthHandlers;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.Identity.Api.Authentication.Api;
public static class AuthEndpoints
{
    // Đăng ký nhóm endpoint Auth: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/auth").WithTags("Authentication").RequireRateLimiting("auth");
        group.MapPost("/register", async (
            RegisterRequest request,
            EmailVerificationService emailVerification,
            IdentityDbContext dbContext,
            IPasswordHasher<string> passwordHasher,
            TimeProvider timeProvider,
            CancellationToken cancellationToken) =>
            (await AuthHandlers.RegisterAsync(request, emailVerification, dbContext, passwordHasher, timeProvider, cancellationToken)).ToHttpResult()).AllowAnonymous();
        group.MapPost("/login", async (
            LoginRequest request,
            IdentityDbContext dbContext,
            IPasswordHasher<string> passwordHasher,
            TokenService tokenService,
            TimeProvider timeProvider,
            CancellationToken cancellationToken) =>
            (await AuthHandlers.LoginAsync(request, dbContext, passwordHasher, tokenService, timeProvider, cancellationToken)).ToHttpResult()).AllowAnonymous();
        group.MapPost("/refresh", async (
            RefreshRequest request,
            IdentityDbContext dbContext,
            TokenService tokenService,
            TimeProvider timeProvider,
            CancellationToken cancellationToken) =>
            (await AuthHandlers.RefreshAsync(request, dbContext, tokenService, timeProvider, cancellationToken)).ToHttpResult()).AllowAnonymous();
        group.MapPost("/revoke", async (
            RefreshRequest request,
            IdentityDbContext dbContext,
            TimeProvider timeProvider,
            CancellationToken cancellationToken) =>
            (await AuthHandlers.RevokeAsync(request, dbContext, timeProvider, cancellationToken)).ToHttpResult()).AllowAnonymous();
        endpoints.MapGet("/api/v1/users/me", async (
            ClaimsPrincipal principal,
            IdentityDbContext db,
            CancellationToken ct) =>
            (await AuthHandlers.GetCurrentAccount(principal, db, ct)).ToHttpResult()).RequireAuthorization().WithTags("Users");
        return endpoints;
    }
}
