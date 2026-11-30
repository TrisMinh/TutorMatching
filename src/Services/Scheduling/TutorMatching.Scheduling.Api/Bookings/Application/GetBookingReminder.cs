using TutorMatching.Scheduling.Api.Bookings.Domain;
using TutorMatching.Scheduling.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Scheduling.Api.Bookings.Application;
public static partial class BookingHandlers
{
    // Trả thông tin booking cho luồng nhắc lịch nội bộ.
    public static async Task<ApplicationResult> GetBookingReminder(Guid id, SchedulingDbContext db, CancellationToken ct)
    {
        var b = await db.Bookings.AsNoTracking().SingleOrDefaultAsync(b => b.Id == id, ct);
        return b is null ? ApplicationResult.NotFound() : ApplicationResult.Ok(new { title = "Private tutoring lesson", b.StartAtUtc, b.EndAtUtc, active = b.Status == BookingStatus.Confirmed, studentUserId = b.StudentUserId, tutorUserId = b.TutorUserId });
    }
}
