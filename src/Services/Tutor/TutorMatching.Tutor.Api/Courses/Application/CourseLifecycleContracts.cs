// Các kiểu dữ liệu phục vụ thay đổi trạng thái và thông báo vòng đời khóa học.

namespace TutorMatching.Tutor.Api.Courses.Application;
public sealed record CourseStatusInput(string Status, string? Reason, int Version);
