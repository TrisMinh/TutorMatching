using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
namespace TutorMatching.Tutor.Tests;
public class TutorInputApiTests
{
    [Theory]
    [InlineData(2001)]
    [InlineData(-1)]
    public async Task RejectsInvalidBioWithBadRequest(int length)
    {
        await using var factory=new CourseSlotFactory();using var client=factory.CreateClient();Authenticate(client,factory);
        using var response=await client.PutAsJsonAsync("/api/v1/tutors/me",new{displayName="Tutor",bio=length<0?null:new string('a',length),experienceYears=2});
        Assert.Equal(HttpStatusCode.BadRequest,response.StatusCode);
        Assert.Contains("Bio",await response.Content.ReadAsStringAsync());
    }
    private static void Authenticate(HttpClient client,CourseSlotFactory factory)
    {
        var config=factory.Services.GetRequiredService<IConfiguration>();
        var jwt=new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],[new Claim("sub",Guid.NewGuid().ToString()),new Claim("role","Tutor")],expires:DateTime.UtcNow.AddMinutes(5),signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:SigningKey"]!)),SecurityAlgorithms.HmacSha256));
        client.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer",new JwtSecurityTokenHandler().WriteToken(jwt));
    }
}
