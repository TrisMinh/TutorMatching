using TutorMatching.Identity.Api.Accounts.Domain;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Verification.Application;
public static partial class EmailVerificationHandlers
{
    // Kiểm tra điều kiện gửi lại rồi phát mã xác minh mới, có khoảng chờ giữa các lần gửi.
    public static async Task<ApplicationResult> ResendAsync(ResendInput input, IdentityDbContext db, EmailVerificationService service, TimeProvider clock, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Email) || input.Email.Length > 320)
            return ApplicationResult.BadRequest(new { error = "A valid email is required." });
        await using var tx = db.Database.IsRelational() ? await db.Database.BeginTransactionAsync(ct) : null;
        var account = await LockAccount(db, input.Email, ct);
        if (account is not null && account.Status == AccountStatus.PendingVerification)
        {
            var row = await db.EmailVerifications.SingleOrDefaultAsync(v => v.UserId == account.Id, ct);
            if (row is not null && row.SentAtUtc.AddSeconds(60) > clock.GetUtcNow())
                return ApplicationResult.Json(new { error = "Wait 60 seconds between verification emails." }, statusCode: 429);
            try
            {
                await service.IssueAsync(account, ct);
            }
            catch (Exception ex)when (ex is SmtpException || ex is OperationCanceledException && !ct.IsCancellationRequested)
            {
                return ApplicationResult.Problem(statusCode: 503, title: "Unable to send verification email. Please try again shortly.");
            }
        }

        if (tx is not null)
            await tx.CommitAsync(ct);
        return ApplicationResult.Accepted(value: new { message = "If this account needs verification, a code will be sent." });
    }
}
