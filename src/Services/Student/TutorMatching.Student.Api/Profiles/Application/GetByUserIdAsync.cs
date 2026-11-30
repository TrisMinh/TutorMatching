using TutorMatching.Student.Api.Infrastructure.Persistence;
using TutorMatching.Student.Api.Profiles.Domain;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Student.Api.Profiles.Application;
public static partial class StudentHandlers
{
    // Tra hồ sơ theo UserId trong phạm vi quyền mà API đã kiểm tra.
    public static async Task<ApplicationResult> GetByUserIdAsync(Guid userId, StudentDbContext dbContext, StudentProfileBootstrap bootstrap, CancellationToken cancellationToken)
    {
        await bootstrap.EnsureAsync(userId, cancellationToken);
        var profile = await dbContext.StudentProfiles.AsNoTracking().Where(candidate => candidate.UserId == userId && candidate.Status == StudentStatus.Active).Select(candidate => new { candidate.Id, candidate.UserId, candidate.DisplayName, candidate.Timezone, candidate.AvatarUrl, EducationLevel = candidate.EducationLevel.ToString(), candidate.LearningGoal }).SingleOrDefaultAsync(cancellationToken);
        return profile is null ? ApplicationResult.NotFound() : ApplicationResult.Ok(profile);
    }
}
