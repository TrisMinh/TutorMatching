// Hàm hỗ trợ đọc preferences, khóa tài khoản và tạo lỗi reset mật khẩu thống nhất.

using TutorMatching.BuildingBlocks.Security;
using TutorMatching.Identity.Api.Accounts.Domain;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Accounts.Application;
public static partial class AccountHandlers
{
    // Đọc tùy chọn tài khoản và dùng giá trị mặc định khi chưa có bản ghi settings.
    private static async Task<AccountPreferences> Preferences(IdentityDbContext db, Guid id, CancellationToken ct)
    {
        var row = await db.AccountSettings.AsNoTracking().SingleOrDefaultAsync(s => s.UserId == id, ct);
        return row is null ? new() : new(row.EmailReminders, row.InAppNotifications, row.EnrollmentAlerts, row.ProfileVisible, row.CancellationNoticeHours, row.Version);
    }

    // Khóa hàng tài khoản trong transaction để phối hợp các thao tác bảo mật đồng thời.
    private static async Task LockAccount(IdentityDbContext db, Guid id, CancellationToken ct)
    {
        if (db.Database.IsRelational())
            await db.Database.ExecuteSqlInterpolatedAsync($"SELECT id FROM user_accounts WHERE id = {id} FOR UPDATE", ct);
    }

    private static ApplicationResult InvalidReset() => ApplicationResult.BadRequest(new { error = "This reset link is invalid, expired or already used. Request a new link." });
}
