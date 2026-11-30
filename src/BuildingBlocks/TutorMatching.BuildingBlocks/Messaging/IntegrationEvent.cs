namespace TutorMatching.BuildingBlocks.Messaging;

// Phong bì sự kiện giữa các service: ID chống xử lý lặp, loại/phiên bản sự kiện và dữ liệu Payload.
// CorrelationId liên kết luồng xử lý; CausationId chỉ sự kiện nguyên nhân nếu có.
public sealed record IntegrationEvent<TPayload>(
    Guid EventId,
    string EventType,
    int EventVersion,
    DateTimeOffset OccurredAtUtc,
    Guid CorrelationId,
    Guid? CausationId,
    TPayload Payload);

