// Khoảng thời gian bắt đầu/kết thúc ở UTC dùng khi trao đổi dữ liệu lịch.

namespace TutorMatching.Gateway.Search.Domain;

public sealed record AvailabilityWindowResponse(DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc);
