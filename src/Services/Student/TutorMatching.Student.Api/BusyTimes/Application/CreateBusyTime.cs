using TutorMatching.Student.Api.BusyTimes.Domain;
using TutorMatching.Student.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Student.Api.BusyTimes.Application;
public static partial class BusyScheduleHandlers
{
    // Kiểm tra và lưu mục lịch bận mới cho học sinh đang đăng nhập.
    public static async Task<ApplicationResult> CreateBusyTime(BusyTimeInput input, ClaimsPrincipal user, StudentDbContext db, CancellationToken ct)
    {
        if (!Valid(input))
            return ApplicationResult.BadRequest(new { error = "Label (1–120 characters), valid UTC dates, a duration up to 7 days and 1–52 weekly occurrences are required." });
        if (await db.BusyTimes.CountAsync(b => b.UserId == UserId(user), ct) >= 200)
            return ApplicationResult.BadRequest(new { error = "You can save up to 200 busy schedules. Remove old entries first." });
        var row = new StudentBusyTime
        {
            Id = Guid.NewGuid(),
            UserId = UserId(user)
        };
        Apply(row, input);
        db.BusyTimes.Add(row);
        await db.SaveChangesAsync(ct);
        return ApplicationResult.Created($"/api/v1/students/me/busy-times/{row.Id}", row);
    }
}
