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
    // Lấy tin nhắn của hội thoại được phép xem, hỗ trợ lấy tin cũ hoặc tin mới theo ID.
    public static async Task<ApplicationResult> Messages(Guid id, long? before, long? after, ClaimsPrincipal user, NotificationDbContext db, CancellationToken ct)
    {
        var uid = Uid(user);
        if (!await Own(db, uid).AnyAsync(c => c.Id == id, ct))
            return ApplicationResult.NotFound();
        if ((before.HasValue && after.HasValue) || before < 0 || after < 0)
            return ApplicationResult.BadRequest();
        var query = db.ChatMessages.AsNoTracking().Where(m => m.ConversationId == id);
        if (before.HasValue)
            query = query.Where(m => m.Id < before.Value);
        if (after.HasValue)
            query = query.Where(m => m.Id > after.Value);
        var rows = after.HasValue ? await query.OrderBy(m => m.Id).Take(51).ToListAsync(ct) : await query.OrderByDescending(m => m.Id).Take(51).ToListAsync(ct);
        var hasMore = rows.Count > 50;
        var items = rows.Take(50).OrderBy(m => m.Id).Select(m => Dto(m, uid)).ToArray();
        return ApplicationResult.Ok(new { items, hasMore, nextBefore = items.Length > 0 ? (long? )items[0].Id : null });
    }
}
