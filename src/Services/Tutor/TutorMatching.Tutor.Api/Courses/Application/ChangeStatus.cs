using TutorMatching.Tutor.Api.Courses.Domain;
using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Security;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseLifecycleHandlers
{
    // Đổi trạng thái khóa học, kiểm tra quyền/phiên bản và tạo thông báo vòng đời khi cần.
    public static async Task<ApplicationResult> ChangeStatus(string id, CourseStatusInput input, ClaimsPrincipal user, TutorDbContext db, TimeProvider clock, CancellationToken ct)
    {
        if (input.Status is not ("Open" or "Closed" or "Cancelled"))
            return ApplicationResult.BadRequest(new { error = "Choose Open, Closed or Cancelled." });
        var uid = Guid.Parse(user.FindFirstValue("sub")!);
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var course = await db.Courses.Include(c => c.Sessions).Include(c => c.Enrollments).SingleOrDefaultAsync(c => c.Id == id, ct);
        if (course is null)
            return ApplicationResult.NotFound();
        var tutor = await db.TutorProfiles.SingleOrDefaultAsync(t => t.Id == course.TutorId && t.UserId == uid, ct);
        if (tutor is null)
            return ApplicationResult.Forbid();
        if (course.Status == input.Status)
            return ApplicationResult.Ok(new { course.Status, course.Version });
        if (course.Version != input.Version)
            return ApplicationResult.Conflict(new { error = "Course changed. Reload before updating." });
        if (course.Status == "Cancelled")
            return ApplicationResult.Conflict(new { error = "A cancelled course cannot be reopened." });
        var now = clock.GetUtcNow();
        if (!course.Sessions.Any(s => s.EndAtUtc > now))
            return ApplicationResult.Conflict(new { error = "A completed course cannot be changed." });
        if (input.Status != "Cancelled" && course.Sessions.Any(s => s.StartAtUtc <= now))
            return ApplicationResult.Conflict(new { error = "Registration cannot be reopened or changed after the course starts." });
        if (input.Status == "Cancelled" && (string.IsNullOrWhiteSpace(input.Reason) || input.Reason.Trim().Length > 300))
            return ApplicationResult.BadRequest(new { error = "Give a cancellation reason of 1–300 characters." });
        course.Status = input.Status;
        course.Version++;
        if (input.Status == "Cancelled")
        {
            course.CancellationReason = input.Reason!.Trim();
            course.CancelledAtUtc = now;
            foreach (var recipient in course.Enrollments.Where(e => e.WithdrawnAtUtc == null).Select(e => e.StudentUserId))
                db.CourseLifecycleNotices.Add(new CourseLifecycleNotice { Id = Guid.NewGuid(), CourseId = id, RecipientUserId = recipient, Type = "CourseCancelled", Title = "Course cancelled", Body = course.CancellationReason, ActorName = tutor.DisplayName, AvatarUrl = tutor.AvatarUrl, CreatedAtUtc = now });
        }

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return ApplicationResult.Ok(new { course.Status, course.Version });
    }
}
