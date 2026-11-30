// Consumer RabbitMQ nhận sự kiện booking, cập nhật DB rồi ACK; lỗi được chuyển retry hoặc DLQ.

using TutorMatching.Notification.Api.Infrastructure.Persistence;
using TutorMatching.Notification.Api.Notifications.Application;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace TutorMatching.Notification.Api.Notifications.Infrastructure.Messaging;

public sealed partial class BookingEventConsumer(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    TimeProvider timeProvider,
    ILogger<BookingEventConsumer> logger) : BackgroundService
{
    private const string EventsExchange = "tutormatching.events";
    private const string RetryExchange = "tutormatching.retry";
    private const string DeadLetterExchange = "tutormatching.dlx";
    private const string QueueName = "notification.booking-events.v1";
    private const string RetryQueue = "notification.booking-events.retry";
    private const string DeadLetterQueue = "notification.booking-events.dlq";

    // Duy trì consumer và thử kết nối lại sau lỗi khi ứng dụng chưa dừng.
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeUntilDisconnectedAsync(stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                LogConsumerFailure(logger, exception);
                await Task.Delay(TimeSpan.FromSeconds(5), timeProvider, stoppingToken);
            }
        }
    }

    // Mở kết nối/channel, khai báo exchange/queue rồi nhận message với ACK thủ công.
    private async Task ConsumeUntilDisconnectedAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(configuration.GetConnectionString("RabbitMq")
                ?? "amqp://guest:guest@localhost:5672/"),
            AutomaticRecoveryEnabled = true,
            ConsumerDispatchConcurrency = 1,
        };
        await using var connection = await factory.CreateConnectionAsync("notification-consumer", cancellationToken);
        await using var channel = await connection.CreateChannelAsync(
            new CreateChannelOptions(true, true, consumerDispatchConcurrency: 1),
            cancellationToken);
        await DeclareTopologyAsync(channel, cancellationToken);
        await channel.BasicQosAsync(0, 20, global: false, cancellationToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, delivery) =>
            await HandleDeliveryAsync(channel, delivery, cancellationToken);
        await channel.BasicConsumeAsync(QueueName, autoAck: false, consumer, cancellationToken);

        var disconnected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        connection.ConnectionShutdownAsync += (_, _) =>
        {
            disconnected.TrySetResult();
            return Task.CompletedTask;
        };
        using var registration = cancellationToken.Register(() => disconnected.TrySetCanceled(cancellationToken));
        await disconnected.Task;
    }

    // Xử lý một delivery; thành công thì ACK, thất bại thì chuyển retry/DLQ trước khi ACK bản gốc.
    private async Task HandleDeliveryAsync(
        IChannel channel,
        BasicDeliverEventArgs delivery,
        CancellationToken cancellationToken)
    {
        try
        {
            await ProcessEventAsync(delivery, cancellationToken);
            await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, cancellationToken);
        }
        catch (JsonException exception)
        {
            LogPoisonEvent(logger, exception, delivery.BasicProperties.MessageId ?? "unknown");
            await PublishFailureAsync(channel, delivery, DeadLetterExchange, GetAttempt(delivery), cancellationToken);
            await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            var attempt = GetAttempt(delivery) + 1;
            LogTransientFailure(logger, exception, delivery.BasicProperties.MessageId ?? "unknown", attempt);
            await PublishFailureAsync(
                channel,
                delivery,
                attempt >= 5 ? DeadLetterExchange : RetryExchange,
                attempt,
                cancellationToken);
            await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, cancellationToken);
        }
    }

    // Kiểm tra metadata, áp dụng sự kiện và commit DB trước khi caller xác nhận message đã xử lý.
    private async Task ProcessEventAsync(BasicDeliverEventArgs delivery, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(delivery.BasicProperties.MessageId, out var eventId))
        {
            throw new JsonException("Event message ID is not a UUID.");
        }

        var eventType = delivery.BasicProperties.Type ?? throw new JsonException("Event type is missing.");
        using var payload = JsonDocument.Parse(delivery.Body);
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
        var now = timeProvider.GetUtcNow();
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var projector = new BookingEventProjector(dbContext);
        await projector.ApplyAsync(
            eventId,
            eventType,
            GetHeaderInt(delivery.BasicProperties.Headers, "event-version", 1),
            payload.RootElement,
            now,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    // Gửi lại payload kèm số lần thử tới exchange retry hoặc dead-letter.
    private static async Task PublishFailureAsync(
        IChannel channel,
        BasicDeliverEventArgs delivery,
        string exchange,
        int attempt,
        CancellationToken cancellationToken)
    {
        var properties = new BasicProperties(delivery.BasicProperties)
        {
            Persistent = true,
            Headers = new Dictionary<string, object?>(delivery.BasicProperties.Headers ?? new Dictionary<string, object?>())
            {
                ["x-attempt"] = attempt,
            },
        };
        await channel.BasicPublishAsync(
            exchange,
            delivery.RoutingKey,
            mandatory: true,
            properties,
            delivery.Body,
            cancellationToken);
    }

    private static int GetAttempt(BasicDeliverEventArgs delivery) =>
        GetHeaderInt(delivery.BasicProperties.Headers, "x-attempt", 0);

    private static int GetHeaderInt(IDictionary<string, object?>? headers, string key, int fallback)
    {
        if (headers is null || !headers.TryGetValue(key, out var value))
        {
            return fallback;
        }

        return value switch
        {
            int number => number,
            long number => checked((int)number),
            byte[] bytes when int.TryParse(Encoding.UTF8.GetString(bytes), out var number) => number,
            _ => fallback,
        };
    }

    // Khai báo exchange/queue/binding chính, retry và dead-letter để điều phối sự kiện booking.
    private static async Task DeclareTopologyAsync(IChannel channel, CancellationToken cancellationToken)
    {
        await channel.ExchangeDeclareAsync(EventsExchange, ExchangeType.Topic, durable: true, autoDelete: false, cancellationToken: cancellationToken);
        await channel.ExchangeDeclareAsync(RetryExchange, ExchangeType.Topic, durable: true, autoDelete: false, cancellationToken: cancellationToken);
        await channel.ExchangeDeclareAsync(DeadLetterExchange, ExchangeType.Topic, durable: true, autoDelete: false, cancellationToken: cancellationToken);
        await channel.QueueDeclareAsync(QueueName, durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken);
        await channel.QueueBindAsync(QueueName, EventsExchange, "booking.confirmed.v1", cancellationToken: cancellationToken);
        await channel.QueueBindAsync(QueueName, EventsExchange, "booking.cancelled.v1", cancellationToken: cancellationToken);
        await channel.QueueDeclareAsync(
            RetryQueue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-message-ttl"] = 30_000,
                ["x-dead-letter-exchange"] = EventsExchange,
            },
            cancellationToken: cancellationToken);
        await channel.QueueBindAsync(RetryQueue, RetryExchange, "booking.*.v1", cancellationToken: cancellationToken);
        await channel.QueueDeclareAsync(DeadLetterQueue, durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken);
        await channel.QueueBindAsync(DeadLetterQueue, DeadLetterExchange, "booking.*.v1", cancellationToken: cancellationToken);
    }

    [LoggerMessage(EventId = 2001, Level = LogLevel.Error, Message = "Booking event consumer disconnected.")]
    private static partial void LogConsumerFailure(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 2002, Level = LogLevel.Error, Message = "Poison booking event {eventId} moved to DLQ.")]
    private static partial void LogPoisonEvent(ILogger logger, Exception exception, string eventId);

    [LoggerMessage(EventId = 2003, Level = LogLevel.Warning, Message = "Booking event {eventId} failed at attempt {attempt}.")]
    private static partial void LogTransientFailure(ILogger logger, Exception exception, string eventId, int attempt);
}
