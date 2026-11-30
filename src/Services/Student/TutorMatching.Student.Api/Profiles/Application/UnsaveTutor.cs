using TutorMatching.Student.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Student.Api.Profiles.Application;
public static partial class StudentHandlers
{
    // Bỏ một gia sư khỏi danh sách đã lưu của học sinh hiện tại.
    public static async Task<ApplicationResult> UnsaveTutor(Guid tutorId, ClaimsPrincipal user, StudentDbContext db, CancellationToken ct)
    {
        var uid = GetUserId(user);
        var rows = await db.SavedTutors.Where(s => s.TutorId == tutorId && db.StudentProfiles.Any(p => p.Id == s.StudentId && p.UserId == uid)).ToListAsync(ct);
        db.SavedTutors.RemoveRange(rows);
        await db.SaveChangesAsync(ct);
        return ApplicationResult.NoContent();
    }
}
