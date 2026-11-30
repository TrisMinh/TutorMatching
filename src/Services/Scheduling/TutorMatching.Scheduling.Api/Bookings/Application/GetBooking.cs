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
    // Lấy chi tiết booking trong phạm vi người tham gia và bổ sung thông tin học sinh.
    public static async Task<ApplicationResult> GetBooking(Guid bookingId, ClaimsPrincipal user, CallerContext context, SchedulingDbContext db, IStudentClient students, CancellationToken ct)
    {
        var uid = GetUserId(user);
        var booking = await db.Bookings.AsNoTracking().SingleOrDefaultAsync(b => b.Id == bookingId && (b.StudentUserId == uid || b.TutorUserId == uid), ct);
        if (booking is null)
            return ApplicationResult.NotFound();
        string? studentName = null;
        string? studentAvatarUrl = null;
        try
        {
            var student = await students.GetByUserIdAsync(booking.StudentUserId, context.Authorization, ct);
            studentName = student?.DisplayName;
            studentAvatarUrl = student?.AvatarUrl;
        }
        catch (HttpRequestException)
        { /* Booking remains readable if profile dependency is down. */
        }

        return ApplicationResult.Ok(new { Booking = ToResponse(booking), StudentName = studentName, StudentAvatarUrl = studentAvatarUrl });
    }
}
