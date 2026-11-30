// Kết quả tạo hold: có thành công không, thông tin hold và token thô trả cho người đặt.

namespace TutorMatching.Scheduling.Api.Bookings.Application.Ports;

public sealed record HoldCreationResult(bool Created, BookingHold? Hold, string? HoldToken);
