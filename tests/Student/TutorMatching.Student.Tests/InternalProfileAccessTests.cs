using TutorMatching.Student.Api.Infrastructure.Persistence;
using TutorMatching.Student.Api.Profiles.Domain;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
namespace TutorMatching.Student.Tests;
public sealed class InternalProfileAccessTests
{
    [Theory]
    [InlineData("Student", "student.profile", HttpStatusCode.Forbidden)]
    [InlineData("Tutor", "student.profile", HttpStatusCode.Forbidden)]
    [InlineData("Service", "identity.directory", HttpStatusCode.Forbidden)]
    [InlineData("Service", "student.profile", HttpStatusCode.OK)]
    public async Task ProfileLookupRequiresScopedService(string role,string scope,HttpStatusCode expected)
    {
        await using var factory=new StudentFactory();
        using var client=factory.CreateClient();
        using var services=factory.Services.CreateScope();
        var db=services.ServiceProvider.GetRequiredService<StudentDbContext>();
        var uid=Guid.NewGuid();
        db.StudentProfiles.Add(StudentProfile.Create(uid,"Private Student",EducationLevel.Unspecified,"Private goal","Asia/Ho_Chi_Minh",DateTimeOffset.UtcNow));
        await db.SaveChangesAsync();
        var config=factory.Services.GetRequiredService<IConfiguration>();
        var token=new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],
            [new Claim("sub",Guid.NewGuid().ToString()),new Claim("role",role),new Claim("scope",scope)],
            expires:DateTime.UtcNow.AddMinutes(2),signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:SigningKey"]!)),SecurityAlgorithms.HmacSha256));
        client.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer",new JwtSecurityTokenHandler().WriteToken(token));
        var response=await client.GetAsync($"/internal/v1/students/by-user/{uid}");
        Assert.Equal(expected,response.StatusCode);
    }
    private sealed class StudentFactory:WebApplicationFactory<Program>
    {
        private readonly string database=Guid.NewGuid().ToString();
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(services=>{
                services.RemoveAll<DbContextOptions<StudentDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<StudentDbContext>>();
                services.AddDbContext<StudentDbContext>(o=>o.UseInMemoryDatabase(database));
            });
        }
    }
}
