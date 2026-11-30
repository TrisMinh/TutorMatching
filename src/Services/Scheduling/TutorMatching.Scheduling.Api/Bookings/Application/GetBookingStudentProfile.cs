using TutorMatching.Scheduling.Api.Bookings.Application.Ports;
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
    // Cho gia sư của booking xem hồ sơ học sinh liên quan.
    public static async Task<ApplicationResult> GetBookingStudentProfile(Guid bookingId, ClaimsPrincipal user, CallerContext context, SchedulingDbContext db, IStudentClient students, CancellationToken ct)
    {
        var uid = GetUserId(user);
        var booking = await db.Bookings.AsNoTracking().SingleOrDefaultAsync(b => b.Id == bookingId && b.TutorUserId == uid, ct);
        if (booking is null)
            return ApplicationResult.NotFound();
        try
        {
            var student = await students.GetByUserIdAsync(booking.StudentUserId, context.Authorization, ct);
            if (student is null)
                return ApplicationResult.Problem(statusCode: 503, title: "Student profile is temporarily unavailable.");
            return ApplicationResult.Ok(new { student.Id, student.DisplayName, student.AvatarUrl, student.EducationLevel, student.LearningGoal, student.Timezone });
        }
        catch (HttpRequestException)
        {
            return ApplicationResult.Problem(statusCode: 503, title: "Student profile is temporarily unavailable.");
        }
    }
}
