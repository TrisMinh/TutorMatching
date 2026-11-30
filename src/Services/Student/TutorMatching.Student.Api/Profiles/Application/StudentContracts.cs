// Các kiểu dữ liệu đầu vào cho cập nhật hồ sơ và môn quan tâm.

using TutorMatching.Student.Api.Profiles.Domain;

namespace TutorMatching.Student.Api.Profiles.Application;
public sealed record StudentProfileRequest(string DisplayName, EducationLevel EducationLevel = EducationLevel.Unspecified, string LearningGoal = "", string Timezone = "Asia/Ho_Chi_Minh", string? AvatarUrl = null);
public sealed record SubjectInterestRequest(Guid SubjectId, int Priority);
