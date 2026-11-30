using TutorMatching.Identity.Api.Authentication.Infrastructure.Security;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Authentication.Application;
public static partial class AuthHandlers
{
    // Thu hồi phiên theo refresh token; không làm mọi access JWT đã phát mất hiệu lực tức thì.
    public static async Task<ApplicationResult> RevokeAsync(RefreshRequest request, IdentityDbContext dbContext, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        var hash = TokenService.HashRefreshToken(request.RefreshToken);
        await using var transaction = dbContext.Database.IsRelational() ? await dbContext.Database.BeginTransactionAsync(cancellationToken) : null;
        if (dbContext.Database.IsRelational())
        {
            var owner = await dbContext.RefreshSessions.Where(s => s.TokenHash == hash).Select(s => (Guid? )s.UserId).SingleOrDefaultAsync(cancellationToken);
            if (owner is not null)
                await dbContext.Database.ExecuteSqlInterpolatedAsync($"SELECT id FROM user_accounts WHERE id = {owner.Value} FOR UPDATE", cancellationToken);
        }

        await LockRefreshFamilyAsync(dbContext, hash, cancellationToken);
        var session = await dbContext.RefreshSessions.SingleOrDefaultAsync(candidate => candidate.TokenHash == hash, cancellationToken);
        session?.Revoke(timeProvider.GetUtcNow());
        await dbContext.SaveChangesAsync(cancellationToken);
        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);
        return ApplicationResult.NoContent();
    }
}
