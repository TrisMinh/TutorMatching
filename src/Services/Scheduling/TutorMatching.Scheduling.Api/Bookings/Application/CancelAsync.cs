using TutorMatching.Scheduling.Api.Bookings.Domain;
using TutorMatching.Scheduling.Api.Bookings.Infrastructure.Messaging;
using TutorMatching.Scheduling.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using System.Diagnostics;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Scheduling.Api.Bookings.Application;
public static partial class BookingHandlers
{
    // Kiểm tra người tham gia và hạn hủy, cập nhật booking và ghi sự kiện hủy vào outbox.
    public static async Task<ApplicationResult> CancelAsync(Guid bookingId, string reasonCode, ClaimsPrincipal principal, CallerContext httpContext, SchedulingDbContext dbContext, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        var booking = await dbContext.Bookings.SingleOrDefaultAsync(candidate => candidate.Id == bookingId, cancellationToken);
        if (booking is null)
        {
            return ApplicationResult.NotFound();
        }

        var actor = GetUserId(principal);
        if (actor != booking.StudentUserId && actor != booking.TutorUserId)
            return ApplicationResult.Forbid();
        if (string.IsNullOrWhiteSpace(reasonCode) || reasonCode.Length > 300)
            return ApplicationResult.BadRequest(new { error = "A cancellation reason of 1–300 characters is required." });
        if (booking.Status == BookingStatus.Confirmed && booking.StartAtUtc <= timeProvider.GetUtcNow())
            return ApplicationResult.Conflict(new { error = "A lesson that has already started cannot be cancelled." });
        if (booking.Status == BookingStatus.Confirmed && actor == booking.StudentUserId && timeProvider.GetUtcNow() > booking.CancellationDeadlineUtc)
            return ApplicationResult.Conflict(new { error = $"Cancellation requires at least {booking.CancellationNoticeHours} hours' notice. This booking's cancellation window has closed." });
        try
        {
            if (booking.Cancel(actor, reasonCode, timeProvider.GetUtcNow()))
            {
                dbContext.OutboxMessages.Add(OutboxMessage.BookingCancelled(booking, GetCorrelationId(httpContext), Activity.Current?.Id, timeProvider.GetUtcNow()));
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return ApplicationResult.NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return ApplicationResult.Forbid();
        }
    }
}
