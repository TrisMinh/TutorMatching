using TutorMatching.Tutor.Api.Courses.Domain;
using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseHandlers
{
    // Kiểm tra quyền sở hữu, dữ liệu buổi học và xung đột lịch trước khi lưu khóa học.
    public static async Task<ApplicationResult> SaveCourse(string id, CourseInput input, ClaimsPrincipal user, TutorDbContext db, CallerContext context, IHttpClientFactory clients, CancellationToken ct)
    {
        var validationError = ValidateInput(id, input, DateTimeOffset.UtcNow);
        if (validationError is not null)
            return ApplicationResult.BadRequest(new { error = validationError });
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var uid = Guid.Parse(user.FindFirstValue("sub")!);
        var tutor = await db.TutorProfiles.SingleOrDefaultAsync(t => t.UserId == uid, ct);
        if (tutor is null)
            return ApplicationResult.NotFound();
        var ordered = input.Sessions.OrderBy(s => s.StartAtUtc).ToArray();
        if (ordered.Skip(1).Where((s, i) => s.StartAtUtc < ordered[i].EndAtUtc).Any())
            return ApplicationResult.BadRequest(new { error = "Sessions overlap." });
        var course = await db.Courses.Include(c => c.Sessions).Include(c => c.Enrollments).SingleOrDefaultAsync(c => c.Id == id, ct);
        if (course is not null && course.TutorId != tutor.Id)
            return ApplicationResult.Forbid();
        if (course is not null && input.Version != course.Version)
            return ApplicationResult.Conflict(new { error = "This course changed. Reload it before saving your edits." });
        if (course is not null && course.Status == "Cancelled")
            return ApplicationResult.Conflict(new { error = "A cancelled course cannot be edited." });
        if (course is not null && course.Sessions.Any(s => s.StartAtUtc <= DateTimeOffset.UtcNow))
            return ApplicationResult.Conflict(new { error = "A started course cannot be edited." });
        if (course is not null && course.Enrollments.Count(e => e.WithdrawnAtUtc == null) > input.Capacity)
            return ApplicationResult.Conflict();
        var teacherSessions = await db.CourseSessions.Where(s => s.CourseId != id && db.Courses.Any(c => c.Id == s.CourseId && c.TutorId == tutor.Id && c.Status != "Cancelled")).ToListAsync(ct);
        if (ordered.Any(s => teacherSessions.Any(o => s.StartAtUtc < o.EndAtUtc && o.StartAtUtc < s.EndAtUtc)))
            return ApplicationResult.Conflict(new { error = "Instructor already teaches at this time." });
        if (course is not null && course.Enrollments.Any(e => e.WithdrawnAtUtc == null) && !course.Sessions.OrderBy(s => s.StartAtUtc).Select(s => (s.StartAtUtc, s.EndAtUtc)).SequenceEqual(ordered.Select(s => (s.StartAtUtc, s.EndAtUtc))))
            return ApplicationResult.Conflict(new { error = "An enrolled course cannot be rescheduled without resolving existing enrollments." });
        if (await ConflictsWithBookings(ordered, context, clients, ct))
            return ApplicationResult.Conflict(new { error = "Session overlaps a confirmed booking." });
        var isNew = course is null;
        if (course is null)
        {
            course = new Course
            {
                Id = id,
                TutorId = tutor.Id
            };
            db.Courses.Add(course);
        }

        course.Title = input.Title.Trim();
        course.Image = input.Image;
        course.Description = input.Description;
        course.Category = input.Category;
        course.Capacity = input.Capacity;
        course.Version = isNew ? 1 : course.Version + 1;
        if (!course.Sessions.OrderBy(s => s.StartAtUtc).Select(s => (s.StartAtUtc, s.EndAtUtc)).SequenceEqual(ordered.Select(s => (s.StartAtUtc, s.EndAtUtc))))
        {
            db.CourseSessions.RemoveRange(course.Sessions);
            course.Sessions = ordered.Select(s => new CourseSession { Id = Guid.NewGuid(), CourseId = id, StartAtUtc = s.StartAtUtc, EndAtUtc = s.EndAtUtc }).ToList();
            db.CourseSessions.AddRange(course.Sessions);
        }

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return ApplicationResult.Ok(new { course.Id });
    }
}
