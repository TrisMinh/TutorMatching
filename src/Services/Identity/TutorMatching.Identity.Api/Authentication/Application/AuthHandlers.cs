using TutorMatching.Identity.Api.Authentication.Infrastructure.Security;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Authentication.Application;
public static partial class AuthHandlers
{
    private static async Task LockRefreshFamilyAsync(IdentityDbContext db, string hash, CancellationToken ct)
    {
        if (!db.Database.IsRelational())
            return;
        var family = await db.RefreshSessions.Where(s => s.TokenHash == hash).Select(s => (Guid? )s.FamilyId).SingleOrDefaultAsync(ct);
        if (family is null)
            return;
        var key = $"refresh:{family}";
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))", ct);
    }

    private static ApplicationResult Unauthorized() => ApplicationResult.Problem(title: "Invalid credentials or session.", type: "https://tutormatching.local/problems/invalid-credentials", statusCode: 401);
    private static object ToResponse(TokenPair pair) => new
    {
        pair.AccessToken,
        pair.AccessTokenExpiresAtUtc,
        pair.RefreshToken,
        pair.RefreshTokenExpiresAtUtc,
        tokenType = "Bearer",
    };
}
