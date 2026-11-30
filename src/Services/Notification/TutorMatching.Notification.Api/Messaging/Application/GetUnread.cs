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
    // Đếm tin chưa đọc trong các hội thoại mà người gọi là thành viên.
    public static async Task<ApplicationResult> GetUnread(ClaimsPrincipal user, NotificationDbContext db, CancellationToken ct)
    {
        var uid = Uid(user);
        var count = await db.ChatMessages.CountAsync(m => m.SenderUserId != uid && db.Conversations.Any(c => c.Id == m.ConversationId && ((c.StudentUserId == uid && m.Id > c.StudentReadThrough) || (c.TutorUserId == uid && m.Id > c.TutorReadThrough))), ct);
        return ApplicationResult.Ok(new { count });
    }
}
