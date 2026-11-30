// Kiểm tra buổi học/người nhận và tùy chọn tài khoản trước khi gửi email nhắc lịch qua SMTP.

using TutorMatching.Notification.Api.Infrastructure.Persistence;
using TutorMatching.Notification.Api.Reminders.Application;
using TutorMatching.BuildingBlocks.Email;
using System.Net;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;

namespace TutorMatching.Notification.Api.Reminders.Infrastructure.Email;

public sealed class SmtpEmailSender(IConfiguration configuration,
    TutorMatching.BuildingBlocks.Security.AccountDirectoryClient directory, NotificationDbContext db,
    IHttpClientFactory clients, TimeProvider clock) : IEmailSender
{
    public async Task SendReminderAsync(Guid recipientUserId, Guid bookingId, CancellationToken cancellationToken)
    {
        var account = await directory.GetAsync(recipientUserId, cancellationToken);
        if (account is null || !account.Active || !account.Settings.EmailReminders) throw new ReminderSuppressedException();
        var isCourse = await db.ReminderSchedules.AnyAsync(r => r.BookingId == bookingId && r.RecipientUserId == recipientUserId && r.ReminderType == "CourseOneHour", cancellationToken);
        var target = isCourse ? $"/internal/v1/course-reminders/{bookingId}?recipient={recipientUserId}" : $"/internal/v1/reminders/{bookingId}";
        using var request = new HttpRequestMessage(HttpMethod.Get, target);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",
            TutorMatching.BuildingBlocks.Security.AccountDirectoryClient.CreateToken(configuration, "reminders.read"));
        using var response = await clients.CreateClient(isCourse ? "tutor-reminders" : "scheduling-reminders").SendAsync(request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound) throw new ReminderSuppressedException();
        response.EnsureSuccessStatusCode();
        var details = await response.Content.ReadFromJsonAsync<ReminderDetails>(cancellationToken) ?? throw new InvalidOperationException("Missing reminder context.");
        if (!details.Active || details.StartAtUtc <= clock.GetUtcNow() || (!isCourse && details.StudentUserId != recipientUserId && details.TutorUserId != recipientUserId)) throw new ReminderSuppressedException();
        var zone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
        var start = TimeZoneInfo.ConvertTime(details.StartAtUtc, zone);
        var end = TimeZoneInfo.ConvertTime(details.EndAtUtc, zone);
        var origin = configuration["Frontend:Origin"] ?? "http://localhost:3000";
        var link = origin.TrimEnd('/') + "/" + (account.Role == "Tutor" ? "tutor" : "student") + "/dashboard";
        var email = SmtpSettings.FromConfiguration(configuration);
        using var message = new MailMessage(
            email.From,
            account.Email,
            "Upcoming lesson: " + details.Title,
            $"{details.Title}\n{start:dd MMM yyyy, HH:mm} – {end:HH:mm} (GMT+07:00 Vietnam)\nYour lesson starts soon. View your schedule: {link}\nManage email reminders in Settings.");
        using var client = email.CreateClient();

        await client.SendMailAsync(message, cancellationToken);
    }
}
