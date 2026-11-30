using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.Tutor.Api.Profiles.Domain;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Profiles.Application;
public static partial class TutorHandlers
{
    // Tạo mới hoặc cập nhật hồ sơ gia sư của tài khoản hiện tại.
    public static async Task<ApplicationResult> UpsertProfileAsync(TutorProfileRequest request, ClaimsPrincipal principal, TutorDbContext dbContext, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.DisplayName) || request.DisplayName.Trim().Length > 100)
            return ApplicationResult.BadRequest(new { error = "Display name is required and cannot exceed 100 characters." });
        if (request.Bio is null || request.Bio.Length > 2000)
            return ApplicationResult.BadRequest(new { error = "Bio must be text and cannot exceed 2000 characters." });
        if (request.ExperienceYears is < 0 or > 80)
            return ApplicationResult.BadRequest(new { error = "Experience must be between 0 and 80 years." });
        var userId = GetUserId(principal);
        var profile = await dbContext.TutorProfiles.SingleOrDefaultAsync(candidate => candidate.UserId == userId, cancellationToken);
        if (profile is null)
        {
            profile = TutorProfile.Create(userId, request.DisplayName, request.Bio, request.ExperienceYears, timeProvider.GetUtcNow());
            profile.Update(request.DisplayName, request.Bio, request.ExperienceYears, request.AvatarUrl, timeProvider.GetUtcNow());
            dbContext.TutorProfiles.Add(profile);
        }
        else
        {
            profile.Update(request.DisplayName, request.Bio, request.ExperienceYears, request.AvatarUrl, timeProvider.GetUtcNow());
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return ApplicationResult.Ok(new { profile.Id, profile.UserId, profile.DisplayName, profile.Version });
    }
}
