using TutorMatching.Student.Api.Infrastructure.Persistence;
using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace TutorMatching.Student.Tests;
public sealed class BusyScheduleTests
{
    [Fact]
    public async Task OwnBusyTimeRepeatsAndOtherStudentCannotReadOrDeleteIt()
    {
        await using var app = new BusyFactory(); using var owner = app.CreateClient(); using var other = app.CreateClient();
        Authenticate(owner, app, Guid.NewGuid()); Authenticate(other, app, Guid.NewGuid());
        var start = DateTime.SpecifyKind(DateTimeOffset.UtcNow.Date.AddDays(1).AddHours(10), DateTimeKind.Utc);
        using var created = await owner.PostAsJsonAsync("/api/v1/students/me/busy-times", new {label="School",startAtUtc=start,endAtUtc=start.AddHours(2),repeatWeeks=3});
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var row = await created.Content.ReadFromJsonAsync<JsonElement>(); var id=row.GetProperty("id").GetGuid();
        var from = Uri.EscapeDataString(new DateTimeOffset(start,TimeSpan.Zero).AddDays(7).ToString("O"));
        var to = Uri.EscapeDataString(new DateTimeOffset(start,TimeSpan.Zero).AddDays(8).ToString("O"));
        var slots=await owner.GetFromJsonAsync<JsonElement>($"/api/v1/students/me/busy-slots?fromUtc={from}&toUtc={to}");
        Assert.Equal(1,slots.GetArrayLength());
        Assert.Equal(start.AddDays(7),slots[0].GetProperty("startAtUtc").GetDateTimeOffset().UtcDateTime);
        Assert.Equal(0,(await other.GetFromJsonAsync<JsonElement>("/api/v1/students/me/busy-times")).GetArrayLength());
        using var forbidden=await other.DeleteAsync($"/api/v1/students/me/busy-times/{id}");Assert.Equal(HttpStatusCode.NotFound,forbidden.StatusCode);
        using var deleted=await owner.DeleteAsync($"/api/v1/students/me/busy-times/{id}");Assert.Equal(HttpStatusCode.NoContent,deleted.StatusCode);
        Assert.Equal(0,(await owner.GetFromJsonAsync<JsonElement>("/api/v1/students/me/busy-times")).GetArrayLength());
    }
    [Fact]
    public async Task RejectsAnonymousAndInvalidRanges()
    {
        await using var app = new BusyFactory();using var client=app.CreateClient();
        using var anonymous=await client.GetAsync("/api/v1/students/me/busy-times");Assert.Equal(HttpStatusCode.Unauthorized,anonymous.StatusCode);
        Authenticate(client,app,Guid.NewGuid());var now=DateTimeOffset.UtcNow;
        using var invalid=await client.PostAsJsonAsync("/api/v1/students/me/busy-times",new {label="School",startAtUtc=now,endAtUtc=now,repeatWeeks=0});
        Assert.Equal(HttpStatusCode.BadRequest,invalid.StatusCode);
    }
    private static void Authenticate(HttpClient client,BusyFactory app,Guid user)
    {
        var config=app.Services.GetRequiredService<IConfiguration>();
        var jwt=new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],[new Claim("sub",user.ToString()),new Claim("role","Student")],expires:DateTime.UtcNow.AddMinutes(5),signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:SigningKey"]!)),SecurityAlgorithms.HmacSha256));
        client.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer",new JwtSecurityTokenHandler().WriteToken(jwt));
    }
}
public sealed class BusyFactory:WebApplicationFactory<Program>
{
    private readonly string database=Guid.NewGuid().ToString();
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string,string?> { ["Scheduling:UseWriteLock"] = "false" }));
        builder.ConfigureServices(services=>{
            services.RemoveAll<DbContextOptions<StudentDbContext>>();services.RemoveAll<IDbContextOptionsConfiguration<StudentDbContext>>();
            services.AddDbContext<StudentDbContext>(o=>o.UseInMemoryDatabase(database));
        });
    }
}
