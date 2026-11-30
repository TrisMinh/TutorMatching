// Lịch nhắc và vòng đời Pending/Processing/Sent/Failed/Cancelled, có lease và lịch retry.

using System.Text.Json.Serialization;

namespace TutorMatching.Notification.Api.Reminders.Domain;

public sealed class ReminderSchedule
{
    private ReminderSchedule()
    {
    }

    public Guid Id { get; private set; }
    public Guid BookingId { get; private set; }
    public Guid RecipientUserId { get; private set; }
    public string ReminderType { get; private set; } = string.Empty;
    public DateTimeOffset ScheduledForUtc { get; private set; }
    public DeliveryStatus Status { get; private set; }
    public DateTimeOffset? LeaseUntilUtc { get; private set; }
    public int Attempts { get; private set; }
    public DateTimeOffset NextAttemptAtUtc { get; private set; }
    public string? LastError { get; private set; }
    public Guid SourceEventId { get; private set; }

    // Tạo lịch nhắc Pending với thời điểm gửi và sự kiện nguồn.
    public static ReminderSchedule Create(
        Guid bookingId,
        Guid recipientUserId,
        Guid sourceEventId,
        string reminderType,
        DateTimeOffset scheduledForUtc) => new()
        {
            Id = Guid.NewGuid(),
            BookingId = bookingId,
            RecipientUserId = recipientUserId,
            SourceEventId = sourceEventId,
            ReminderType = reminderType,
            ScheduledForUtc = scheduledForUtc,
            NextAttemptAtUtc = scheduledForUtc,
            Status = DeliveryStatus.Pending,
        };

    // Chỉ nhận reminder đến hạn đang chờ hoặc đã hết lease của lần xử lý trước.
    public bool TryClaim(DateTimeOffset now, TimeSpan leaseDuration)
    {
        var available = Status == DeliveryStatus.Pending
            || (Status == DeliveryStatus.Processing && LeaseUntilUtc <= now);
        if (!available || ScheduledForUtc > now || NextAttemptAtUtc > now)
        {
            return false;
        }

        Status = DeliveryStatus.Processing;
        LeaseUntilUtc = now.Add(leaseDuration);
        return true;
    }

    // Đánh dấu gửi thành công cho reminder đang Processing và xóa lease/lỗi cũ.
    public void MarkSent()
    {
        if (Status != DeliveryStatus.Processing)
        {
            throw new InvalidOperationException("Only a claimed reminder can be marked sent.");
        }

        Status = DeliveryStatus.Sent;
        LeaseUntilUtc = null;
        LastError = null;
    }

    // Tăng số lần lỗi, đặt lịch thử lại lùi dần hoặc chuyển Failed khi hết số lần cho phép.
    public void MarkFailed(string error, DateTimeOffset now, int maxAttempts)
    {
        if (Status != DeliveryStatus.Processing)
        {
            throw new InvalidOperationException("Only a claimed reminder can fail.");
        }

        Attempts++;
        LastError = error.Length <= 1000 ? error : error[..1000];
        LeaseUntilUtc = null;
        if (Attempts >= maxAttempts)
        {
            Status = DeliveryStatus.Failed;
            return;
        }

        Status = DeliveryStatus.Pending;
        NextAttemptAtUtc = now.AddSeconds(Math.Min(300, Math.Pow(2, Attempts) * 10));
    }

    // Hủy reminder chưa gửi; không thay trạng thái của reminder đã gửi thành công.
    public void Cancel()
    {
        if (Status is not DeliveryStatus.Sent)
        {
            Status = DeliveryStatus.Cancelled;
            LeaseUntilUtc = null;
        }
    }
}
