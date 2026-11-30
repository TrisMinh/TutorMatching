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
    // Phân trang hội thoại của người gọi và bổ sung tên người đối thoại.
    public static async Task<ApplicationResult> List(int? page, int? pageSize, ClaimsPrincipal user, NotificationDbContext db, IHttpClientFactory clients, IConfiguration configuration, CancellationToken ct)
    {
        var number = Math.Clamp(page ?? 1, 1, 100000);
        var size = Math.Clamp(pageSize ?? 50, 1, 100);
        var uid = Uid(user);
        var rows = Rows(db, uid);
        var total = await rows.CountAsync(ct);
        var items = await rows.OrderByDescending(c => c.UpdatedAtUtc).ThenBy(c => c.Id).Skip((number - 1) * size).Take(size).ToArrayAsync(ct);
        await ResolveNames(items, uid, db, clients, configuration, ct);
        return ApplicationResult.Ok(new { items, page = number, pageSize = size, total });
    }
}
