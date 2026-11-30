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
    // Kiểm tra khả năng đăng ký, sức chứa và xung đột lịch trước khi ghi nhận học sinh tham gia.
    public static async Task<ApplicationResult> EnrollInCourse(string id, ClaimsPrincipal user, TutorDbContext db, CallerContext context, IHttpClientFactory clients, StudentBusyClient busyClient, CancellationToken ct)
    {
        var uid = Guid.Parse(user.FindFirstValue("sub")!);
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var course = await db.Courses.Include(c => c.Enrollments).SingleOrDefaultAsync(c => c.Id == id, ct);
        if (course is null)
            return ApplicationResult.NotFound();
        if (course.Status == "Cancelled")
            return ApplicationResult.Conflict(new { error = "This course has been cancelled." });
        if (course.Enrollments.Any(e => e.StudentUserId == uid && e.WithdrawnAtUtc == null))
            return ApplicationResult.Ok(new { enrolled = true });
        if (course.Status != "Open")
            return ApplicationResult.Conflict(new { error = "Registration is closed." });
        if (course.Enrollments.Count(e => e.WithdrawnAtUtc == null) >= course.Capacity)
            return ApplicationResult.Conflict(new { error = "Course is full." });
        var sessions = await db.CourseSessions.Where(s => s.CourseId == id).ToListAsync(ct);
        if (sessions.Count == 0 || sessions.Any(s => s.StartAtUtc <= DateTimeOffset.UtcNow))
            return ApplicationResult.Conflict(new { error = "Registration is closed because the course has already started." });
        try
        {
            var busy = await busyClient.GetSlotsAsync(sessions.Min(s => s.StartAtUtc), sessions.Max(s => s.EndAtUtc), context.Authorization, ct);
            if (sessions.Any(s => busy.Any(b => s.StartAtUtc < b.EndAtUtc && b.StartAtUtc < s.EndAtUtc)))
                return ApplicationResult.Conflict(new { error = "A session overlaps your personal busy time." });
        }
        catch (HttpRequestException)
        {
            return ApplicationResult.Json(new { error = "Your schedule could not be checked. Please try again." }, statusCode: 503);
        }
        catch (OperationCanceledException)when (!ct.IsCancellationRequested)
        {
            return ApplicationResult.Json(new { error = "Your schedule could not be checked. Please try again." }, statusCode: 503);
        }

        var otherSessions = await db.CourseSessions.Where(s => db.CourseEnrollments.Any(e => e.CourseId == s.CourseId && e.StudentUserId == uid && e.WithdrawnAtUtc == null && db.Courses.Any(c => c.Id == s.CourseId && c.Status != "Cancelled"))).ToListAsync(ct);
        if (sessions.Any(s => otherSessions.Any(o => s.StartAtUtc < o.EndAtUtc && o.StartAtUtc < s.EndAtUtc)))
            return ApplicationResult.Conflict(new { error = "A session overlaps an enrolled course." });
        if (await ConflictsWithBookings(sessions.Select(s => new CourseSessionInput(s.StartAtUtc, s.EndAtUtc)), context, clients, ct))
            return ApplicationResult.Conflict(new { error = "A session overlaps a confirmed booking." });
        var enrollment = course.Enrollments.SingleOrDefault(e => e.StudentUserId == uid);
        if (enrollment is null)
            course.Enrollments.Add(new CourseEnrollment { CourseId = id, StudentUserId = uid, EnrolledAtUtc = DateTimeOffset.UtcNow });
        else
        {
            enrollment.WithdrawnAtUtc = null;
            enrollment.EnrolledAtUtc = DateTimeOffset.UtcNow;
        }

        course.Version++;
        var tutorUid = await db.TutorProfiles.Where(t => t.Id == course.TutorId).Select(t => t.UserId).SingleAsync(ct);
        var studentName = "A student";
        string? avatarUrl = null;
        using (var nameRequest = new HttpRequestMessage(HttpMethod.Get, "/api/v1/students/me"))
        {
            nameRequest.Headers.TryAddWithoutValidation("Authorization", context.Authorization);
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(3));
            try
            {
                using var response = await clients.CreateClient("student").SendAsync(nameRequest, timeout.Token);
                if (response.IsSuccessStatusCode)
                {
                    var profile = await response.Content.ReadFromJsonAsync<EnrollmentStudent>(timeout.Token);
                    if (!string.IsNullOrWhiteSpace(profile?.DisplayName))
                        studentName = profile.DisplayName;
                    avatarUrl = profile?.AvatarUrl;
                }
            }
            catch (HttpRequestException)
            {
            }
            catch (OperationCanceledException)when (!ct.IsCancellationRequested)
            {
            }
        }

        var notice = await db.EnrollmentNotices.SingleOrDefaultAsync(n => n.CourseId == id && n.StudentUserId == uid, ct);
        if (notice is null)
        {
            notice = new EnrollmentNotice
            {
                Id = Guid.NewGuid(),
                CourseId = id,
                StudentUserId = uid,
                TutorUserId = tutorUid
            };
            db.EnrollmentNotices.Add(notice);
        }

        notice.StudentName = studentName.Length > 160 ? studentName[..160] : studentName;
        notice.AvatarUrl = avatarUrl;
        notice.CreatedAtUtc = DateTimeOffset.UtcNow;
        notice.ReadAtUtc = null;
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return ApplicationResult.Ok(new { enrolled = true });
    }
}
