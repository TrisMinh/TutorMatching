using TutorMatching.Scheduling.Api.Bookings.Application.Ports;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Npgsql;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Scheduling.Api.Bookings.Application;
public static partial class BookingHandlers
{
    // Chỉ giải phóng hold khi người gọi và token khớp với thông tin giữ chỗ.
    public static async Task<ApplicationResult> ReleaseHoldAsync(Guid holdId, string holdToken, ClaimsPrincipal principal, IBookingHoldStore holdStore, CancellationToken cancellationToken)
    {
        var hold = await ValidOwnedHoldAsync(holdId, holdToken, GetUserId(principal), holdStore, cancellationToken);
        if (hold is null)
        {
            return ApplicationResult.NotFound();
        }

        await holdStore.ReleaseAsync(hold, cancellationToken);
        return ApplicationResult.NoContent();
    }
}
