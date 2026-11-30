using TutorMatching.Notification.Api.Infrastructure.Persistence;
using TutorMatching.Notification.Api.Messaging.Domain;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TutorMatching.BuildingBlocks.Security;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Notification.Api.Messaging.Application;
public static partial class ConversationHandlers
{
    // Tạo hoặc tìm hội thoại giữa học sinh và gia sư sau khi kiểm tra các tài khoản liên quan.
    public static async Task<ApplicationResult> Start(StartConversation input, ClaimsPrincipal user, NotificationDbContext db, AccountDirectoryClient accounts, IHttpClientFactory clients, IConfiguration configuration, TimeProvider clock, CancellationToken ct)
    {
        if (input.TutorId == Guid.Empty)
            return ApplicationResult.BadRequest(new { error = "Choose a tutor to message." });
        var uid = Uid(user);
        var student = await accounts.GetAsync(uid, ct);
        if (student is null || !student.Active || student.Role != "Student")
            return ApplicationResult.Forbid();
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/internal/v1/tutors/{input.TutorId}/contact");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AccountDirectoryClient.CreateToken(configuration, "identity.directory"));
        using var response = await clients.CreateClient("tutor-reminders").SendAsync(request, ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return ApplicationResult.NotFound();
        response.EnsureSuccessStatusCode();
        var tutor = await response.Content.ReadFromJsonAsync<TutorContact>(ct);
        if (tutor is null)
            return ApplicationResult.NotFound();
        var existing = await db.Conversations.AsNoTracking().SingleOrDefaultAsync(c => c.StudentUserId == uid && c.TutorUserId == tutor.UserId, ct);
        if (existing is not null)
        {
            var row = await Rows(db, uid).SingleAsync(c => c.Id == existing.Id, ct);
            await ResolveNames([row], uid, db, clients, configuration, ct);
            return ApplicationResult.Ok(row);
        }

        var owner = await accounts.GetAsync(tutor.UserId, ct);
        if (owner is null || !owner.Active || owner.Role != "Tutor" || !owner.Settings.ProfileVisible)
            return ApplicationResult.NotFound();
        var name = await ProfileName(uid, true, clients, configuration, ct);
        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            StudentUserId = uid,
            TutorUserId = tutor.UserId,
            TutorId = tutor.Id,
            StudentName = name[..Math.Min(name.Length, 100)],
            TutorName = tutor.DisplayName,
            CreatedAtUtc = clock.GetUtcNow(),
            UpdatedAtUtc = clock.GetUtcNow()
        };
        db.Conversations.Add(conversation);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            db.Entry(conversation).State = EntityState.Detached;
            conversation = await db.Conversations.SingleAsync(c => c.StudentUserId == uid && c.TutorUserId == tutor.UserId, ct);
        }

        return ApplicationResult.Ok(await Rows(db, uid).SingleAsync(c => c.Id == conversation.Id, ct));
    }
}
