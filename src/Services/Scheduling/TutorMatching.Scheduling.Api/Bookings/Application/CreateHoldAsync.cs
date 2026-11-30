using TutorMatching.Scheduling.Api.Bookings.Application.Ports;
using TutorMatching.Scheduling.Api.Bookings.Domain;
using TutorMatching.Scheduling.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Scheduling.Api.Bookings.Application;
public static partial class BookingHandlers
{
    // Kiểm tra hồ sơ, giờ rảnh, lịch bận và booking đã có trước khi tạo giữ chỗ tạm thời trong Redis.
    public static async Task<ApplicationResult> CreateHoldAsync(CreateHoldRequest request, ClaimsPrincipal principal, CallerContext httpContext, SchedulingDbContext dbContext, IBookingHoldStore holdStore, ITutorClient tutorClient, StudentBusyClient busyClient, IStudentClient studentClient, AccountDirectoryClient directory, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        var studentUserId = GetUserId(principal);
        if (request.StartAtUtc.Offset != TimeSpan.Zero || request.StartAtUtc.Minute % 30 != 0 || request.StartAtUtc.Second != 0 || request.StartAtUtc.Ticks % TimeSpan.TicksPerSecond != 0 || request.StartAtUtc.Year >= 9999)
            return ApplicationResult.BadRequest(new { error = "Start must use UTC and a whole 00 or 30 minute boundary." });
        var slot = TimeSlot.Create(request.StartAtUtc, request.StartAtUtc.AddHours(1));
        var now = timeProvider.GetUtcNow();
        if (slot.StartAtUtc <= now || slot.StartAtUtc > now.AddDays(90))
        {
            return ApplicationResult.ValidationProblem(new Dictionary<string, string[]> { ["startAtUtc"] = ["Start must be in the future and within 90 days."], });
        }

        var authorization = httpContext.Authorization;
        var busyCheck = await CheckBusyAsync(busyClient, slot.StartAtUtc, slot.EndAtUtc, authorization, cancellationToken);
        if (busyCheck is not null)
            return busyCheck;
        var student = await studentClient.GetByUserIdAsync(studentUserId, authorization, cancellationToken);
        var tutor = await tutorClient.ValidateAvailabilityAsync(request.TutorId, request.SubjectId, request.StartAtUtc, authorization, cancellationToken);
        if (student is null)
            return ApplicationResult.Json(new { code = "student_profile_required", error = "Complete your student profile before booking a lesson." }, statusCode: 422);
        if (tutor is null)
        {
            return ApplicationResult.Problem(title: "A required profile service is unavailable or the profile does not exist.", type: "https://tutormatching.local/problems/dependency-unavailable", statusCode: 503);
        }

        if (!tutor.Valid)
        {
            return ApplicationResult.Json(new { error = "Tutor is not available for this subject and slot." }, statusCode: 422);
        }

        var confirmedOverlap = await dbContext.Bookings.AsNoTracking().AnyAsync(booking => booking.Status == BookingStatus.Confirmed && (booking.TutorId == request.TutorId || booking.StudentId == student.Id) && booking.StartAtUtc < slot.EndAtUtc && slot.StartAtUtc < booking.EndAtUtc, cancellationToken);
        if (confirmedOverlap)
        {
            return ApplicationResult.Conflict(new { error = "Slot conflicts with a confirmed booking." });
        }

        var tutorAccount = await directory.GetAsync(tutor.TutorUserId, cancellationToken);
        if (tutorAccount is null || !tutorAccount.Active)
            return ApplicationResult.Conflict(new { error = "Tutor account is unavailable." });
        var result = await holdStore.TryCreateAsync(student.Id, student.UserId, tutor.TutorId, tutor.TutorUserId, request.SubjectId, slot.StartAtUtc, cancellationToken, tutorAccount.Settings.CancellationNoticeHours);
        if (!result.Created || result.Hold is null)
        {
            return ApplicationResult.Conflict(new { error = "Slot is temporarily held by another request." });
        }

        return ApplicationResult.Created($"/api/v1/bookings/holds/{result.Hold.HoldId}", new { result.Hold.HoldId, holdToken = result.HoldToken, result.Hold.ExpiresAtUtc, result.Hold.CancellationNoticeHours, cancellationDeadlineUtc = result.Hold.StartAtUtc.AddHours(-result.Hold.CancellationNoticeHours), });
    }
}
