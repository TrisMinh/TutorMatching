// Khởi động Tutor: hồ sơ gia sư, môn học, khóa học, PostgreSQL và các kết nối liên dịch vụ.

using TutorMatching.Tutor.Api.Subjects.Api;
using TutorMatching.Tutor.Api.Courses.Api;
using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.Tutor.Api.Profiles.Api;
using TutorMatching.Tutor.Api.Subjects.Domain;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Hosting;

// Tạo ứng dụng và đăng ký các dependency; các thành phần được lấy qua DI khi xử lý request.
var builder = WebApplication.CreateBuilder(args)
    .AddTutorMatchingApi("tutor");
builder.Services.AddDbContext<TutorDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TutorDb")
        ?? "Host=localhost;Port=54322;Database=tutor_db;Username=tutor_app;Password=tutor_dev"));
builder.Services.AddSingleton(TimeProvider.System);
 builder.Services.AddHttpClient<AccountDirectoryClient>(client => {
     client.BaseAddress = new Uri(builder.Configuration["Services:Identity"] ?? "http://identity-service:8080");
     client.Timeout = TimeSpan.FromSeconds(5);
 });
builder.Services.AddHttpClient();
builder.Services.AddHttpClient<StudentBusyClient>(client=>{client.BaseAddress=new Uri(builder.Configuration["Services:Student"]??"http://student-service:8080");client.Timeout=TimeSpan.FromSeconds(5);});
builder.Services.AddHttpClient("student",client=>client.BaseAddress=new Uri(builder.Configuration["Services:Student"]??"http://student-service:8080"));
builder.Services.AddHttpClient("scheduling",client=>client.BaseAddress=new Uri(builder.Configuration["Services:Scheduling"]??"http://scheduling-service:8080"));
builder.Services.AddSingleton<StackExchange.Redis.IConnectionMultiplexer>(_=>StackExchange.Redis.ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis")??"redis:6379,abortConnect=false"));
builder.Services.AddDependencyReadiness("database",(sp,ct)=>sp.GetRequiredService<TutorDbContext>().Database.CanConnectAsync(ct));
builder.Services.AddDependencyReadiness("redis",async(sp,ct)=>{await sp.GetRequiredService<StackExchange.Redis.IConnectionMultiplexer>().GetDatabase().PingAsync().WaitAsync(ct);return true;});
// Hoàn tất đăng ký, tạo ứng dụng rồi bật middleware và ánh xạ các nhóm API.
var app = builder.Build();

app.MapTutorMatchingDefaults();
app.UseScheduleWriteLock();
app.Use(async(context,next)=>{
    try { await next(context); }
    catch(Microsoft.EntityFrameworkCore.DbUpdateException ex) when(ex.InnerException is Npgsql.PostgresException {SqlState:"40001" or "23505"}) {
        context.Response.StatusCode=409;await context.Response.WriteAsJsonAsync(new{error="Schedule changed concurrently. Refresh and retry."});
    }
    catch(Npgsql.PostgresException ex) when(ex.SqlState=="40001") {
        context.Response.StatusCode=409;await context.Response.WriteAsJsonAsync(new{error="Schedule changed concurrently. Refresh and retry."});
    }
});
app.MapTutorEndpoints();
app.MapSubjectEndpoints();
app.MapCourseEndpoints();
app.MapGet("/", () => Results.Ok(new { service = "tutor", status = "ok" })).AllowAnonymous();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TutorDbContext>();
    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.MigrateAsync();
        var catalog = new (string Code, string Name)[]
        {
            ("CHEMISTRY", "Chemistry"), ("BIOLOGY", "Biology"), ("IELTS", "IELTS Preparation"),
            ("PROGRAMMING", "Programming"), ("WEB", "Web Development"), ("UX", "UX Research"),
            ("UI", "User Interface Design"), ("FIGMA", "Figma and Prototyping"),
            ("PHOTOGRAPHY", "Photography"), ("DESIGN", "Design Foundations"),
            ("TYPOGRAPHY", "Typography"), ("PORTFOLIO", "Portfolio Development")
        };
        var existingCodes = await dbContext.Subjects.Select(subject => subject.Code).ToListAsync();
        foreach (var (code, name) in catalog)
            if (!existingCodes.Contains(code, StringComparer.OrdinalIgnoreCase))
                dbContext.Subjects.Add(TutorMatching.Tutor.Api.Subjects.Domain.Subject.Create(code, name, DateTimeOffset.UtcNow));
        await dbContext.SaveChangesAsync();
    }
}

// Bắt đầu nhận request và chạy các background service đã đăng ký.
app.Run();

public partial class Program;
