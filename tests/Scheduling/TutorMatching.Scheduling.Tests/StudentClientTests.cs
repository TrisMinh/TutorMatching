using TutorMatching.Scheduling.Api.Bookings.Application.Ports;
using TutorMatching.Scheduling.Api.Bookings.Infrastructure.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
namespace TutorMatching.Scheduling.Tests;
public sealed class StudentClientTests
{
    [Fact]
    public async Task InternalLookupUsesScopedWorkloadIdentityInsteadOfCallerBearer()
    {
        var uid=Guid.NewGuid();
        var handler=new Handler(uid);
        using var http=new HttpClient(handler){BaseAddress=new Uri("http://student")};
        var configuration=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{
            ["Jwt:Issuer"]="test",["Jwt:Audience"]="test",["Jwt:SigningKey"]="test-signing-key-at-least-32-bytes-long"}).Build();
        var result=await new StudentClient(http,configuration).GetByUserIdAsync(uid,"Bearer regular-user-token",default);
        Assert.Equal(uid,result!.UserId);
        var token=new JwtSecurityTokenHandler().ReadJwtToken(handler.Token);
        Assert.Contains(token.Claims,c=>c.Type=="role"&&c.Value=="Service");
        Assert.Contains(token.Claims,c=>c.Type=="scope"&&c.Value=="student.profile");
    }
    private sealed class Handler(Guid uid):HttpMessageHandler
    {
        public string? Token {get;private set;}
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
        {
            Token=request.Headers.Authorization?.Parameter;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK){Content=JsonContent.Create(new StudentResult(Guid.NewGuid(),uid,"Student","UTC"))});
        }
    }
}
