using TutorMatching.Student.Api.Infrastructure.Persistence;
using TutorMatching.Student.Api.Profiles.Domain;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Student.Api.Profiles.Application;
public static partial class StudentHandlers
{
    // Thay danh sách môn quan tâm của học sinh sau khi kiểm tra dữ liệu đầu vào.
    public static async Task<ApplicationResult> ReplaceInterestsAsync(IReadOnlyCollection<SubjectInterestRequest> request, ClaimsPrincipal principal, StudentDbContext dbContext, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        var userId = GetUserId(principal);
        var profile = await dbContext.StudentProfiles.Include(candidate => candidate.Interests).SingleOrDefaultAsync(candidate => candidate.UserId == userId, cancellationToken);
        if (profile is null)
        {
            return ApplicationResult.NotFound();
        }

        profile.ReplaceInterests(request.Select(item => SubjectInterest.Create(profile.Id, item.SubjectId, item.Priority, timeProvider.GetUtcNow())));
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApplicationResult.NoContent();
    }
}
