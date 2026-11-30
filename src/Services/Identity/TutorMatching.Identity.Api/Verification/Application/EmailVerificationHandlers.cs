// Gom thao tác khóa tài khoản, phản hồi lỗi mã xác minh và các kiểu đầu vào liên quan.

using TutorMatching.Identity.Api.Accounts.Domain;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Verification.Application;
public static partial class EmailVerificationHandlers
{
    // Chuẩn hóa email rồi tìm/khóa tài khoản để hai request xác minh không cùng tiêu thụ mã.
    private static async Task<UserAccount?> LockAccount(IdentityDbContext db, string email, CancellationToken ct)
    {
        var normalized = email.Trim().ToUpperInvariant();
        return db.Database.IsRelational() ? (await db.UserAccounts.FromSqlInterpolated($"SELECT * FROM user_accounts WHERE normalized_email = {normalized} FOR UPDATE").ToListAsync(ct)).SingleOrDefault() : await db.UserAccounts.SingleOrDefaultAsync(u => u.NormalizedEmail == normalized, ct);
    }

    private static ApplicationResult InvalidCode() => ApplicationResult.BadRequest(new { error = "Invalid or expired verification code. Request a new code if needed." });
    public sealed record VerifyInput(string Email, string Code);
    public sealed record ResendInput(string Email);
}
