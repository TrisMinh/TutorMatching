using TutorMatching.Scheduling.Api.Bookings.Application.Ports;
using TutorMatching.Scheduling.Api.Bookings.Domain;
using TutorMatching.Scheduling.Api.Bookings.Infrastructure.Messaging;
using TutorMatching.Scheduling.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using System.Diagnostics;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Scheduling.Api.Bookings.Application;
public static partial class BookingHandlers
{
    // Xác minh hold và kiểm tra lại lịch; lưu booking cùng outbox trong một transaction rồi dọn hold.
    public static async Task<ApplicationResult> ConfirmAsync(ConfirmBookingRequest request, ClaimsPrincipal principal, CallerContext httpContext, SchedulingDbContext dbContext, IBookingHoldStore holdStore, ITutorClient tutorClient, StudentBusyClient busyClient, TimeProvider timeProvider, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        var existing = await dbContext.Bookings.AsNoTracking().SingleOrDefaultAsync(booking => booking.SourceHoldId == request.HoldId, cancellationToken);
        // Yêu cầu xác nhận có thể được gửi lại: chỉ trả booking cũ khi đúng chủ sở hữu và token hold gốc.
        if (existing is not null)
        {
            if (existing.StudentUserId != GetUserId(principal))
                return ApplicationResult.NotFound();
            if (existing.SourceHoldTokenHash is null || string.IsNullOrWhiteSpace(request.HoldToken) || !CryptographicOperations.FixedTimeEquals(System.Text.Encoding.UTF8.GetBytes(existing.SourceHoldTokenHash), System.Text.Encoding.UTF8.GetBytes(HoldToken.Hash(request.HoldToken))))
                return ApplicationResult.Conflict(new { error = "Cannot verify the original booking operation." });
            return ApplicationResult.Ok(ToResponse(existing));
        }

        var hold = await ValidOwnedHoldAsync(request.HoldId, request.HoldToken, GetUserId(principal), holdStore, cancellationToken);
        if (hold is null)
        {
            return ApplicationResult.Problem(title: "Hold is missing, expired, or invalid.", type: "https://tutormatching.local/problems/invalid-hold", statusCode: 409);
        }

        if (hold.StartAtUtc <= timeProvider.GetUtcNow())
            return ApplicationResult.Conflict(new { error = "This lesson has already started. Select a future slot." });
        var busyCheck = await CheckBusyAsync(busyClient, hold.StartAtUtc, hold.EndAtUtc, httpContext.Authorization, cancellationToken);
        if (busyCheck is not null)
            return busyCheck;
        var availability = await tutorClient.ValidateAvailabilityAsync(hold.TutorId, hold.SubjectId, hold.StartAtUtc, httpContext.Authorization, cancellationToken);
        if (availability is null)
            return ApplicationResult.StatusCode(503);
        if (!availability.Valid)
            return ApplicationResult.Conflict(new { error = "The student or tutor now has a conflicting course session." });
        var now = timeProvider.GetUtcNow();
        var booking = Booking.ConfirmFromHold(hold.HoldId, hold.StudentId, hold.StudentUserId, hold.TutorId, hold.TutorUserId, hold.SubjectId, TimeSlot.Create(hold.StartAtUtc, hold.EndAtUtc), now, tokenHash: hold.TokenHash);
        booking.SetCancellationPolicy(hold.CancellationNoticeHours);
        var correlationId = GetCorrelationId(httpContext);
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        // Booking và outbox được ghi cùng transaction: lưu booking thành công thì luôn có sự kiện chờ gửi.
        dbContext.Bookings.Add(booking);
        dbContext.OutboxMessages.Add(OutboxMessage.BookingConfirmed(booking, correlationId, Activity.Current?.Id, now));
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException exception)when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ExclusionViolation })
        {
            await transaction.RollbackAsync(cancellationToken);
            return ApplicationResult.Conflict(new { error = "Slot conflicts with a confirmed booking." });
        }

        try
        {
            // Booking đã commit; dọn hold lỗi sẽ được TTL xử lý, không đảo ngược booking đã lưu.
            await holdStore.ReleaseAsync(hold, cancellationToken);
        }
        catch (Exception exception)when (exception is StackExchange.Redis.RedisException or OperationCanceledException)
        {
            LogCleanupFailure(loggerFactory.CreateLogger("BookingCleanup"), exception);
        }

        return ApplicationResult.Created($"/api/v1/bookings/{booking.Id}", ToResponse(booking));
    }
}
