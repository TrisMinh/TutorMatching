using TutorMatching.Student.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Student.Api.BusyTimes.Application;
public static partial class BusyScheduleHandlers
{
    // Lấy các mục lịch bận do chính học sinh khai báo.
    public static async Task<ApplicationResult> ListBusyTimes(ClaimsPrincipal user, StudentDbContext db, CancellationToken ct)
    {
        return ApplicationResult.Ok(await db.BusyTimes.AsNoTracking().Where(b => b.UserId == UserId(user)).OrderBy(b => b.StartAtUtc).ToArrayAsync(ct));
    }
}
