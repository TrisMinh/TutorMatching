using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Security;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseLifecycleHandlers
{
    // Đánh dấu thông báo vòng đời khóa học thuộc người gọi là đã đọc.
    public static async Task<ApplicationResult> ReadLifecycleNotice(Guid id, ClaimsPrincipal user, TutorDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var uid = Guid.Parse(user.FindFirstValue("sub")!);
        var notice = await db.CourseLifecycleNotices.SingleOrDefaultAsync(n => n.Id == id && n.RecipientUserId == uid, ct);
        if (notice is null)
            return ApplicationResult.NotFound();
        if (notice.ReadAtUtc is null)
        {
            notice.ReadAtUtc = clock.GetUtcNow();
            await db.SaveChangesAsync(ct);
        }

        return ApplicationResult.NoContent();
    }
}
