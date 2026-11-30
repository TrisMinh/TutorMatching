// Tên môn học dùng để đặt tiêu đề buổi học riêng trên lịch cá nhân.

using System.Net;

namespace TutorMatching.Gateway.Schedule.Application;

public sealed record ScheduleSubject(Guid Id,string Name);
