// Khởi động Identity: PostgreSQL, hash mật khẩu, cấp token, gửi mã email và các API tài khoản.

using TutorMatching.Identity.Api.Accounts.Api;
using TutorMatching.Identity.Api.Authentication.Api;
using TutorMatching.Identity.Api.Authentication.Infrastructure.Security;
using TutorMatching.Identity.Api.Infrastructure.Persistence;
using TutorMatching.Identity.Api.Verification.Api;
using TutorMatching.Identity.Api.Verification.Application;
using TutorMatching.Identity.Api.Verification.Infrastructure.Email;
using TutorMatching.BuildingBlocks.Email;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Hosting;
using TutorMatching.BuildingBlocks.Security;

// Tạo ứng dụng và đăng ký các dependency; các thành phần được lấy qua DI khi xử lý request.
var builder = WebApplication.CreateBuilder(args)
    .AddTutorMatchingApi("identity");
_ = SmtpSettings.FromConfiguration(builder.Configuration);

builder.Services.AddDbContext<IdentityDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IdentityDb")
        ?? "Host=localhost;Port=54321;Database=identity_db;Username=identity_app;Password=identity_dev"));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IVerificationEmailSender, VerificationEmailSender>();
builder.Services.AddScoped<EmailVerificationService>();
builder.Services.AddSingleton<IPasswordHasher<string>, PasswordHasher<string>>();
builder.Services.AddScoped(provider => new TokenService(
    builder.Configuration.GetRequiredSection(JwtOptions.SectionName).Get<JwtOptions>()
        ?? throw new InvalidOperationException("JWT configuration is missing."),
    provider.GetRequiredService<TimeProvider>()));

builder.Services.AddDependencyReadiness("database",(sp,ct)=>sp.GetRequiredService<IdentityDbContext>().Database.CanConnectAsync(ct));
// Hoàn tất đăng ký, tạo ứng dụng rồi bật middleware và ánh xạ các nhóm API.
var app = builder.Build();

app.MapTutorMatchingDefaults();
app.MapAuthEndpoints();
app.MapEmailVerificationEndpoints();
app.MapAccountEndpoints();
app.MapGet("/", () => Results.Ok(new { service = "identity", status = "ok" })).AllowAnonymous();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.MigrateAsync();
    }
}

// Bắt đầu nhận request và chạy các background service đã đăng ký.
app.Run();

public partial class Program;
