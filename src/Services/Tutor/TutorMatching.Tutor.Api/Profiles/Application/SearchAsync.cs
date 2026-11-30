using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.Tutor.Api.Profiles.Domain;
using TutorMatching.BuildingBlocks.Security;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Profiles.Application;
public static partial class TutorHandlers
{
    // Tìm/lọc/phân trang hồ sơ gia sư, loại tài khoản đã ẩn khỏi kết quả công khai.
    public static async Task<ApplicationResult> SearchAsync(Guid? subjectId, int page, int pageSize, Guid? tutorId, string? query, AccountDirectoryClient directory, TutorDbContext dbContext, CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var hidden = await directory.HiddenTutorsAsync(cancellationToken);
        var profiles = dbContext.TutorProfiles.AsNoTracking().Where(profile => profile.Status == TutorStatus.Active && !hidden.Contains(profile.UserId));
        if (subjectId is not null)
        {
            profiles = profiles.Where(profile => profile.Subjects.Any(subject => subject.SubjectId == subjectId));
        }

        if (tutorId is not null)
            profiles = profiles.Where(p => p.Id == tutorId);
        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = "%" + query.Trim().Replace("\\", "\\\\", StringComparison.Ordinal).Replace("%", "\\%", StringComparison.Ordinal).Replace("_", "\\_", StringComparison.Ordinal) + "%";
            profiles = profiles.Where(p => EF.Functions.ILike(p.DisplayName, term, "\\") || EF.Functions.ILike(p.Bio, term, "\\") || p.Subjects.Any(s => dbContext.Subjects.Any(subject => subject.Id == s.SubjectId && EF.Functions.ILike(subject.Name, term, "\\"))));
        }

        var total = await profiles.CountAsync(cancellationToken);
        var items = await profiles.OrderBy(profile => profile.DisplayName).ThenBy(profile => profile.Id).Skip((page - 1) * pageSize).Take(pageSize).Select(profile => new { profile.Id, profile.DisplayName, profile.Bio, profile.ExperienceYears, profile.AvatarUrl, subjects = profile.Subjects.Select(subject => new { subject.SubjectId, subject.ProficiencyLevel }), availability = profile.AvailabilityWindows.Select(window => new { window.StartAtUtc, window.EndAtUtc }), }).ToListAsync(cancellationToken);
        return ApplicationResult.Ok(new { items, page, pageSize, total });
    }
}
