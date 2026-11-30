using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseHandlers
{
    // Lấy các khóa học liên quan đến người gọi theo vai trò học sinh hoặc gia sư.
    public static async Task<ApplicationResult> GetMine(ClaimsPrincipal user, TutorDbContext db, CancellationToken ct)
    {
        var uid = Guid.Parse(user.FindFirstValue("sub")!);
        var courses = db.Courses.AsNoTracking().Where(c => user.IsInRole("Tutor") ? db.TutorProfiles.Any(t => t.Id == c.TutorId && t.UserId == uid) : c.Enrollments.Any(e => e.StudentUserId == uid && e.WithdrawnAtUtc == null));
        return ApplicationResult.Ok(await courses.Select(c => new { c.Id, c.Title, c.TutorId, c.Image, c.Category, c.Description, c.Capacity, c.Status, c.Version, c.CancellationReason, c.CancelledAtUtc, Instructor = db.TutorProfiles.Where(t => t.Id == c.TutorId).Select(t => t.DisplayName).First(), Enrolled = c.Enrollments.Count(e => e.WithdrawnAtUtc == null), IsEnrolled = c.Enrollments.Any(e => e.StudentUserId == uid && e.WithdrawnAtUtc == null), Sessions = c.Sessions.OrderBy(s => s.StartAtUtc).Select(s => new { s.Id, s.StartAtUtc, s.EndAtUtc }) }).ToListAsync(ct));
    }
}
