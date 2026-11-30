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
    // Liệt kê booking liên quan đến tài khoản đang đăng nhập, không trả lịch của người khác.
    public static async Task<ApplicationResult> ListAsync(ClaimsPrincipal principal, SchedulingDbContext dbContext, CancellationToken cancellationToken)
    {
        var userId = GetUserId(principal);
        var bookings = await dbContext.Bookings.AsNoTracking().Where(booking => booking.StudentUserId == userId || booking.TutorUserId == userId).OrderBy(booking => booking.StartAtUtc).Select(booking => ToResponse(booking)).ToListAsync(cancellationToken);
        return ApplicationResult.Ok(bookings);
    }
}
