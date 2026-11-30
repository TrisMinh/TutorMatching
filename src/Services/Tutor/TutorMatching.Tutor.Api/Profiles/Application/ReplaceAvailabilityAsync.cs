using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.Tutor.Api.Profiles.Domain;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Profiles.Application;
public static partial class TutorHandlers
{
    // Thay lịch rảnh của gia sư sau khi kiểm tra các khoảng thời gian.
    public static async Task<ApplicationResult> ReplaceAvailabilityAsync(IReadOnlyCollection<AvailabilityRequest> request, ClaimsPrincipal principal, TutorDbContext dbContext, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        var ordered = request.OrderBy(window => window.StartAtUtc).ToArray();
        if (ordered.Any(window => window.EndAtUtc <= window.StartAtUtc || window.StartAtUtc.Offset != TimeSpan.Zero || window.EndAtUtc.Offset != TimeSpan.Zero || window.StartAtUtc.Minute % 30 != 0 || window.EndAtUtc.Minute % 30 != 0 || window.StartAtUtc.Second != 0 || window.EndAtUtc.Second != 0 || window.StartAtUtc.Millisecond != 0 || window.EndAtUtc.Millisecond != 0) || ordered.Skip(1).Where((window, index) => window.StartAtUtc < ordered[index].EndAtUtc).Any())
            return ApplicationResult.BadRequest(new { error = "Availability windows must be valid UTC intervals without overlaps." });
        var userId = GetUserId(principal);
        var profile = await dbContext.TutorProfiles.Include(candidate => candidate.AvailabilityWindows).SingleOrDefaultAsync(candidate => candidate.UserId == userId, cancellationToken);
        if (profile is null)
        {
            return ApplicationResult.NotFound();
        }

        profile.ReplaceAvailability(request.Select(item => AvailabilityWindow.Create(profile.Id, item.StartAtUtc, item.EndAtUtc, timeProvider.GetUtcNow())));
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApplicationResult.NoContent();
    }
}
