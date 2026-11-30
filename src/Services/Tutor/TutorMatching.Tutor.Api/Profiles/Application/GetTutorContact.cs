using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.Tutor.Api.Profiles.Domain;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Profiles.Application;
public static partial class TutorHandlers
{
    // Lấy định danh tài khoản và tên gia sư phục vụ liên hệ giữa các dịch vụ.
    public static async Task<ApplicationResult> GetTutorContact(Guid id, TutorDbContext db, CancellationToken ct)
    {
        var tutor = await db.TutorProfiles.AsNoTracking().Where(t => t.Id == id && t.Status == TutorStatus.Active).Select(t => new { t.Id, t.UserId, t.DisplayName }).SingleOrDefaultAsync(ct);
        return tutor is null ? ApplicationResult.NotFound() : ApplicationResult.Ok(tutor);
    }
}
