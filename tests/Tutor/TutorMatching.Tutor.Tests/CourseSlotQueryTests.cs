using TutorMatching.Tutor.Api.Courses.Domain;
using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace TutorMatching.Tutor.Tests;

public sealed class CourseSlotQueryTests
{
    [Fact]
    public async Task OnlyActiveTutorSessionsAndCurrentStudentsActiveEnrollmentsBlockSearch()
    {
        await using var factory = new CourseSlotFactory();
        using var client = factory.CreateClient();
        var student = Guid.NewGuid(); var tutor = Guid.NewGuid(); var otherTutor = Guid.NewGuid();
        var day = DateTimeOffset.UtcNow.AddDays(1).Date;
        var from = new DateTimeOffset(day, TimeSpan.Zero);
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TutorDbContext>();
            foreach (var (hour, teacher, status, learner, withdrawn) in new[] {
                (9, tutor, "Open", Guid.NewGuid(), false),
                (10, tutor, "Cancelled", student, false),
                (11, otherTutor, "Open", student, true),
                (12, otherTutor, "Open", student, false),
                (13, otherTutor, "Open", Guid.NewGuid(), false),
                (14, otherTutor, "Closed", student, false) })
            {
                var id = Guid.NewGuid().ToString();
                db.Courses.Add(new Course { Id=id, TutorId=teacher, Status=status,
                    Sessions=[new() {Id=Guid.NewGuid(),CourseId=id,StartAtUtc=from.AddHours(hour),EndAtUtc=from.AddHours(hour+1)}],
                    Enrollments=[new() {CourseId=id,StudentUserId=learner,WithdrawnAtUtc=withdrawn?from:null}] });
            }
            await db.SaveChangesAsync();
        }
        Authenticate(client, factory, student);
        using var response = await client.PostAsJsonAsync("/internal/v1/course-slots/query", new {tutorIds=new[]{tutor},fromUtc=from,toUtc=from.AddDays(1)});
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal([9], result.GetProperty("bookedSlots").EnumerateArray().Select(s=>s.GetProperty("startAtUtc").GetDateTimeOffset().Hour));
        Assert.Equal([12,14], result.GetProperty("studentSlots").EnumerateArray().Select(s=>s.GetProperty("startAtUtc").GetDateTimeOffset().Hour).Order());
        Authenticate(client, factory, Guid.NewGuid());
        using var outsider = await client.PostAsJsonAsync("/internal/v1/course-slots/query", new {tutorIds=Array.Empty<Guid>(),fromUtc=from,toUtc=from.AddDays(1)});
        var other = await outsider.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Empty(other.GetProperty("studentSlots").EnumerateArray());
    }

    [Fact]
    public async Task RejectsReversedRangeAndUnauthenticatedCallers()
    {
        await using var factory = new CourseSlotFactory(); using var client = factory.CreateClient();
        var request = new {tutorIds=Array.Empty<Guid>(),fromUtc=DateTimeOffset.UtcNow,toUtc=DateTimeOffset.UtcNow.AddDays(-1)};
        using var anonymous=await client.PostAsJsonAsync("/internal/v1/course-slots/query",request);
        Assert.Equal(HttpStatusCode.Unauthorized,anonymous.StatusCode);
        Authenticate(client,factory,Guid.NewGuid());
        using var invalid=await client.PostAsJsonAsync("/internal/v1/course-slots/query",request);
        Assert.Equal(HttpStatusCode.BadRequest,invalid.StatusCode);
    }

    private static void Authenticate(HttpClient client, CourseSlotFactory factory, Guid user)
    {
        var config=factory.Services.GetRequiredService<IConfiguration>();
        var jwt=new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],
            [new Claim("sub",user.ToString()),new Claim("role","Student")],expires:DateTime.UtcNow.AddMinutes(5),
            signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:SigningKey"]!)),SecurityAlgorithms.HmacSha256));
        client.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer",new JwtSecurityTokenHandler().WriteToken(jwt));
    }
}

public sealed class CourseSlotFactory : WebApplicationFactory<Program>
{
    private readonly string database = Guid.NewGuid().ToString();
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureServices(services=>{
            services.RemoveAll<DbContextOptions<TutorDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<TutorDbContext>>();
            services.AddDbContext<TutorDbContext>(options=>options.UseInMemoryDatabase(database));
        });
    }
}
