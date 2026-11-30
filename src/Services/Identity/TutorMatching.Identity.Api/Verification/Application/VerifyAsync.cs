using TutorMatching.Identity.Api.Accounts.Domain;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Verification.Application;
public static partial class EmailVerificationHandlers
{
    // Kiểm tra mã xác minh và giới hạn thử sai; mã hợp lệ thì kích hoạt tài khoản và tiêu thụ mã.
    public static async Task<ApplicationResult> VerifyAsync(VerifyInput input, IdentityDbContext db, EmailVerificationService service, TimeProvider clock, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Email) || input.Email.Length > 320 || input.Code is null || input.Code.Length != 6 || input.Code.Any(c => c is < '0' or > '9'))
            return InvalidCode();
        await using var tx = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        var account = await LockAccount(db, input.Email, ct);
        if (account is null || account.Status != AccountStatus.PendingVerification)
            return InvalidCode();
        var row = await db.EmailVerifications.SingleOrDefaultAsync(v => v.UserId == account.Id, ct);
        if (row is null || row.ExpiresAtUtc <= clock.GetUtcNow() || row.FailedAttempts >= 5)
            return InvalidCode();
        var matches = CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(row.CodeHash), Encoding.ASCII.GetBytes(service.Hash(account.Id, input.Code)));
        if (!matches)
        {
            row.FailedAttempts++;
            await db.SaveChangesAsync(ct);
            if (tx is not null)
                await tx.CommitAsync(ct);
            return InvalidCode();
        }

        account.VerifyEmail(clock.GetUtcNow());
        db.EmailVerifications.Remove(row);
        await db.SaveChangesAsync(ct);
        if (tx is not null)
            await tx.CommitAsync(ct);
        return ApplicationResult.Ok(new { message = "Email verified. You can now sign in.", role = account.Role.ToString() });
    }
}
