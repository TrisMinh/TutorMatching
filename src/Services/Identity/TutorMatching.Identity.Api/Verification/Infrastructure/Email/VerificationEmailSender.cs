// Gửi email chứa mã xác minh bằng SMTP đã cấu hình.

using TutorMatching.Identity.Api.Verification.Application;
using System.Net.Mail;
using TutorMatching.BuildingBlocks.Email;

namespace TutorMatching.Identity.Api.Verification.Infrastructure.Email;

public sealed class VerificationEmailSender(IConfiguration configuration) : IVerificationEmailSender
{
    public async Task SendAsync(string email, string code, CancellationToken cancellationToken)
    {
        var settings = SmtpSettings.FromConfiguration(configuration);
        using var message = new MailMessage(settings.From, email, "Verify your TutorMatching email",
            $"Your verification code is: {code}\n\nThis code expires in 10 minutes. You have 5 attempts. If you did not register, ignore this email.");
        using var client = settings.CreateClient();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        await client.SendMailAsync(message, timeout.Token);
    }
}
