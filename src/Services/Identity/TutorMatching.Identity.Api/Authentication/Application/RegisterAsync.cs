using TutorMatching.Identity.Api.Accounts.Domain;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using TutorMatching.Identity.Api.Verification.Application;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Identity.Api.Authentication.Application;
public static partial class AuthHandlers
{
    // Kiểm tra đăng ký, hash mật khẩu, tạo tài khoản chờ xác minh và gửi mã email.
    public static async Task<ApplicationResult> RegisterAsync(RegisterRequest request, EmailVerificationService emailVerification, IdentityDbContext dbContext, IPasswordHasher<string> passwordHasher, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || request.Email.Length > 320 || request.Password is null || request.Password.Length is < 12 or > 128)
            return ApplicationResult.BadRequest(new { error = "A valid email and a password of 12-128 characters are required." });
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var existing = await dbContext.UserAccounts.AsNoTracking().SingleOrDefaultAsync(account => account.NormalizedEmail == normalizedEmail, cancellationToken);
        if (existing is not null)
        {
            if (existing.Status == AccountStatus.PendingVerification)
                return ApplicationResult.Conflict(new { code = "email_verification_required", error = "This email is awaiting verification. Enter the code from your inbox or request a new one." });
            return ApplicationResult.Conflict(new ApplicationProblem { Title = "Email is already registered.", Status = 409, Type = "https://tutormatching.local/problems/email-conflict", });
        }

        if (request.Password.Length < 12)
        {
            return ApplicationResult.ValidationProblem(new Dictionary<string, string[]> { ["password"] = ["Password must contain at least 12 characters."], });
        }

        if (!Enum.TryParse<AccountRole>(request.Role, true, out var role) || (role != AccountRole.Student && role != AccountRole.Tutor) || !string.Equals(request.Role, role.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            return ApplicationResult.ValidationProblem(new Dictionary<string, string[]> { ["role"] = ["Role must be Student or Tutor."], });
        }

        try
        {
            await using var transaction = dbContext.Database.IsRelational() ? await dbContext.Database.BeginTransactionAsync(cancellationToken) : null;
            var passwordHash = passwordHasher.HashPassword(request.Email.Trim(), request.Password);
            var account = UserAccount.Register(request.Email, passwordHash, role, timeProvider.GetUtcNow());
            account.SetDisplayName(request.FullName);
            account.RequireEmailVerification(timeProvider.GetUtcNow());
            dbContext.UserAccounts.Add(account);
            await dbContext.SaveChangesAsync(cancellationToken);
            await emailVerification.IssueAsync(account, cancellationToken);
            if (transaction is not null)
                await transaction.CommitAsync(cancellationToken);
            return ApplicationResult.Created($"/api/v1/users/{account.Id}", new { account.Id, account.Email, role = account.Role.ToString(), status = account.Status.ToString(), });
        }
        catch (Exception exception)when (exception is SmtpException || exception is OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            return ApplicationResult.Problem(statusCode: 503, title: "Unable to send verification email. Please try again shortly.");
        }
        catch (ArgumentException exception)
        {
            return ApplicationResult.ValidationProblem(new Dictionary<string, string[]> { ["email"] = [exception.Message], });
        }
        catch (DbUpdateException exception)when (exception.InnerException is Npgsql.PostgresException { SqlState: "23505" })
        {
            return ApplicationResult.Conflict(new { error = "Email is already registered." });
        }
    }
}
