// Thông tin gia sư cần để bổ sung tên và ảnh vào booking trên lịch cá nhân.

using System.Net;

namespace TutorMatching.Gateway.Schedule.Application;

public sealed record ScheduleTutor(Guid Id,string DisplayName,string? AvatarUrl);
