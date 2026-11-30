using TutorMatching.Gateway.Schedule.Application;

using System.Net;
using System.Net.Http.Json;
using TutorMatching.Gateway;
namespace TutorMatching.Gateway.Tests;

public sealed class ScheduleCompositionTests
{
    private static readonly Guid TutorId=Guid.NewGuid(),SubjectId=Guid.NewGuid();
    private static readonly DateTimeOffset Start=new(2026,12,10,9,0,0,TimeSpan.Zero);
    [Fact]
    public async Task CombinesOwnedSourcesEnrichesNamesAndExcludesCancelledAndOutsideRange()
    {
        var handler=new Sources();
        var result=await new ScheduleCompositionService(new Factory(handler)).ReadAsync("Bearer owner",Start,Start.AddHours(4),default);
        Assert.Equal(2,result.Count);
        Assert.StartsWith("booking:",result[0].Id);
        Assert.Equal("Lan",result[0].Instructor);
        Assert.Equal("Mathematics lesson",result[0].Title);
        Assert.Equal("course",result[1].Id);
        Assert.Single(result[1].Sessions);
        Assert.All(handler.Headers,value=>Assert.Equal("Bearer owner",value));
        Assert.Single(handler.Paths,p=>p.StartsWith("/api/v1/tutors/",StringComparison.Ordinal));
    }
    [Fact]
    public async Task EmptyOwnedSchedulesDoNotFetchPublicProfiles()
    {
        var handler=new Sources {Empty=true};
        var result=await new ScheduleCompositionService(new Factory(handler)).ReadAsync("Bearer owner",null,null,default);
        Assert.Empty(result);Assert.Equal(2,handler.Paths.Count);
    }
    [Fact]
    public async Task DependencyFailureDoesNotReturnMisleadingEmptySchedule()
    {
        var handler=new Sources {Fail=true};
        await Assert.ThrowsAsync<HttpRequestException>(()=>new ScheduleCompositionService(new Factory(handler)).ReadAsync("Bearer owner",null,null,default));
    }
    private sealed class Factory(HttpMessageHandler handler):IHttpClientFactory
    {public HttpClient CreateClient(string name)=>new(handler,false){BaseAddress=new Uri("http://source")};}
    private sealed class Sources:HttpMessageHandler
    {
        public bool Empty {get;init;} public bool Fail {get;init;}
        public List<string> Headers {get;}=[];public List<string> Paths {get;}=[];
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
        {
            var path=request.RequestUri!.AbsolutePath;Paths.Add(path);Headers.Add(request.Headers.Authorization!.ToString());
            if(Fail&&path.Contains("bookings"))return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
            object payload=path switch
            {
                "/api/v1/courses/mine"=>Empty?Array.Empty<ScheduleCourse>():new[]{
                    new ScheduleCourse("course","Class",TutorId,"Lan","","Group","",5,1,[new(Guid.NewGuid(),Start.AddHours(2),Start.AddHours(3)),new(Guid.NewGuid(),Start.AddDays(2),Start.AddDays(2).AddHours(1))],"Open"),
                    new ScheduleCourse("cancelled","Cancelled",TutorId,"Lan","","Group","",5,1,[new(Guid.NewGuid(),Start,Start.AddHours(1))],"Cancelled")},
                "/api/v1/bookings"=>Empty?Array.Empty<ScheduleBooking>():new[]{new ScheduleBooking(Guid.NewGuid(),TutorId,SubjectId,Start,Start.AddHours(1),"Confirmed"),new ScheduleBooking(Guid.NewGuid(),TutorId,SubjectId,Start.AddHours(1),Start.AddHours(2),"Cancelled")},
                "/api/v1/subjects"=>new[]{new ScheduleSubject(SubjectId,"Mathematics")},
                _=>new ScheduleTutor(TutorId,"Lan",null)
            };
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK){Content=JsonContent.Create(payload)});
        }
    }
}
