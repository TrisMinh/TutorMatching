// Khởi động Student: hồ sơ/lịch bận, PostgreSQL, HTTP clients và cơ chế phối hợp ghi lịch.

using TutorMatching.Student.Api.BusyTimes.Api;
using TutorMatching.Student.Api.Infrastructure.Persistence;
using TutorMatching.Student.Api.Profiles.Api;
using TutorMatching.Student.Api.Profiles.Application;
using StackExchange.Redis;
using TutorMatching.BuildingBlocks.Security;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Hosting;

// Tạo ứng dụng và đăng ký các dependency; các thành phần được lấy qua DI khi xử lý request.
var builder = WebApplication.CreateBuilder(args)
    .AddTutorMatchingApi("student");
builder.Services.AddDbContext<StudentDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("StudentDb")
        ?? "Host=localhost;Port=54323;Database=student_db;Username=student_app;Password=student_dev"));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis") ?? "redis:6379,abortConnect=false"));
builder.Services.AddHttpClient();
builder.Services.AddHttpClient<AccountDirectoryClient>(client => {
    client.BaseAddress = new Uri(builder.Configuration["Services:Identity"] ?? "http://identity-service:8080");
    client.Timeout = TimeSpan.FromSeconds(5);
});
builder.Services.AddScoped<StudentProfileBootstrap>();
builder.Services.AddDependencyReadiness("database",(sp,ct)=>sp.GetRequiredService<StudentDbContext>().Database.CanConnectAsync(ct));
// Hoàn tất đăng ký, tạo ứng dụng rồi bật middleware và ánh xạ các nhóm API.
var app = builder.Build();

app.MapTutorMatchingDefaults();
if (app.Configuration.GetValue("Scheduling:UseWriteLock", true)) app.UseScheduleWriteLock();
app.MapStudentEndpoints();
app.MapBusySchedule();
app.MapGet("/", () => Results.Ok(new { service = "student", status = "ok" })).AllowAnonymous();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<StudentDbContext>();
    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.MigrateAsync();
    }
}

// Bắt đầu nhận request và chạy các background service đã đăng ký.
app.Run();

public partial class Program;
