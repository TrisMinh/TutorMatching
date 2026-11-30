using TutorMatching.Student.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Student.Api.Profiles.Application;
public static partial class StudentHandlers
{
    // Lấy danh sách gia sư mà học sinh hiện tại đã lưu.
    public static async Task<ApplicationResult> ListSavedTutors(ClaimsPrincipal user, StudentDbContext db, CancellationToken ct)
    {
        var uid = GetUserId(user);
        return ApplicationResult.Ok(await db.SavedTutors.Where(s => db.StudentProfiles.Any(p => p.Id == s.StudentId && p.UserId == uid)).Select(s => s.TutorId).ToArrayAsync(ct));
    }
}
