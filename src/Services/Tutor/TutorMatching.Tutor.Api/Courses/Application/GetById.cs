using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseHandlers
{
    // Tra một buổi học và xác định người nhận còn là gia sư/học sinh tham gia để quyết định nhắc lịch.
    public static async Task<ApplicationResult> GetById(Guid id, Guid recipient, TutorDbContext db, CancellationToken ct)
    {
        var session = await db.CourseSessions.Where(s => s.Id == id).Select(s => new { s.CourseId, s.StartAtUtc, s.EndAtUtc, Title = db.Courses.Where(c => c.Id == s.CourseId).Select(c => c.Title).Single(), Teacher = db.Courses.Any(c => c.Id == s.CourseId && c.Status != "Cancelled" && db.TutorProfiles.Any(t => t.Id == c.TutorId && t.UserId == recipient)), Enrolled = db.CourseEnrollments.Any(e => e.CourseId == s.CourseId && e.StudentUserId == recipient && e.WithdrawnAtUtc == null && db.Courses.Any(c => c.Id == s.CourseId && c.Status != "Cancelled")) }).SingleOrDefaultAsync(ct);
        return session is null ? ApplicationResult.NotFound() : ApplicationResult.Ok(new { session.Title, session.StartAtUtc, session.EndAtUtc, active = session.Teacher || session.Enrolled, session.CourseId });
    }
}
