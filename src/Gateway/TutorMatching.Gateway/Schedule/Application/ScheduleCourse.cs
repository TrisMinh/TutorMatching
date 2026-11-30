using System.Net;

namespace TutorMatching.Gateway.Schedule.Application;

public sealed record ScheduleCourse(string Id,string Title,Guid TutorId,string Instructor,string Image,string Category,
    string Description,int Capacity,int Enrolled,ScheduleSession[] Sessions,string? Status);
