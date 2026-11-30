using TutorMatching.Student.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Student.Api.BusyTimes.Application;
public static partial class BusyScheduleHandlers
{
    // Xóa mục lịch bận của chính người gọi.
    public static async Task<ApplicationResult> DeleteBusyTime(Guid id, ClaimsPrincipal user, StudentDbContext db, CancellationToken ct)
    {
        var row = await db.BusyTimes.SingleOrDefaultAsync(b => b.Id == id && b.UserId == UserId(user), ct);
        if (row is null)
            return ApplicationResult.NotFound();
        db.BusyTimes.Remove(row);
        await db.SaveChangesAsync(ct);
        return ApplicationResult.NoContent();
    }
}
