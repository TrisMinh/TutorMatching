using TutorMatching.BuildingBlocks.Security;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Accounts.Application;
public static partial class AccountHandlers
{
    public static async Task<ApplicationResult> GetDeliveryPreferences(Guid id, IdentityDbContext db, CancellationToken ct)
    {
        var account = await db.UserAccounts.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, ct);
        return account is null ? ApplicationResult.NotFound() : ApplicationResult.Ok(new AccountDelivery(id, account.Email, account.CanAuthenticate, await Preferences(db, id, ct), account.Role.ToString(), account.DisplayName));
    }
}
