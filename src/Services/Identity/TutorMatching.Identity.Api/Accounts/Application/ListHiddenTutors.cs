using TutorMatching.Identity.Api.Accounts.Domain;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Accounts.Application;
public static partial class AccountHandlers
{
    public static async Task<ApplicationResult> ListHiddenTutors(IdentityDbContext db, CancellationToken ct)
    {
        return ApplicationResult.Ok(await db.AccountSettings.Where(s => !s.ProfileVisible).Select(s => s.UserId).ToArrayAsync(ct));
    }
}
