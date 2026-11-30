// Hàm hỗ trợ kiểm lịch bận, xác minh hold thuộc chủ sở hữu, đọc định danh và chuẩn hóa response.

using TutorMatching.Scheduling.Api.Bookings.Application.Ports;
using TutorMatching.Scheduling.Api.Bookings.Domain;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using System.Security.Cryptography;
using Npgsql;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Scheduling.Api.Bookings.Application;
public static partial class BookingHandlers
{
    private static readonly Action<ILogger, Exception?> LogCleanupFailure = LoggerMessage.Define(LogLevel.Warning, new EventId(1201, "HoldCleanup"), "Booking committed; temporary hold cleanup will expire by TTL.");
    // Đối chiếu buổi học với lịch bận Student; lỗi lấy lịch trả 503 thay vì coi như không bận.
    private static async Task<ApplicationResult?> CheckBusyAsync(StudentBusyClient client, DateTimeOffset from, DateTimeOffset to, string authorization, CancellationToken ct)
    {
        try
        {
            var slots = await client.GetSlotsAsync(from, to, authorization, ct);
            return slots.Any(s => s.StartAtUtc < to && from < s.EndAtUtc) ? ApplicationResult.Conflict(new { error = "This lesson overlaps your personal busy schedule." }) : null;
        }
        catch (HttpRequestException)
        {
            return ApplicationResult.Problem(statusCode: 503, title: "Your busy schedule could not be checked. Please retry.");
        }
        catch (OperationCanceledException)when (!ct.IsCancellationRequested)
        {
            return ApplicationResult.Problem(statusCode: 503, title: "Your busy schedule could not be checked. Please retry.");
        }
    }

    // Đọc hold, kiểm tra chủ sở hữu và so sánh hash token trước khi cho phép xác nhận/giải phóng.
    private static async Task<BookingHold?> ValidOwnedHoldAsync(Guid holdId, string rawToken, Guid ownerUserId, IBookingHoldStore holdStore, CancellationToken cancellationToken)
    {
        var hold = await holdStore.GetAsync(holdId, cancellationToken);
        if (hold is null || hold.StudentUserId != ownerUserId)
        {
            return null;
        }

        var supplied = Convert.FromHexString(HoldToken.Hash(rawToken));
        var expected = Convert.FromHexString(hold.TokenHash);
        return CryptographicOperations.FixedTimeEquals(supplied, expected) ? hold : null;
    }

    private static Guid GetUserId(ClaimsPrincipal principal) => Guid.TryParse(principal.FindFirstValue("sub"), out var userId) ? userId : throw new InvalidOperationException("Authenticated token does not contain a valid subject.");
    // Dùng mã tracking GUID của request nếu hợp lệ, nếu không thì tạo mã mới.
    private static Guid GetCorrelationId(CallerContext context) => Guid.TryParse(context.CorrelationId, out var value) ? value : Guid.NewGuid();
    // Chọn dữ liệu booking và chính sách hủy để trả cho giao diện.
    private static object ToResponse(Booking booking) => new
    {
        booking.Id,
        booking.StudentId,
        booking.TutorId,
        booking.SubjectId,
        booking.StartAtUtc,
        booking.EndAtUtc,
        status = booking.Status.ToString(),
        booking.ConfirmedAtUtc,
        booking.CancelledAtUtc,
        booking.CancellationNoticeHours,
        booking.CancellationDeadlineUtc,
    };
}
