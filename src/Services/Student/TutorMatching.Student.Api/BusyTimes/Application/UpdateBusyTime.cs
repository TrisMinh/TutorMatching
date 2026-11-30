using TutorMatching.Student.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Student.Api.BusyTimes.Application;
public static partial class BusyScheduleHandlers
{
    // Kiểm tra dữ liệu, tìm mục lịch bận thuộc người gọi rồi cập nhật và lưu vào database.
    public static async Task<ApplicationResult> UpdateBusyTime(Guid id, BusyTimeInput input, ClaimsPrincipal user, StudentDbContext db, CancellationToken ct)
    {
        if (!Valid(input))
            return ApplicationResult.BadRequest(new { error = "Provide a label, valid UTC dates and 1–52 weekly occurrences." });
        var row = await db.BusyTimes.SingleOrDefaultAsync(b => b.Id == id && b.UserId == UserId(user), ct);
        if (row is null)
            return ApplicationResult.NotFound();
        Apply(row, input);
        await db.SaveChangesAsync(ct);
        return ApplicationResult.Ok(row);
    }
}
