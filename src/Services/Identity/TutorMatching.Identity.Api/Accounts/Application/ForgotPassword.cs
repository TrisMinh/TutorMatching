using TutorMatching.Identity.Api.Accounts.Domain;
using TutorMatching.Identity.Api.Authentication.Infrastructure.Security;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Email;
using System.Net.Mail;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Accounts.Application;
public static partial class AccountHandlers
{
    // Tạo token đặt lại mật khẩu, lưu hash và gửi email; phản hồi chung để không tiết lộ email có tồn tại.
    public static async Task<ApplicationResult> ForgotPassword(ForgotPasswordInput input, IdentityDbContext db, IConfiguration config, TimeProvider clock, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Email) || input.Email.Length > 320 || !MailAddress.TryCreate(input.Email, out _))
            return ApplicationResult.BadRequest(new { error = "Enter a valid email address." });
        var normalized = input.Email.Trim().ToUpperInvariant();
        var account = await db.UserAccounts.AsNoTracking().SingleOrDefaultAsync(u => u.NormalizedEmail == normalized, ct);
        if (account is null || !account.CanAuthenticate)
            return ApplicationResult.Accepted(value: new { message = "If an active account exists, a recovery email will be sent." });
        var now = clock.GetUtcNow();
        await using var tx = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        await LockAccount(db, account.Id, ct);
        var old = await db.PasswordResets.Where(r => r.UserId == account.Id).ToListAsync(ct);
        if (old.Any(r => r.CreatedAtUtc > now.AddSeconds(-60)))
            return ApplicationResult.Accepted(value: new { message = "If an active account exists, a recovery email will be sent." });
        var raw = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        foreach (var reset in old.Where(r => r.UsedAtUtc is null))
            reset.UsedAtUtc = now;
        db.PasswordResets.Add(new PasswordReset { Id = Guid.NewGuid(), UserId = account.Id, TokenHash = TokenService.HashRefreshToken(raw), CreatedAtUtc = now, ExpiresAtUtc = now.AddMinutes(30) });
        await db.SaveChangesAsync(ct);
        var origin = config["Frontend:Origin"] ?? "http://localhost:3000";
        var link = origin.TrimEnd('/') + "/auth/reset-password?token=" + Uri.EscapeDataString(raw);
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(4));
            var email = SmtpSettings.FromConfiguration(config);
            using var mail = new MailMessage(email.From, account.Email, "Reset your TutorMatching password", $"Use this link to reset your password (expires in 30 minutes):\n{link}\n\nIf you did not request this, ignore this email.");
            using var smtp = email.CreateClient();
            await smtp.SendMailAsync(mail, timeout.Token);
        }
        catch (Exception ex)when (ex is SmtpException || ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            return ApplicationResult.Problem(statusCode: 503, title: "Unable to send recovery email. Please try again shortly.");
        }

        if (tx is not null)
            await tx.CommitAsync(ct);
        return ApplicationResult.Accepted(value: new { message = "If an active account exists, a recovery email will be sent." });
    }
}
