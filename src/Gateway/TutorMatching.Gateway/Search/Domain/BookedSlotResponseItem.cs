// Khoảng giờ đã bị chiếm dụng của một gia sư dùng trong phép tổng hợp lịch.

namespace TutorMatching.Gateway.Search.Domain;

public sealed record BookedSlotResponseItem(Guid TutorId, DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc);
