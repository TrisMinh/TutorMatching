using TutorMatching.Identity.Api.Authentication.Infrastructure.Security;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Accounts.Application;
public static partial class AccountHandlers
{
    // Kiểm tra token reset, đổi hash mật khẩu, vô hiệu hóa token reset và thu hồi refresh session.
    public static async Task<ApplicationResult> ResetPassword(ResetPasswordInput input, IdentityDbContext db, IPasswordHasher<string> hasher, TimeProvider clock, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Token) || input.Token.Length > 256 || input.Password is null || input.Password.Length is < 12 or > 128)
            return ApplicationResult.BadRequest(new { error = "A valid reset link and a password of 12–128 characters are required." });
        var hash = TokenService.HashRefreshToken(input.Token);
        var owner = await db.PasswordResets.Where(r => r.TokenHash == hash).Select(r => (Guid? )r.UserId).SingleOrDefaultAsync(ct);
        if (owner is null)
            return InvalidReset();
        await using var tx = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        await LockAccount(db, owner.Value, ct);
        var reset = await db.PasswordResets.SingleAsync(r => r.TokenHash == hash, ct);
        var now = clock.GetUtcNow();
        var account = await db.UserAccounts.SingleAsync(u => u.Id == owner, ct);
        if (reset.UsedAtUtc is not null || reset.ExpiresAtUtc <= now || !account.CanAuthenticate)
            return InvalidReset();
        account.ChangePassword(hasher.HashPassword(account.Email, input.Password), now);
        foreach (var token in await db.PasswordResets.Where(r => r.UserId == owner && r.UsedAtUtc == null).ToListAsync(ct))
            token.UsedAtUtc = now;
        foreach (var session in await db.RefreshSessions.Where(s => s.UserId == owner && s.RevokedAtUtc == null).ToListAsync(ct))
            session.Revoke(now);
        await db.SaveChangesAsync(ct);
        if (tx is not null)
            await tx.CommitAsync(ct);
        return ApplicationResult.NoContent();
    }
}
