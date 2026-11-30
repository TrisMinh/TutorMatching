using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Profiles.Application;
public static partial class TutorHandlers
{
    // Lấy hồ sơ gia sư gắn với tài khoản đang đăng nhập.
    public static async Task<ApplicationResult> GetMe(ClaimsPrincipal user, TutorDbContext db, CancellationToken ct)
    {
        var id = await db.TutorProfiles.Where(t => t.UserId == GetUserId(user)).Select(t => (Guid? )t.Id).SingleOrDefaultAsync(ct);
        return id is null ? ApplicationResult.NotFound() : await GetByIdAsync(id.Value, db, ct);
    }
}
