// Tạo mã email có thời hạn và lưu bằng chứng HMAC gắn với tài khoản, không lưu mã thô.

using TutorMatching.Identity.Api.Accounts.Domain;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using TutorMatching.Identity.Api.Verification.Domain;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace TutorMatching.Identity.Api.Verification.Application;

public sealed class EmailVerificationService(IdentityDbContext db, IVerificationEmailSender sender,
    IConfiguration configuration, TimeProvider clock)
{
    // Tạo HMAC từ tài khoản và mã xác minh để mã của tài khoản này không dùng cho tài khoản khác.
    public string Hash(Guid userId, string code)
    {
        var key = configuration["Jwt:SigningKey"] ?? throw new InvalidOperationException("JWT signing key required.");
        return Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(key), Encoding.UTF8.GetBytes($"verify-email:{userId}:{code}")));
    }

    // Sinh mã 6 chữ số, thay dữ liệu mã cũ, đặt hạn dùng và gửi email xác minh.
    public async Task IssueAsync(UserAccount account, CancellationToken cancellationToken)
    {
        var row = await db.EmailVerifications.SingleOrDefaultAsync(v => v.UserId == account.Id, cancellationToken);
        if (row is null) { row = new EmailVerification { UserId = account.Id }; db.EmailVerifications.Add(row); }
        string code;
        do { code = RandomNumberGenerator.GetInt32(1000000).ToString("D6", System.Globalization.CultureInfo.InvariantCulture); }
        while (Hash(account.Id, code) == row.CodeHash);
        row.CodeHash = Hash(account.Id, code);
        row.SentAtUtc = clock.GetUtcNow();
        row.ExpiresAtUtc = row.SentAtUtc.AddMinutes(10);
        row.FailedAttempts = 0;
        // Deliver before saving: a failed SMTP request must not consume an existing code.
        await sender.SendAsync(account.Email, code, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }
}
