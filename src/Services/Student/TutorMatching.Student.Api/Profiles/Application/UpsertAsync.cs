using TutorMatching.Student.Api.Infrastructure.Persistence;
using TutorMatching.Student.Api.Profiles.Domain;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Student.Api.Profiles.Application;
public static partial class StudentHandlers
{
    // Kiểm tra dữ liệu rồi tạo mới hoặc cập nhật hồ sơ học sinh của người đang đăng nhập.
    public static async Task<ApplicationResult> UpsertAsync(StudentProfileRequest request, ClaimsPrincipal principal, StudentDbContext dbContext, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        if (request.AvatarUrl?.Length > 2000000)
            return ApplicationResult.BadRequest(new { error = "Avatar image is too large." });
        var userId = GetUserId(principal);
        var profile = await dbContext.StudentProfiles.SingleOrDefaultAsync(candidate => candidate.UserId == userId, cancellationToken);
        if (profile is null)
        {
            profile = StudentProfile.Create(userId, request.DisplayName, request.EducationLevel, request.LearningGoal, request.Timezone, timeProvider.GetUtcNow());
            dbContext.StudentProfiles.Add(profile);
        }
        else
        {
            profile.Update(request.DisplayName, request.EducationLevel, request.LearningGoal, request.Timezone, timeProvider.GetUtcNow());
        }

        if (request.AvatarUrl is not null)
            profile.SetAvatar(request.AvatarUrl);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApplicationResult.Ok(new { profile.Id, profile.UserId, profile.DisplayName, profile.Version });
    }
}
