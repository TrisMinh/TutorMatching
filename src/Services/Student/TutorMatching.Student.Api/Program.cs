using TutorMatching.Student.Api.BusyTimes.Api;
using TutorMatching.Student.Api.Infrastructure.Persistence;
using TutorMatching.Student.Api.Profiles.Api;
using TutorMatching.Student.Api.Profiles.Application;
using StackExchange.Redis;
using TutorMatching.BuildingBlocks.Security;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Hosting;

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

app.Run();

public partial class Program;
