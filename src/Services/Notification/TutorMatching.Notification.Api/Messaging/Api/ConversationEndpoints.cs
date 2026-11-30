using TutorMatching.Notification.Api.Infrastructure.Persistence;
using TutorMatching.Notification.Api.Messaging.Application;
using System.Net;
using System.Security.Claims;
using TutorMatching.BuildingBlocks.Security;
using static TutorMatching.Notification.Api.Messaging.Application.ConversationHandlers;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.Notification.Api.Messaging.Api;
public static class ConversationEndpoints
{
    // Đăng ký nhóm endpoint Conversation: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
    public static void MapConversationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/conversations").WithTags("Messaging").RequireAuthorization(p => p.RequireRole("Student", "Tutor"));
        group.MapPost("/", async (
            StartConversation input,
            ClaimsPrincipal user,
            NotificationDbContext db,
            AccountDirectoryClient accounts,
            IHttpClientFactory clients,
            IConfiguration configuration,
            TimeProvider clock,
            CancellationToken ct) =>
            (await ConversationHandlers.Start(input, user, db, accounts, clients, configuration, clock, ct)).ToHttpResult()).RequireAuthorization(p => p.RequireRole("Student")).RequireRateLimiting("messaging");
        group.MapGet("/", async (
            int? page,
            int? pageSize,
            ClaimsPrincipal user,
            NotificationDbContext db,
            IHttpClientFactory clients,
            IConfiguration configuration,
            CancellationToken ct) =>
            (await ConversationHandlers.List(page, pageSize, user, db, clients, configuration, ct)).ToHttpResult());
        group.MapGet("/unread", async (
            ClaimsPrincipal user,
            NotificationDbContext db,
            CancellationToken ct) =>
            (await ConversationHandlers.GetUnread(user, db, ct)).ToHttpResult());
        group.MapGet("/{id:guid}", async (
            Guid id,
            ClaimsPrincipal user,
            NotificationDbContext db,
            IHttpClientFactory clients,
            IConfiguration configuration,
            CancellationToken ct) =>
            (await ConversationHandlers.GetById(id, user, db, clients, configuration, ct)).ToHttpResult());
        group.MapGet("/{id:guid}/messages", async (
            Guid id,
            long? before,
            long? after,
            ClaimsPrincipal user,
            NotificationDbContext db,
            CancellationToken ct) =>
            (await ConversationHandlers.Messages(id, before, after, user, db, ct)).ToHttpResult());
        group.MapPost("/{id:guid}/messages", async (
            Guid id,
            SendMessage input,
            ClaimsPrincipal user,
            NotificationDbContext db,
            TimeProvider clock,
            CancellationToken ct) =>
            (await ConversationHandlers.Send(id, input, user, db, clock, ct)).ToHttpResult()).RequireRateLimiting("messaging");
        group.MapPost("/{id:guid}/read", async (
            Guid id,
            ReadMessages input,
            ClaimsPrincipal user,
            NotificationDbContext db,
            CancellationToken ct) =>
            (await ConversationHandlers.Read(id, input, user, db, ct)).ToHttpResult());
    }
}
