using TutorMatching.Notification.Api.Notifications.Domain;
using System.Text.Json;

namespace TutorMatching.Notification.Tests;

public sealed class NotificationTests
{
    [Theory]
    [InlineData(false, "Unread")]
    [InlineData(true, "Read")]
    public void NotificationStatusSerializesAsFrontendContract(bool read, string expected)
    {
        var recipient = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var notification = NotificationItem.Create(
            recipient, Guid.NewGuid(), Guid.NewGuid(), "BookingConfirmed", "Confirmed", "Body", now);
        if (read) notification.MarkRead(recipient, now);

        // The endpoint projects the enum unchanged. Exercise actual JSON serialization,
        // rather than a mock that already contains the expected string.
        var json = JsonSerializer.Serialize(new { notification.Status }, JsonSerializerOptions.Web);
        using var document = JsonDocument.Parse(json);
        Assert.Equal(JsonValueKind.String, document.RootElement.GetProperty("status").ValueKind);
        Assert.Equal(expected, document.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public void MarkReadRejectsDifferentRecipient()
    {
        var notification = NotificationItem.Create(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "BookingConfirmed", "Confirmed", "Body", DateTimeOffset.UtcNow);

        Assert.Throws<UnauthorizedAccessException>(() =>
            notification.MarkRead(Guid.NewGuid(), DateTimeOffset.UtcNow));
    }

    [Fact]
    public void MarkReadIsIdempotentForRecipient()
    {
        var recipient = Guid.NewGuid();
        var now = new DateTimeOffset(2026, 11, 14, 10, 0, 0, TimeSpan.Zero);
        var notification = NotificationItem.Create(
            recipient, Guid.NewGuid(), Guid.NewGuid(), "BookingConfirmed", "Confirmed", "Body", now);

        var first = notification.MarkRead(recipient, now.AddMinutes(1));
        var second = notification.MarkRead(recipient, now.AddMinutes(2));

        Assert.True(first);
        Assert.False(second);
        Assert.Equal(now.AddMinutes(1), notification.ReadAtUtc);
    }
}

