using TutorMatching.Identity.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Security;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Accounts.Application;
public static partial class AccountHandlers
{
    public static async Task<ApplicationResult> GetMySettings(ClaimsPrincipal user, IdentityDbContext db, CancellationToken ct)
    {
        return ApplicationResult.Ok(await Preferences(db, Guid.Parse(user.FindFirstValue("sub")!), ct));
    }
}
