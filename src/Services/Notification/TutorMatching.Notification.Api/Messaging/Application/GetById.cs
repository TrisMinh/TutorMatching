using TutorMatching.Notification.Api.Infrastructure.Persistence;
using System.Net;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TutorMatching.BuildingBlocks.Security;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Notification.Api.Messaging.Application;
public static partial class ConversationHandlers
{
    // Lấy một hội thoại thuộc người gọi cùng thông tin hiển thị của người đối thoại.
    public static async Task<ApplicationResult> GetById(Guid id, ClaimsPrincipal user, NotificationDbContext db, IHttpClientFactory clients, IConfiguration configuration, CancellationToken ct)
    {
        var row = await Rows(db, Uid(user)).SingleOrDefaultAsync(c => c.Id == id, ct);
        if (row is null)
            return ApplicationResult.NotFound();
        await ResolveNames([row], Uid(user), db, clients, configuration, ct);
        return ApplicationResult.Ok(row);
    }
}
