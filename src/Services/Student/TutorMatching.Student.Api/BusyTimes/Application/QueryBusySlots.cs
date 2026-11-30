using TutorMatching.Student.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Student.Api.BusyTimes.Application;
public static partial class BusyScheduleHandlers
{
    // Mở rộng lịch bận lặp theo tuần thành các khoảng UTC trong phạm vi cần truy vấn.
    public static async Task<ApplicationResult> QueryBusySlots(DateTimeOffset fromUtc, DateTimeOffset toUtc, ClaimsPrincipal user, StudentDbContext db, CancellationToken ct)
    {
        if (toUtc <= fromUtc || toUtc - fromUtc > TimeSpan.FromDays(370))
            return ApplicationResult.BadRequest(new { error = "A positive range up to 370 days is required." });
        var rows = await db.BusyTimes.AsNoTracking().Where(b => b.UserId == UserId(user) && b.StartAtUtc < toUtc).ToArrayAsync(ct);
        var slots = rows.SelectMany(b => Enumerable.Range(0, b.RepeatWeeks).Select(i => new { startAtUtc = b.StartAtUtc.AddDays(i * 7), endAtUtc = b.EndAtUtc.AddDays(i * 7) })).Where(s => s.startAtUtc < toUtc && fromUtc < s.endAtUtc).OrderBy(s => s.startAtUtc);
        return ApplicationResult.Ok(slots);
    }
}
