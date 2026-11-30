using TutorMatching.Notification.Api.Infrastructure.Persistence;
using TutorMatching.Notification.Api.Notifications.Domain;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Notification.Api.Notifications.Application;
public static partial class NotificationHandlers
{
    // Lấy thông báo của người gọi, áp dụng bộ lọc/phân trang và tùy chọn hiển thị liên quan.
    public static async Task<ApplicationResult> ListAsync(ClaimsPrincipal principal, NotificationDbContext dbContext, AccountDirectoryClient directory, CancellationToken cancellationToken, string? status = null, string? type = null, int page = 1, int pageSize = 20)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var userId = GetUserId(principal);
        var account = await directory.GetAsync(userId, cancellationToken);
        if (account is null || !account.Settings.InAppNotifications)
            return ApplicationResult.Ok(new { items = Array.Empty<object>(), page, pageSize, total = 0 });
        var query = dbContext.Notifications.AsNoTracking().Where(item => item.RecipientUserId == userId);
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<ReadStatus>(status, true, out var parsedStatus))
            {
                return ApplicationResult.ValidationProblem(new Dictionary<string, string[]> { ["status"] = ["Status must be Unread or Read."], });
            }

            query = query.Where(item => item.Status == parsedStatus);
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(item => item.Type == type);
        }

        var total = await query.CountAsync(cancellationToken);
        var rows = await query.OrderByDescending(item => item.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).Select(item => new { item.Id, item.BookingId, item.Type, item.Title, item.Body, item.Status, item.CreatedAtUtc, item.ReadAtUtc, }).ToListAsync(cancellationToken);
        return ApplicationResult.Ok(new { items = rows, page, pageSize, total });
    }
}
