// Lấy ID người dùng từ token để giới hạn thông báo theo đúng người nhận.

using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;

namespace TutorMatching.Notification.Api.Notifications.Application;
public static partial class NotificationHandlers
{
    private static Guid GetUserId(ClaimsPrincipal principal) => Guid.TryParse(principal.FindFirstValue("sub"), out var userId) ? userId : throw new InvalidOperationException("Authenticated token does not contain a valid subject.");
}
