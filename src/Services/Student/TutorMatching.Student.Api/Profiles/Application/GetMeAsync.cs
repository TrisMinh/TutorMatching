using TutorMatching.Student.Api.Infrastructure.Persistence;
using TutorMatching.Student.Api.Profiles.Domain;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Student.Api.Profiles.Application;
public static partial class StudentHandlers
{
    // Đọc hồ sơ của học sinh đang đăng nhập; hỗ trợ tạo hồ sơ ban đầu từ tài khoản khi cần.
    public static async Task<ApplicationResult> GetMeAsync(ClaimsPrincipal principal, StudentDbContext dbContext, StudentProfileBootstrap bootstrap, CancellationToken cancellationToken)
    {
        var userId = GetUserId(principal);
        await bootstrap.EnsureAsync(userId, cancellationToken);
        var profile = await dbContext.StudentProfiles.AsNoTracking().Where(candidate => candidate.UserId == userId).Select(candidate => new { candidate.Id, candidate.UserId, candidate.DisplayName, candidate.AvatarUrl, candidate.EducationLevel, candidate.LearningGoal, candidate.Timezone, candidate.Status, candidate.Version, interests = candidate.Interests.Select(interest => new { interest.SubjectId, interest.Priority }), }).SingleOrDefaultAsync(cancellationToken);
        return profile is null ? ApplicationResult.NotFound() : ApplicationResult.Ok(profile);
    }
}
