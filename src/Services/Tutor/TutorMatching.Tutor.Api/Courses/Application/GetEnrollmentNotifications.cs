using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseHandlers
{
    // Lấy các thông báo đăng ký khóa học dành cho gia sư hiện tại.
    public static async Task<ApplicationResult> GetEnrollmentNotifications(ClaimsPrincipal user, TutorDbContext db, AccountDirectoryClient directory, CancellationToken ct)
    {
        var uid = Guid.Parse(user.FindFirstValue("sub")!);
        var settings = await directory.GetAsync(uid, ct);
        if (settings is null || !settings.Settings.InAppNotifications || !settings.Settings.EnrollmentAlerts)
            return ApplicationResult.Ok(Array.Empty<object>());
        return ApplicationResult.Ok(await db.EnrollmentNotices.AsNoTracking().Where(n => n.TutorUserId == uid).OrderByDescending(n => n.CreatedAtUtc).Take(100).Select(n => new { Id = "enrollment:" + n.Id, Type = "CourseEnrolled", Title = "New student enrolled", n.CourseId, n.StudentName, ActorName = n.StudentName, n.AvatarUrl, ClassName = db.Courses.Where(c => c.Id == n.CourseId).Select(c => c.Title).First(), StartAtUtc = db.CourseSessions.Where(s => s.CourseId == n.CourseId).OrderBy(s => s.StartAtUtc).Select(s => (DateTimeOffset? )s.StartAtUtc).FirstOrDefault(), Body = n.StudentName + " enrolled in " + db.Courses.Where(c => c.Id == n.CourseId).Select(c => c.Title).First() + ".", Status = n.ReadAtUtc == null ? "Unread" : "Read", n.CreatedAtUtc, n.ReadAtUtc }).ToListAsync(ct));
    }
}
