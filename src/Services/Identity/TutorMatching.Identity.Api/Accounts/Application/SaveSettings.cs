using TutorMatching.Identity.Api.Accounts.Domain;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Security;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Accounts.Application;
public static partial class AccountHandlers
{
    // Lưu tùy chọn của chính tài khoản, kiểm tra quyền theo vai trò và version để tránh ghi đè thay đổi mới.
    public static async Task<ApplicationResult> SaveSettings(AccountPreferences input, ClaimsPrincipal user, IdentityDbContext db, CancellationToken ct)
    {
        if (!new[]
        {
            0,
            6,
            12,
            24,
            48
        }.Contains(input.CancellationNoticeHours))
            return ApplicationResult.BadRequest(new { error = "Choose a cancellation notice of 0, 6, 12, 24 or 48 hours." });
        if (!user.IsInRole("Tutor") && (!input.ProfileVisible || input.CancellationNoticeHours != 12))
            return ApplicationResult.BadRequest(new { error = "Only tutors can change profile visibility and cancellation policy." });
        var id = Guid.Parse(user.FindFirstValue("sub")!);
        var row = await db.AccountSettings.SingleOrDefaultAsync(s => s.UserId == id, ct);
        if ((row?.Version ?? 0) != input.Version)
            return ApplicationResult.Conflict(new { error = "Settings changed in another window. Reload before saving." });
        if (row is null)
        {
            row = new AccountSettings
            {
                UserId = id
            };
            db.AccountSettings.Add(row);
        }

        row.EmailReminders = input.EmailReminders;
        row.InAppNotifications = input.InAppNotifications;
        row.EnrollmentAlerts = input.EnrollmentAlerts;
        row.ProfileVisible = input.ProfileVisible;
        row.CancellationNoticeHours = input.CancellationNoticeHours;
        row.Version++;
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return ApplicationResult.Conflict(new { error = "Settings changed. Reload before saving." });
        }
        catch (DbUpdateException ex)when (ex.InnerException is Npgsql.PostgresException { SqlState: "23505" })
        {
            return ApplicationResult.Conflict(new { error = "Settings changed. Reload before saving." });
        }

        return ApplicationResult.Ok(new AccountPreferences(row.EmailReminders, row.InAppNotifications, row.EnrollmentAlerts, row.ProfileVisible, row.CancellationNoticeHours, row.Version));
    }
}
