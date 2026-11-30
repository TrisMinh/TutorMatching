// Kết quả Tutor trả khi kiểm tra môn dạy và thời gian khả dụng.

namespace TutorMatching.Scheduling.Api.Bookings.Application.Ports;

public sealed record TutorAvailabilityResult(bool Valid, Guid TutorId, Guid TutorUserId);
