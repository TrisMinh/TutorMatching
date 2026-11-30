using System.Text.Json.Serialization;

namespace TutorMatching.Notification.Api.Notifications.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<ReadStatus>))]
public enum ReadStatus
{
    Unread,
    Read,
}
