// Khoảng thời gian còn khả dụng được trả về cho giao diện chọn giờ học.

namespace TutorMatching.Gateway.Search.Domain;

public sealed record AvailableSlot(DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc);
