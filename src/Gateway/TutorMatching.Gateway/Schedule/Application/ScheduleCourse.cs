// Dạng dữ liệu chung cho một khóa học hoặc booking trong lịch cá nhân tổng hợp.

using System.Net;

namespace TutorMatching.Gateway.Schedule.Application;

public sealed record ScheduleCourse(string Id,string Title,Guid TutorId,string Instructor,string Image,string Category,
    string Description,int Capacity,int Enrolled,ScheduleSession[] Sessions,string? Status);
