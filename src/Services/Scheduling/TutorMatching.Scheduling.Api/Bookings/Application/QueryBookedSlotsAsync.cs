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
    // Trả các khoảng booking đã xác nhận để Gateway/Tutor kiểm tra giờ bị chiếm dụng.
    public static async Task<ApplicationResult> QueryBookedSlotsAsync(SlotQueryRequest request, ClaimsPrincipal user, SchedulingDbContext dbContext, CancellationToken cancellationToken)
    {
        if (request.ToUtc <= request.FromUtc || request.TutorIds.Count > 100 || request.ToUtc - request.FromUtc > TimeSpan.FromDays(7))
        {
            return ApplicationResult.BadRequest(new { error = "At most 100 tutors and a 7-day range are allowed." });
        }

        var rows = await dbContext.Bookings.AsNoTracking().Where(booking => request.TutorIds.Contains(booking.TutorId) && booking.Status == BookingStatus.Confirmed && booking.StartAtUtc < request.ToUtc && request.FromUtc < booking.EndAtUtc).Select(booking => new { booking.TutorId, booking.StartAtUtc, booking.EndAtUtc }).ToListAsync(cancellationToken);
        var userId = GetUserId(user);
        var studentSlots = await dbContext.Bookings.AsNoTracking().Where(b => b.StudentUserId == userId && b.Status == BookingStatus.Confirmed && b.StartAtUtc < request.ToUtc && request.FromUtc < b.EndAtUtc).Select(b => new { b.StartAtUtc, b.EndAtUtc }).ToListAsync(cancellationToken);
        return ApplicationResult.Ok(new { bookedSlots = rows, studentSlots });
    }
}
