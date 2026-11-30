using TutorMatching.Tutor.Api.Courses.Domain;
using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Security;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Courses.Application;
public static partial class CourseLifecycleHandlers
{
    // Rút đăng ký theo điều kiện thời gian của khóa học, giữ lịch sử đăng ký đã rút.
    public static async Task<ApplicationResult> Withdraw(string id, ClaimsPrincipal user, TutorDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var uid = Guid.Parse(user.FindFirstValue("sub")!);
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var course = await db.Courses.Include(c => c.Sessions).SingleOrDefaultAsync(c => c.Id == id, ct);
        if (course is null)
            return ApplicationResult.NotFound();
        var enrollment = await db.CourseEnrollments.SingleOrDefaultAsync(e => e.CourseId == id && e.StudentUserId == uid, ct);
        if (enrollment is null || enrollment.WithdrawnAtUtc is not null || course.Status == "Cancelled")
            return ApplicationResult.NoContent();
        var now = clock.GetUtcNow();
        if (course.Sessions.Any(s => s.StartAtUtc <= now))
            return ApplicationResult.Conflict(new { error = "You can withdraw only before the first session starts. Contact your tutor for help." });
        enrollment.WithdrawnAtUtc = now;
        var tutor = await db.TutorProfiles.SingleAsync(t => t.Id == course.TutorId, ct);
        var prior = await db.EnrollmentNotices.AsNoTracking().SingleOrDefaultAsync(n => n.CourseId == id && n.StudentUserId == uid, ct);
        db.CourseLifecycleNotices.Add(new CourseLifecycleNotice { Id = Guid.NewGuid(), CourseId = id, RecipientUserId = tutor.UserId, Type = "CourseWithdrawn", Title = "Student withdrew from course", Body = "A place is available again.", ActorName = prior?.StudentName ?? "Student", AvatarUrl = prior?.AvatarUrl, CreatedAtUtc = now });
        course.Version++;
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return ApplicationResult.NoContent();
    }
}
