using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Security;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseLifecycleHandlers
{
    // Lấy các thông báo thay đổi vòng đời khóa học dành cho người gọi.
    public static async Task<ApplicationResult> GetLifecycleNotifications(ClaimsPrincipal user, TutorDbContext db, AccountDirectoryClient directory, CancellationToken ct)
    {
        var uid = Guid.Parse(user.FindFirstValue("sub")!);
        var account = await directory.GetAsync(uid, ct);
        if (account is null || !account.Settings.InAppNotifications)
            return ApplicationResult.Ok(Array.Empty<object>());
        return ApplicationResult.Ok(await db.CourseLifecycleNotices.AsNoTracking().Where(n => n.RecipientUserId == uid).OrderByDescending(n => n.CreatedAtUtc).Take(100).Select(n => new { Id = "course-lifecycle:" + n.Id, n.CourseId, n.Type, n.Title, n.Body, n.ActorName, n.AvatarUrl, n.CreatedAtUtc, n.ReadAtUtc, ClassName = db.Courses.Where(c => c.Id == n.CourseId).Select(c => c.Title).Single(), StartAtUtc = db.CourseSessions.Where(s => s.CourseId == n.CourseId && s.EndAtUtc > n.CreatedAtUtc).OrderBy(s => s.StartAtUtc).Select(s => (DateTimeOffset? )s.StartAtUtc).FirstOrDefault(), Status = n.ReadAtUtc == null ? "Unread" : "Read" }).ToListAsync(ct));
    }
}
