using TutorMatching.Identity.Api.Accounts.Domain;
using TutorMatching.Identity.Api.Authentication.Domain;
using TutorMatching.Identity.Api.Authentication.Infrastructure.Security;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Authentication.Application;
public static partial class AuthHandlers
{
    // Kiểm tra mật khẩu/trạng thái tài khoản, cấp cặp token và lưu phiên bằng hash refresh token.
    public static async Task<ApplicationResult> LoginAsync(LoginRequest request, IdentityDbContext dbContext, IPasswordHasher<string> passwordHasher, TokenService tokenService, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || request.Email.Length > 320 || string.IsNullOrEmpty(request.Password) || request.Password.Length > 128)
            return ApplicationResult.BadRequest(new { error = "Email and password are required." });
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        await using var transaction = dbContext.Database.IsRelational() ? await dbContext.Database.BeginTransactionAsync(cancellationToken) : null;
        var account = dbContext.Database.IsRelational() ? (await dbContext.UserAccounts.FromSqlInterpolated($"SELECT * FROM user_accounts WHERE normalized_email = {normalizedEmail} FOR UPDATE").ToListAsync(cancellationToken)).SingleOrDefault() : await dbContext.UserAccounts.SingleOrDefaultAsync(candidate => candidate.NormalizedEmail == normalizedEmail, cancellationToken);
        if (account is null || account.Status == AccountStatus.Disabled)
        {
            return Unauthorized();
        }

        var verification = passwordHasher.VerifyHashedPassword(account.Email, account.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return Unauthorized();
        }

        if (account.Status == AccountStatus.PendingVerification)
            return ApplicationResult.Json(new { code = "email_verification_required", error = "Verify your email before signing in." }, statusCode: 403);
        var pair = tokenService.Issue(account);
        account.RecordLogin(timeProvider.GetUtcNow());
        dbContext.RefreshSessions.Add(RefreshSession.Create(account.Id, pair.RefreshTokenHash, timeProvider.GetUtcNow(), pair.RefreshTokenExpiresAtUtc, pair.SessionId));
        await dbContext.SaveChangesAsync(cancellationToken);
        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);
        return ApplicationResult.Ok(ToResponse(pair));
    }
}
