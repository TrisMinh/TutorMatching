using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseHandlers
{
    // Liệt kê khóa học còn buổi học trong tương lai, chưa hủy và không thuộc gia sư ẩn hồ sơ.
    public static async Task<ApplicationResult> ListCourses(TutorDbContext db, AccountDirectoryClient directory, CancellationToken ct)
    {
        var hidden = await directory.HiddenTutorsAsync(ct);
        var now = DateTimeOffset.UtcNow;
        return ApplicationResult.Ok(await db.Courses.AsNoTracking().Where(c => c.Status != "Cancelled" && c.Sessions.Any(s => s.EndAtUtc > now) && db.TutorProfiles.Any(t => t.Id == c.TutorId && !hidden.Contains(t.UserId))).Select(c => new { c.Id, c.Title, c.TutorId, c.Image, c.Category, c.Description, c.Capacity, c.Status, c.Version, c.CancellationReason, c.CancelledAtUtc, Instructor = db.TutorProfiles.Where(t => t.Id == c.TutorId).Select(t => t.DisplayName).First(), Enrolled = c.Enrollments.Count(e => e.WithdrawnAtUtc == null), Sessions = c.Sessions.OrderBy(s => s.StartAtUtc).Select(s => new { s.Id, s.StartAtUtc, s.EndAtUtc }) }).ToListAsync(ct));
    }
}
