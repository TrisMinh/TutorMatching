using TutorMatching.Identity.Api.Authentication.Infrastructure.Security;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Authentication.Application;
public static partial class AuthHandlers
{
    // Đổi refresh token còn hiệu lực lấy cặp token mới; thu hồi cả family nếu phiên cũ bị dùng lại.
    public static async Task<ApplicationResult> RefreshAsync(RefreshRequest request, IdentityDbContext dbContext, TokenService tokenService, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var hash = TokenService.HashRefreshToken(request.RefreshToken);
        await using var transaction = dbContext.Database.IsRelational() ? await dbContext.Database.BeginTransactionAsync(cancellationToken) : null;
        if (dbContext.Database.IsRelational())
        {
            var owner = await dbContext.RefreshSessions.Where(s => s.TokenHash == hash).Select(s => (Guid? )s.UserId).SingleOrDefaultAsync(cancellationToken);
            if (owner is not null)
                await dbContext.Database.ExecuteSqlInterpolatedAsync($"SELECT id FROM user_accounts WHERE id = {owner.Value} FOR UPDATE", cancellationToken);
        }

        await LockRefreshFamilyAsync(dbContext, hash, cancellationToken);
        var session = dbContext.Database.IsRelational() ? (await dbContext.RefreshSessions.FromSqlInterpolated($"SELECT * FROM refresh_sessions WHERE token_hash = {hash} FOR UPDATE").ToListAsync(cancellationToken)).SingleOrDefault() : await dbContext.RefreshSessions.SingleOrDefaultAsync(candidate => candidate.TokenHash == hash, cancellationToken);
        if (session is null)
        {
            return Unauthorized();
        }

        // Refresh cũ được gửi lại có thể là replay; thu hồi cả family thay vì cấp tiếp token.
        if (!session.IsActive(now))
        {
            var family = await dbContext.RefreshSessions.Where(candidate => candidate.FamilyId == session.FamilyId).ToListAsync(cancellationToken);
            foreach (var member in family)
            {
                member.Revoke(now);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            if (transaction is not null)
                await transaction.CommitAsync(cancellationToken);
            return Unauthorized();
        }

        var account = await dbContext.UserAccounts.FindAsync([session.UserId], cancellationToken);
        if (account is null || !account.CanAuthenticate)
        {
            return Unauthorized();
        }

        var pair = tokenService.Issue(account, session.FamilyId);
        var replacement = session.Rotate(pair.RefreshTokenHash, now, pair.RefreshTokenExpiresAtUtc);
        dbContext.RefreshSessions.Add(replacement);
        await dbContext.SaveChangesAsync(cancellationToken);
        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);
        return ApplicationResult.Ok(ToResponse(pair));
    }
}
