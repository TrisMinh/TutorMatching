// Hợp đồng dữ liệu tạo/sửa khóa học và các buổi học.

using TutorMatching.BuildingBlocks.Scheduling;

namespace TutorMatching.Tutor.Api.Courses.Application;
public sealed record BookingSlot(string Status, DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc);
public sealed record EnrollmentStudent(string DisplayName, string? AvatarUrl = null);
public sealed record CourseInput(string Title, string Image, string Category, string Description, int Capacity, List<CourseSessionInput> Sessions, int? Version = null);
public sealed record CourseSessionInput(DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc);
