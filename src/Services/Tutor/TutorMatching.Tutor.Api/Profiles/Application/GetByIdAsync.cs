using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.Tutor.Api.Profiles.Domain;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Profiles.Application;
public static partial class TutorHandlers
{
    // Lấy hồ sơ gia sư theo ID cùng thông tin liên quan để hiển thị chi tiết.
    public static async Task<ApplicationResult> GetByIdAsync(Guid id, TutorDbContext dbContext, CancellationToken cancellationToken)
    {
        var profile = await dbContext.TutorProfiles.AsNoTracking().Where(candidate => candidate.Id == id && candidate.Status == TutorStatus.Active).Select(candidate => new { candidate.Id, candidate.DisplayName, candidate.Bio, candidate.ExperienceYears, candidate.AvatarUrl, subjects = candidate.Subjects.Select(subject => new { subject.SubjectId, subject.ProficiencyLevel }), availability = candidate.AvailabilityWindows.Select(window => new { window.StartAtUtc, window.EndAtUtc }), }).SingleOrDefaultAsync(cancellationToken);
        return profile is null ? ApplicationResult.NotFound() : ApplicationResult.Ok(profile);
    }
}
