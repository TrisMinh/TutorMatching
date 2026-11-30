using TutorMatching.Notification.Api.Infrastructure.Persistence;
using TutorMatching.Notification.Api.Messaging.Domain;
using System.Net;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TutorMatching.BuildingBlocks.Security;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Notification.Api.Messaging.Application;
public static partial class ConversationHandlers
{
    // Gửi tin trong hội thoại của người gọi; ClientMessageId giúp nhận diện lần gửi lặp.
    public static async Task<ApplicationResult> Send(Guid id, SendMessage input, ClaimsPrincipal user, NotificationDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var uid = Uid(user);
        if (!await Own(db, uid).AnyAsync(c => c.Id == id, ct))
            return ApplicationResult.NotFound();
        var body = input.Body?.Trim();
        if (string.IsNullOrWhiteSpace(body) || body.Length > 2000 || body.Contains('\0') || input.ClientMessageId == Guid.Empty)
            return ApplicationResult.BadRequest(new { error = "Enter a message between 1 and 2000 characters and a valid message key." });
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        // Serialize writers for one thread so message IDs and read cursors follow commit order.
        var conversation = await db.Conversations.FromSqlInterpolated($"SELECT * FROM conversations WHERE \"Id\"={id} FOR UPDATE").SingleAsync(ct);
        var existing = await db.ChatMessages.SingleOrDefaultAsync(m => m.ConversationId == id && m.SenderUserId == uid && m.ClientMessageId == input.ClientMessageId, ct);
        if (existing is not null)
            return existing.Body == body ? ApplicationResult.Ok(Dto(existing, uid)) : ApplicationResult.Conflict(new { error = "This message key was already used for different text." });
        var message = new ChatMessage
        {
            ConversationId = id,
            SenderUserId = uid,
            ClientMessageId = input.ClientMessageId,
            Body = body,
            CreatedAtUtc = clock.GetUtcNow()
        };
        db.ChatMessages.Add(message);
        conversation.UpdatedAtUtc = message.CreatedAtUtc;
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return ApplicationResult.Created($"/api/v1/conversations/{id}/messages/{message.Id}", Dto(message, uid));
    }
}
