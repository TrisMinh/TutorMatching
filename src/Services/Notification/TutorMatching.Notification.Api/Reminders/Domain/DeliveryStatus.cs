// Các trạng thái xử lý một lịch nhắc.

using System.Text.Json.Serialization;

namespace TutorMatching.Notification.Api.Reminders.Domain;

public enum DeliveryStatus
{
    Pending,
    Processing,
    Sent,
    Cancelled,
    Failed,
}
