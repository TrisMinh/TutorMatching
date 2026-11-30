using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseHandlers
{
    // Trả các khoảng giờ khóa học chiếm dụng để phối hợp tìm giờ trống và kiểm tra lịch.
    public static async Task<ApplicationResult> QueryCourseSlots(CourseSlotQuery request, ClaimsPrincipal user, TutorDbContext db, CancellationToken ct)
    {
        if (request.ToUtc <= request.FromUtc || request.ToUtc - request.FromUtc > TimeSpan.FromDays(7) || request.TutorIds.Count > 100)
            return ApplicationResult.BadRequest();
        var userId = Guid.TryParse(user.FindFirstValue("sub"), out var parsed)
            ? parsed : throw new InvalidOperationException("Authenticated token does not contain a valid subject.");
        var sessions = db.CourseSessions.AsNoTracking().Where(s => s.StartAtUtc < request.ToUtc && request.FromUtc < s.EndAtUtc);
        var bookedSlots = await (
            from s in sessions
            join c in db.Courses on s.CourseId equals c.Id
            where c.Status != "Cancelled" && request.TutorIds.Contains(c.TutorId)select new
            {
                c.TutorId,
                s.StartAtUtc,
                s.EndAtUtc
            }

        ).ToListAsync(ct);
        var studentSlots = await sessions.Where(s => db.Courses.Any(c => c.Id == s.CourseId && c.Status != "Cancelled") && db.CourseEnrollments.Any(e => e.CourseId == s.CourseId && e.StudentUserId == userId && e.WithdrawnAtUtc == null)).Select(s => new { s.StartAtUtc, s.EndAtUtc }).ToListAsync(ct);
        return ApplicationResult.Ok(new { bookedSlots, studentSlots });
    }
}
