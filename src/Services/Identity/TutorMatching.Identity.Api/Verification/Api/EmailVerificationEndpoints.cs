using TutorMatching.Identity.Api.Infrastructure.Persistence;
using TutorMatching.Identity.Api.Verification.Application;

using static TutorMatching.Identity.Api.Verification.Application.EmailVerificationHandlers;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.Identity.Api.Verification.Api;
public static class EmailVerificationEndpoints
{
    // Đăng ký nhóm endpoint EmailVerification: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
    public static void MapEmailVerificationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/auth").RequireRateLimiting("auth");
        group.MapPost("/verify-email", async (
            VerifyInput input,
            IdentityDbContext db,
            EmailVerificationService service,
            TimeProvider clock,
            CancellationToken ct) =>
            (await EmailVerificationHandlers.VerifyAsync(input, db, service, clock, ct)).ToHttpResult()).AllowAnonymous();
        group.MapPost("/resend-verification", async (
            ResendInput input,
            IdentityDbContext db,
            EmailVerificationService service,
            TimeProvider clock,
            CancellationToken ct) =>
            (await EmailVerificationHandlers.ResendAsync(input, db, service, clock, ct)).ToHttpResult()).AllowAnonymous();
    }
}
