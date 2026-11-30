using TutorMatching.Notification.Api.Infrastructure.Persistence;
using TutorMatching.Notification.Api.Messaging.Domain;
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
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
namespace TutorMatching.Notification.Tests;
public sealed class ConversationProfileTests
{
    [Theory]
    [InlineData("Student",false)]
    [InlineData("Tutor",false)]
    [InlineData("Student",true)]
    [InlineData("Tutor",true)]
    public async Task ReadsResolveCurrentPeerProfile(string role,bool list)
    {
        await using var factory=new ChatFactory();
        using var client=await factory.ClientAsync(role);
        var response=await client.GetAsync(list?"/api/v1/conversations/":$"/api/v1/conversations/{factory.Conversation.Id}");
        Assert.Equal(HttpStatusCode.OK,response.StatusCode);
        using var json=JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var row=list?json.RootElement.GetProperty("items")[0]:json.RootElement;
        Assert.Equal("Current "+(role=="Tutor"?"Student":"Tutor"),row.GetProperty("peerName").GetString());
    }
    [Fact]
    public async Task NewConversationUsesStudentProfileInsteadOfIdentitySnapshot()
    {
        await using var factory=new ChatFactory();
        using var client=await factory.ClientAsync("Student");
        using(var scope=factory.Services.CreateScope()) {
            var db=scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
            db.Conversations.RemoveRange(db.Conversations);await db.SaveChangesAsync();
        }
        var response=await client.PostAsJsonAsync("/api/v1/conversations/",new {tutorId=factory.Conversation.TutorId});
        Assert.Equal(HttpStatusCode.OK,response.StatusCode);
        using var verification=factory.Services.CreateScope();
        var saved=await verification.ServiceProvider.GetRequiredService<NotificationDbContext>().Conversations.SingleAsync();
        Assert.Equal("Current Student",saved.StudentName);
    }
    [Fact]
    public async Task ReadReturnsUnavailableWhenProfileDependencyFails()
    {
        await using var factory=new ChatFactory {FailProfiles=true};
        using var client=await factory.ClientAsync("Tutor");
        var response=await client.GetAsync($"/api/v1/conversations/{factory.Conversation.Id}");
        Assert.Equal(HttpStatusCode.ServiceUnavailable,response.StatusCode);
    }
    [Fact]
    public async Task StrangerCannotReadOrResolveConversation()
    {
        await using var factory=new ChatFactory {FailProfiles=true};
        using var client=await factory.ClientAsync("Tutor",stranger:true);
        var response=await client.GetAsync($"/api/v1/conversations/{factory.Conversation.Id}");
        Assert.Equal(HttpStatusCode.NotFound,response.StatusCode);
    }
    private sealed class ChatFactory:WebApplicationFactory<Program>
    {
        public bool FailProfiles {get;init;}
        public Conversation Conversation {get;}=new() {Id=Guid.NewGuid(),StudentUserId=Guid.NewGuid(),TutorUserId=Guid.NewGuid(),TutorId=Guid.NewGuid(),StudentName="Stale Student",TutorName="Stale Tutor",UpdatedAtUtc=DateTimeOffset.UtcNow};
        private readonly string database=Guid.NewGuid().ToString();
        public async Task<HttpClient> ClientAsync(string role,bool stranger=false)
        {
            var client=CreateClient();
            using var services=Services.CreateScope();
            var db=services.ServiceProvider.GetRequiredService<NotificationDbContext>();db.Conversations.Add(Conversation);await db.SaveChangesAsync();
            var config=Services.GetRequiredService<IConfiguration>();
            var uid=stranger?Guid.NewGuid():role=="Tutor"?Conversation.TutorUserId:Conversation.StudentUserId;
            var token=new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],[new Claim("sub",uid.ToString()),new Claim("role",role)],expires:DateTime.UtcNow.AddMinutes(2),signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:SigningKey"]!)),SecurityAlgorithms.HmacSha256));
            client.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer",new JwtSecurityTokenHandler().WriteToken(token));return client;
        }
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(services=>{
                services.RemoveAll<DbContextOptions<NotificationDbContext>>();services.RemoveAll<IDbContextOptionsConfiguration<NotificationDbContext>>();
                services.RemoveAll<IHostedService>();
                services.AddDbContext<NotificationDbContext>(o=>o.UseInMemoryDatabase(database));
                services.AddHttpClient<TutorMatching.BuildingBlocks.Security.AccountDirectoryClient>().ConfigurePrimaryHttpMessageHandler(()=>new ProfileHandler(this));
                services.AddHttpClient("tutor-reminders").ConfigurePrimaryHttpMessageHandler(()=>new ProfileHandler(this));
                services.AddHttpClient("student-profiles").ConfigurePrimaryHttpMessageHandler(()=>new ProfileHandler(this));
            });
        }
        private sealed class ProfileHandler(ChatFactory factory):HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
            {
                if(factory.FailProfiles)return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
                if(request.RequestUri!.AbsolutePath.Contains("/users/")) {
                    var isStudent=request.RequestUri.AbsolutePath.Contains(factory.Conversation.StudentUserId.ToString());
                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK){Content=JsonContent.Create(new TutorMatching.BuildingBlocks.Security.AccountDelivery(
                        isStudent?factory.Conversation.StudentUserId:factory.Conversation.TutorUserId,"name@example.com",true,new(),isStudent?"Student":"Tutor","Stale Identity"))});
                }
                var student=request.RequestUri!.AbsolutePath.Contains("students");
                var jwt=new JwtSecurityTokenHandler().ReadJwtToken(request.Headers.Authorization!.Parameter);
                Assert.Contains(jwt.Claims,c=>c.Type=="role"&&c.Value=="Service");
                Assert.Contains(jwt.Claims,c=>c.Type=="scope"&&c.Value==(student?"student.profile":"identity.directory"));
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK){Content=JsonContent.Create(new {id=factory.Conversation.TutorId,userId=student?factory.Conversation.StudentUserId:factory.Conversation.TutorUserId,displayName=student?"Current Student":"Current Tutor"})});
            }
        }
    }
}
