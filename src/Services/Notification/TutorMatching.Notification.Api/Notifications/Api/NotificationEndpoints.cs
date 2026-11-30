using TutorMatching.Notification.Api.Infrastructure.Persistence;
using TutorMatching.Notification.Api.Notifications.Application;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using static TutorMatching.Notification.Api.Notifications.Application.NotificationHandlers;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.Notification.Api.Notifications.Api;
public static class NotificationEndpoints
{
    // Đăng ký nhóm endpoint Notification: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
    public static IEndpointRouteBuilder MapNotificationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/notifications").WithTags("Notifications").RequireAuthorization();
        group.MapGet("/", async (
            ClaimsPrincipal principal,
            NotificationDbContext dbContext,
            AccountDirectoryClient directory,
            CancellationToken cancellationToken,
            string? status = null,
            string? type = null,
            int page = 1,
            int pageSize = 20) =>
            (await NotificationHandlers.ListAsync(principal, dbContext, directory, cancellationToken, status, type, page, pageSize)).ToHttpResult());
        group.MapPut("/{id:guid}/read", async (
            Guid id,
            ClaimsPrincipal principal,
            NotificationDbContext dbContext,
            TimeProvider timeProvider,
            CancellationToken cancellationToken) =>
            (await NotificationHandlers.MarkReadAsync(id, principal, dbContext, timeProvider, cancellationToken)).ToHttpResult());
        return endpoints;
    }
}
