// Hợp đồng gửi mã xác minh; lớp nghiệp vụ không cần biết chi tiết SMTP.

namespace TutorMatching.Identity.Api.Verification.Application;

public interface IVerificationEmailSender
{
    Task SendAsync(string email, string code, CancellationToken cancellationToken);
}
