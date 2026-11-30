using TutorMatching.Gateway.Search.Application;

using System.Net;
using System.Net.Http.Json;
using TutorMatching.Gateway;
namespace TutorMatching.Gateway.Tests;
public sealed class SearchBusyScheduleTests
{
    [Fact]
    public async Task ExternalBusyIntervalIsExcludedFromSuggestions()
    {
        var day=new DateTimeOffset(DateTimeOffset.UtcNow.Date.AddDays(2),TimeSpan.Zero);
        var handler=new ScheduleHandler(day,false);var service=new SearchCompositionService(new ClientFactory(handler),TimeProvider.System);
        var result=await service.SearchAsync(null,DateOnly.FromDateTime(day.UtcDateTime),"UTC",1,20,"Bearer test",CancellationToken.None);
        Assert.Single(result.Items); Assert.Single(result.Items[0].AvailableSlots);
        Assert.Equal(day.AddHours(12),result.Items[0].AvailableSlots[0].StartAtUtc);
        Assert.Equal(1,handler.BusyReads);
    }
    [Fact]
    public async Task BusyScheduleDependencyFailureDoesNotPretendStudentIsFree()
    {
        var day=new DateTimeOffset(DateTimeOffset.UtcNow.Date.AddDays(2),TimeSpan.Zero);
        var service=new SearchCompositionService(new ClientFactory(new ScheduleHandler(day,true)),TimeProvider.System);
        await Assert.ThrowsAsync<HttpRequestException>(()=>service.SearchAsync(null,DateOnly.FromDateTime(day.UtcDateTime),"UTC",1,20,"Bearer test",CancellationToken.None));
    }
    private sealed class ClientFactory(HttpMessageHandler handler):IHttpClientFactory
    {public HttpClient CreateClient(string name)=>new(handler,false){BaseAddress=new Uri("http://test")};}
    private sealed class ScheduleHandler(DateTimeOffset day,bool fail):HttpMessageHandler
    {
        public int BusyReads {get;private set;}
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
        {
            object payload;
            if(request.RequestUri!.AbsolutePath.EndsWith("busy-slots",StringComparison.Ordinal))
            {
                BusyReads++;if(fail)return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
                payload=new[]{new {startAtUtc=day.AddHours(10),endAtUtc=day.AddHours(12)}};
            }
            else if(request.Method==HttpMethod.Get)
                payload=new {items=new[]{new {id=Guid.NewGuid(),displayName="Tutor",bio="",experienceYears=1,subjects=Array.Empty<object>(),availability=new[]{new {startAtUtc=day.AddHours(10),endAtUtc=day.AddHours(13)}}}},total=1};
            else payload=new {bookedSlots=Array.Empty<object>(),studentSlots=Array.Empty<object>()};
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK){Content=JsonContent.Create(payload)});
        }
    }
}
