// Dữ liệu hồ sơ học sinh tối thiểu mà Scheduling cần từ Student.

namespace TutorMatching.Scheduling.Api.Bookings.Application.Ports;

public sealed record StudentResult(Guid Id, Guid UserId, string DisplayName, string Timezone, string? AvatarUrl = null,string? EducationLevel=null,string? LearningGoal=null);
