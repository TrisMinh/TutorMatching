using TutorMatching.Identity.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Authentication.Application;
public static partial class AuthHandlers
{
    // Lấy thông tin tài khoản đang đăng nhập từ định danh sub trong token.
    public static async Task<ApplicationResult> GetCurrentAccount(ClaimsPrincipal principal, IdentityDbContext db, CancellationToken ct)
    {
        var id = Guid.Parse(principal.FindFirstValue("sub")!);
        var account = await db.UserAccounts.AsNoTracking().SingleOrDefaultAsync(a => a.Id == id, ct);
        return account is null || !account.CanAuthenticate ? ApplicationResult.Unauthorized() : ApplicationResult.Ok(new { userId = account.Id, account.Email, role = account.Role.ToString(), account.DisplayName });
    }
}
