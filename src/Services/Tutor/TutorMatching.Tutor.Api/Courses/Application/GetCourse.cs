using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseHandlers
{
    // Trả chi tiết khóa học, lịch các buổi, tên gia sư và số đăng ký đang hoạt động.
    public static async Task<ApplicationResult> GetCourse(string id, TutorDbContext db, CancellationToken ct)
    {
        var course = await db.Courses.AsNoTracking().Include(c => c.Sessions).Include(c => c.Enrollments).SingleOrDefaultAsync(c => c.Id == id, ct);
        if (course is null)
            return ApplicationResult.NotFound();
        var instructor = await db.TutorProfiles.Where(t => t.Id == course.TutorId).Select(t => t.DisplayName).SingleAsync(ct);
        return ApplicationResult.Ok(new { course.Id, course.Title, course.TutorId, course.Image, course.Category, course.Description, course.Capacity, course.Status, course.Version, course.CancellationReason, course.CancelledAtUtc, Instructor = instructor, Enrolled = course.Enrollments.Count(e => e.WithdrawnAtUtc == null), course.Sessions });
    }
}
