using TutorMatching.Notification.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Notification.Api.Notifications.Application;
public static partial class NotificationHandlers
{
    // Đánh dấu thông báo đã đọc khi nó thuộc tài khoản hiện tại.
    public static async Task<ApplicationResult> MarkReadAsync(Guid id, ClaimsPrincipal principal, NotificationDbContext dbContext, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        var notification = await dbContext.Notifications.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (notification is null)
        {
            return ApplicationResult.NotFound();
        }

        try
        {
            if (notification.MarkRead(GetUserId(principal), timeProvider.GetUtcNow()))
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return ApplicationResult.NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return ApplicationResult.Forbid();
        }
    }
}
