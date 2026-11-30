using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseHandlers
{
    // Lấy buổi học sắp diễn ra và người nhận liên quan cho worker đồng bộ nhắc lịch.
    public static async Task<ApplicationResult> List(DateTimeOffset from, DateTimeOffset to, TutorDbContext db, CancellationToken ct)
    {
        if (to <= from || to - from > TimeSpan.FromHours(2))
            return ApplicationResult.BadRequest();
        var rows = await db.CourseSessions.AsNoTracking().Where(s => s.StartAtUtc > from && s.StartAtUtc <= to && db.Courses.Any(c => c.Id == s.CourseId && c.Status != "Cancelled")).OrderBy(s => s.StartAtUtc).Take(1000).Select(s => new { s.Id, s.CourseId, s.StartAtUtc }).ToListAsync(ct);
        var ids = rows.Select(s => s.CourseId).Distinct().ToArray();
        var recipients = await db.CourseEnrollments.Where(e => ids.Contains(e.CourseId) && e.WithdrawnAtUtc == null).Select(e => new { e.CourseId, UserId = e.StudentUserId }).ToListAsync(ct);
        var teachers = await db.Courses.Where(c => ids.Contains(c.Id)).Select(c => new { CourseId = c.Id, UserId = db.TutorProfiles.Where(t => t.Id == c.TutorId).Select(t => t.UserId).Single() }).ToListAsync(ct);
        return ApplicationResult.Ok(rows.SelectMany(s => recipients.Concat(teachers).Where(r => r.CourseId == s.CourseId).Select(r => new { SessionId = s.Id, r.UserId, s.StartAtUtc })));
    }
}
