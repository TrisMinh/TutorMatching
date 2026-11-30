using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.Tutor.Api.Profiles.Domain;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Profiles.Application;
public static partial class TutorHandlers
{
    // Kiểm tra gia sư có dạy môn này và có thể nhận buổi học tại thời điểm yêu cầu hay không.
    public static async Task<ApplicationResult> ValidateAvailabilityAsync(Guid id, Guid subjectId, DateTimeOffset startAtUtc, ClaimsPrincipal principal, TutorDbContext dbContext, CancellationToken cancellationToken)
    {
        var endAtUtc = startAtUtc.AddHours(1);
        var tutor = await dbContext.TutorProfiles.AsNoTracking().Where(profile => profile.Id == id).Select(profile => new { profile.Id, profile.UserId, valid = profile.Status == TutorStatus.Active && !dbContext.CourseSessions.Any(session => session.StartAtUtc < endAtUtc && startAtUtc < session.EndAtUtc && (dbContext.Courses.Any(course => course.Id == session.CourseId && course.TutorId == id && course.Status != "Cancelled") || dbContext.CourseEnrollments.Any(enrollment => enrollment.CourseId == session.CourseId && enrollment.StudentUserId == GetUserId(principal) && enrollment.WithdrawnAtUtc == null && dbContext.Courses.Any(c => c.Id == session.CourseId && c.Status != "Cancelled")))) && profile.Subjects.Any(subject => subject.SubjectId == subjectId) && profile.AvailabilityWindows.Any(window => window.StartAtUtc <= startAtUtc && window.EndAtUtc >= endAtUtc), }).SingleOrDefaultAsync(cancellationToken);
        return tutor is null ? ApplicationResult.NotFound() : ApplicationResult.Ok(new { tutorId = tutor.Id, tutorUserId = tutor.UserId, subjectId, startAtUtc, endAtUtc, tutor.valid });
    }
}
