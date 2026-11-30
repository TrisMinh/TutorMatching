// Trạng thái đã đọc hoặc chưa đọc của thông báo.

using System.Text.Json.Serialization;

namespace TutorMatching.Notification.Api.Notifications.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<ReadStatus>))]
public enum ReadStatus
{
    Unread,
    Read,
}
