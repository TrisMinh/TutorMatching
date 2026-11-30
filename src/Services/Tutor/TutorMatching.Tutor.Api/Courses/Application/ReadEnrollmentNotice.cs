using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseHandlers
{
    // Đánh dấu thông báo đăng ký thuộc người gọi là đã đọc.
    public static async Task<ApplicationResult> ReadEnrollmentNotice(Guid noticeId, ClaimsPrincipal user, TutorDbContext db, CancellationToken ct)
    {
        var uid = Guid.Parse(user.FindFirstValue("sub")!);
        var notice = await db.EnrollmentNotices.SingleOrDefaultAsync(n => n.Id == noticeId && n.TutorUserId == uid, ct);
        if (notice is null)
            return ApplicationResult.NotFound();
        if (notice.ReadAtUtc is null)
        {
            notice.ReadAtUtc = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync(ct);
        }

        return ApplicationResult.NoContent();
    }
}
