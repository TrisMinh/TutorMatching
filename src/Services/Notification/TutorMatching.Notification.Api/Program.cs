// Khởi động Notification: PostgreSQL, RabbitMQ consumer, API chat/thông báo và worker nhắc lịch.

using TutorMatching.Notification.Api.Infrastructure.Persistence;
using TutorMatching.Notification.Api.Messaging.Api;
using TutorMatching.Notification.Api.Notifications.Api;
using TutorMatching.Notification.Api.Notifications.Infrastructure.Messaging;
using TutorMatching.Notification.Api.Reminders.Application;
using TutorMatching.Notification.Api.Reminders.Infrastructure.Email;
using TutorMatching.Notification.Api.Reminders.Infrastructure.Workers;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using TutorMatching.BuildingBlocks.Email;
using TutorMatching.BuildingBlocks.Security;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Hosting;

// Tạo ứng dụng và đăng ký các dependency; các thành phần được lấy qua DI khi xử lý request.
var builder = WebApplication.CreateBuilder(args)
    .AddTutorMatchingApi("notification");
_ = SmtpSettings.FromConfiguration(builder.Configuration);
builder.Services.AddDbContext<NotificationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("NotificationDb")
        ?? "Host=localhost;Port=54325;Database=notification_db;Username=notification_app;Password=notification_dev"));
builder.Services.AddSingleton(TimeProvider.System);
 builder.Services.AddHttpClient<AccountDirectoryClient>(client => {
     client.BaseAddress = new Uri(builder.Configuration["Services:Identity"] ?? "http://identity-service:8080");
     client.Timeout = TimeSpan.FromSeconds(5);
 });
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddHostedService<BookingEventConsumer>();
builder.Services.AddSingleton<ProcessDueReminders>();
builder.Services.AddHostedService<ReminderWorker>();
builder.Services.AddHostedService<CourseReminderSync>();
builder.Services.AddHttpClient("student-profiles", client => { client.BaseAddress = new Uri(builder.Configuration["Services:Student"] ?? "http://student-service:8080"); client.Timeout = TimeSpan.FromSeconds(5); });
builder.Services.AddHttpClient("tutor-reminders", client => { client.BaseAddress = new Uri(builder.Configuration["Services:Tutor"] ?? "http://tutor-service:8080"); client.Timeout = TimeSpan.FromSeconds(5); });
builder.Services.AddHttpClient("scheduling-reminders", client => { client.BaseAddress = new Uri(builder.Configuration["Services:Scheduling"] ?? "http://scheduling-service:8080"); client.Timeout = TimeSpan.FromSeconds(5); });
builder.Services.AddDependencyReadiness("database",(sp,ct)=>sp.GetRequiredService<NotificationDbContext>().Database.CanConnectAsync(ct));
builder.Services.AddRateLimiter(options => options.AddPolicy("messaging", context => RateLimitPartition.GetFixedWindowLimiter(
    context.User.FindFirst("sub")?.Value ?? context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
    _ => new FixedWindowRateLimiterOptions {PermitLimit=60,Window=TimeSpan.FromMinutes(1),QueueLimit=0,AutoReplenishment=true})));
// Hoàn tất đăng ký, tạo ứng dụng rồi bật middleware và ánh xạ các nhóm API.
var app = builder.Build();

app.MapTutorMatchingDefaults();
app.MapNotificationEndpoints();
app.MapConversationEndpoints();
app.MapGet("/", () => Results.Ok(new { service = "notification", status = "ok" })).AllowAnonymous();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.MigrateAsync();
    }
}

// Bắt đầu nhận request và chạy các background service đã đăng ký.
app.Run();

public partial class Program;
