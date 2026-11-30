using TutorMatching.Scheduling.Api.Bookings.Domain;
using TutorMatching.Scheduling.Api.Bookings.Infrastructure.Messaging;
using TutorMatching.Scheduling.Api.Infrastructure.Persistence;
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

namespace TutorMatching.Scheduling.Tests;

public sealed class BookingSlotQueryTests
{
    [Fact]
    public async Task OnlyConfirmedBookingsOfRequestedTutorAndCurrentStudentBlockSearch()
    {
        await using var factory = new BookingSlotFactory(); using var client = factory.CreateClient();
        var student = Guid.NewGuid(); var tutor = Guid.NewGuid(); var otherTutor = Guid.NewGuid();
        var from = new DateTimeOffset(DateTimeOffset.UtcNow.AddDays(1).Date, TimeSpan.Zero);
        using (var scope=factory.Services.CreateScope())
        {
            var db=scope.ServiceProvider.GetRequiredService<SchedulingDbContext>();
            foreach(var (hour,teacher,learner,cancelled) in new[] {
                (9,tutor,Guid.NewGuid(),false), (10,tutor,student,true),
                (11,otherTutor,student,false), (12,otherTutor,Guid.NewGuid(),false) })
            {
                var booking=Booking.ConfirmFromHold(Guid.NewGuid(),Guid.NewGuid(),learner,teacher,Guid.NewGuid(),Guid.NewGuid(),
                    TimeSlot.Create(from.AddHours(hour),from.AddHours(hour+1)),from.AddDays(-1));
                if(cancelled) booking.Cancel(learner,"Cancelled test",from);
                db.Bookings.Add(booking);
            }
            await db.SaveChangesAsync();
        }
        Authenticate(client,factory,student);
        using var response=await client.PostAsJsonAsync("/internal/v1/slots/query",new{tutorIds=new[]{tutor},fromUtc=from,toUtc=from.AddDays(1)});
        Assert.Equal(HttpStatusCode.OK,response.StatusCode);
        var result=await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal([9],result.GetProperty("bookedSlots").EnumerateArray().Select(s=>s.GetProperty("startAtUtc").GetDateTimeOffset().Hour));
        Assert.Equal([11],result.GetProperty("studentSlots").EnumerateArray().Select(s=>s.GetProperty("startAtUtc").GetDateTimeOffset().Hour));
    }

    [Fact]
    public async Task RejectsReversedRangeAndUnauthenticatedCallers()
    {
        await using var factory = new BookingSlotFactory(); using var client = factory.CreateClient();
        var request = new {tutorIds=Array.Empty<Guid>(),fromUtc=DateTimeOffset.UtcNow,toUtc=DateTimeOffset.UtcNow.AddDays(-1)};
        using var anonymous=await client.PostAsJsonAsync("/internal/v1/slots/query",request);
        Assert.Equal(HttpStatusCode.Unauthorized,anonymous.StatusCode);
        Authenticate(client,factory,Guid.NewGuid());
        using var invalid=await client.PostAsJsonAsync("/internal/v1/slots/query",request);
        Assert.Equal(HttpStatusCode.BadRequest,invalid.StatusCode);
    }

    private static void Authenticate(HttpClient client, BookingSlotFactory factory, Guid user)
    {
        var config=factory.Services.GetRequiredService<IConfiguration>();
        var jwt=new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],
            [new Claim("sub",user.ToString()),new Claim("role","Student")],expires:DateTime.UtcNow.AddMinutes(5),
            signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:SigningKey"]!)),SecurityAlgorithms.HmacSha256));
        client.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer",new JwtSecurityTokenHandler().WriteToken(jwt));
    }
}

public sealed class BookingSlotFactory : WebApplicationFactory<Program>
{
    private readonly string database = Guid.NewGuid().ToString();
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureServices(services=>{
            var publisher=services.FirstOrDefault(s=>s.ImplementationType==typeof(OutboxPublisher));
            if(publisher is not null) services.Remove(publisher);
            services.RemoveAll<DbContextOptions<SchedulingDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<SchedulingDbContext>>();
            services.AddDbContext<SchedulingDbContext>(options=>options.UseInMemoryDatabase(database));
        });
    }
}
