using TutorMatching.Gateway.Schedule.Api;
using TutorMatching.Gateway.Schedule.Application;
using TutorMatching.Gateway.Search.Api;
using TutorMatching.Gateway.Search.Application;

using TutorMatching.BuildingBlocks.Hosting;
using TutorMatching.Gateway;

var builder = WebApplication.CreateBuilder(args)
    .AddTutorMatchingApi("gateway");
builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
builder.Services.AddHttpClient("tutor", client => client.BaseAddress = new Uri(
    builder.Configuration["Services:Tutor"] ?? "http://tutor-service:8080"));
builder.Services.AddHttpClient("scheduling", client => client.BaseAddress = new Uri(
    builder.Configuration["Services:Scheduling"] ?? "http://scheduling-service:8080"));
builder.Services.AddHttpClient("student", client => {client.BaseAddress = new Uri(builder.Configuration["Services:Student"] ?? "http://student-service:8080"); client.Timeout = TimeSpan.FromSeconds(5);});
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<SearchCompositionService>();
builder.Services.AddScoped<ScheduleCompositionService>();
var app = builder.Build();

app.MapTutorMatchingDefaults();
app.MapGet("/", () => Results.Ok(new { service = "gateway", status = "ok" })).AllowAnonymous();
app.MapAvailableTutorSearch();
app.MapPersonalSchedule();
app.MapReverseProxy();

app.Run();

public partial class Program;
