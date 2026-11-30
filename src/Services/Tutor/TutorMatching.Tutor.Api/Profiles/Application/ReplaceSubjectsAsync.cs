using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.Tutor.Api.Profiles.Domain;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Profiles.Application;
public static partial class TutorHandlers
{
    // Kiểm tra môn học rồi thay danh sách môn dạy của gia sư.
    public static async Task<ApplicationResult> ReplaceSubjectsAsync(IReadOnlyCollection<TutorSubjectRequest> request, ClaimsPrincipal principal, TutorDbContext dbContext, CancellationToken cancellationToken)
    {
        var userId = GetUserId(principal);
        var profile = await dbContext.TutorProfiles.Include(candidate => candidate.Subjects).SingleOrDefaultAsync(candidate => candidate.UserId == userId, cancellationToken);
        if (profile is null)
        {
            return ApplicationResult.NotFound();
        }

        var ids = request.Select(item => item.SubjectId).Distinct().ToArray();
        if (ids.Length != request.Count || request.Any(item => !Enum.IsDefined(item.ProficiencyLevel)))
            return ApplicationResult.BadRequest(new { error = "Subjects must be unique and proficiency must be valid." });
        if (await dbContext.Subjects.CountAsync(subject => ids.Contains(subject.Id) && subject.IsActive, cancellationToken) != ids.Length)
        {
            return ApplicationResult.ValidationProblem(new Dictionary<string, string[]> { ["subjects"] = ["One or more subjects are invalid or inactive."] });
        }

        profile.ReplaceSubjects(request.Select(item => TutorSubject.Create(profile.Id, item.SubjectId, item.ProficiencyLevel)));
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApplicationResult.NoContent();
    }
}
