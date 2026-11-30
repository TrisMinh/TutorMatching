// Dữ liệu đầu vào cho giữ chỗ, xác nhận và truy vấn các khoảng booking.

using TutorMatching.BuildingBlocks.Scheduling;
using Npgsql;

namespace TutorMatching.Scheduling.Api.Bookings.Application;
public sealed record CreateHoldRequest(Guid TutorId, Guid SubjectId, DateTimeOffset StartAtUtc);
public sealed record ConfirmBookingRequest(Guid HoldId, string HoldToken);
public sealed record SlotQueryRequest(IReadOnlyCollection<Guid> TutorIds, DateTimeOffset FromUtc, DateTimeOffset ToUtc);
