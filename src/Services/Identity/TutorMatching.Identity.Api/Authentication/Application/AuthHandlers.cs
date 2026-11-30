// Các hàm dùng chung cho đăng nhập/refresh: khóa family, chuẩn hóa lỗi và dữ liệu token trả về.

using TutorMatching.Identity.Api.Authentication.Infrastructure.Security;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Authentication.Application;
public static partial class AuthHandlers
{
    // Khóa transaction theo family của refresh token để các request xoay/thu hồi cùng chuỗi được phối hợp.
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
    // Chọn dữ liệu token được trả cho client; không đưa hash lưu nội bộ vào response.
    private static object ToResponse(TokenPair pair) => new
    {
        pair.AccessToken,
        pair.AccessTokenExpiresAtUtc,
        pair.RefreshToken,
        pair.RefreshTokenExpiresAtUtc,
        tokenType = "Bearer",
    };
}
