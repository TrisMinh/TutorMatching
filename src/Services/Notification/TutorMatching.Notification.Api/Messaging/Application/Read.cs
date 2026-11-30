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
    // Cập nhật mốc tin đã đọc của thành viên hiện tại trong hội thoại.
    public static async Task<ApplicationResult> Read(Guid id, ReadMessages input, ClaimsPrincipal user, NotificationDbContext db, CancellationToken ct)
    {
        var uid = Uid(user);
        var conversation = await Own(db, uid).AsNoTracking().SingleOrDefaultAsync(c => c.Id == id, ct);
        if (conversation is null)
            return ApplicationResult.NotFound();
        if (!await db.ChatMessages.AnyAsync(m => m.ConversationId == id && m.Id == input.MessageId, ct))
            return ApplicationResult.BadRequest();
        if (conversation.StudentUserId == uid)
            await db.Conversations.Where(c => c.Id == id && c.StudentReadThrough < input.MessageId).ExecuteUpdateAsync(s => s.SetProperty(c => c.StudentReadThrough, input.MessageId), ct);
        else
            await db.Conversations.Where(c => c.Id == id && c.TutorReadThrough < input.MessageId).ExecuteUpdateAsync(s => s.SetProperty(c => c.TutorReadThrough, input.MessageId), ct);
        return ApplicationResult.NoContent();
    }
}
