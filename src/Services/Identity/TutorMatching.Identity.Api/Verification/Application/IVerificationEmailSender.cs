namespace TutorMatching.Identity.Api.Verification.Application;

public interface IVerificationEmailSender
{
    Task SendAsync(string email, string code, CancellationToken cancellationToken);
}
