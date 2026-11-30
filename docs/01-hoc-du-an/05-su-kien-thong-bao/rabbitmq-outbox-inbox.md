# RabbitMQ, outbox, inbox: chuyển sự kiện mà không mất dấu công việc

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Đã xác nhận booking nhưng RabbitMQ đang tắt thì sao?

Ở chương Scheduling, transaction ghi cả booking và một hàng `outbox_messages`. Hàng outbox là việc còn phải gửi, nằm trong cùng database với booking. Vì vậy API không cần gửi RabbitMQ thành công ngay trong lúc học viên bấm xác nhận.

Worker chọn việc chưa gửi bằng SQL thật:

**Code thật:** [OutboxPublisher.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxPublisher.cs>)

```csharp
SELECT * FROM outbox_messages
WHERE published_at_utc IS NULL AND next_attempt_at_utc <= {now}
  AND (locked_until_utc IS NULL OR locked_until_utc < {now})
  AND attempt_count < 8
ORDER BY occurred_at_utc
LIMIT 1 FOR UPDATE SKIP LOCKED
""").ToListAsync(ct);
```

`published_at_utc IS NULL` chọn việc chưa hoàn tất. `next_attempt_at_utc <= now` bỏ qua việc chưa tới giờ thử lại. `attempt_count < 8` giới hạn số lần; lỗi không được thử vô tận. `FOR UPDATE` khóa hàng trong transaction; `SKIP LOCKED` cho worker khác bỏ qua hàng đang có người xử lý để lấy hàng tiếp theo. Nhiều replica vì vậy không phải cùng tranh gửi một hàng đang khóa.

Khi lấy được việc, worker gửi payload rồi đánh dấu:

**Code thật:** [OutboxPublisher.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxPublisher.cs>)

```csharp
await channel.BasicPublishAsync(
    ExchangeName,
    message.RoutingKey,
    mandatory: true,
    properties,
    payload,
    publishTimeout.Token);
message.MarkPublished(timeProvider.GetUtcNow());
```

Channel đã bật publisher confirmations: RabbitMQ xác nhận nhận publish. `mandatory: true` giúp phát hiện không có đường định tuyến phù hợp. Tuy nhiên xác nhận của broker không có nghĩa thông báo đã được ghi vào database Notification hoặc email đã tới học viên.

Ví dụ broker nhận xong nhưng Scheduling chết trước khi commit `MarkPublished`: lần sau cùng event có thể được gửi lại. Notification dùng bảng sự kiện đã xử lý để nhận ra cùng message ID và không lặp tác dụng database. Consumer chỉ ACK sau khi transaction xử lý đã commit. ACK là lời báo với broker “bên nhận đã xử lý xong”, khác publisher confirmation ở phía gửi.

Đó là lý do dự án kết hợp outbox + message ID + chống trùng phía nhận. Nó chấp nhận vận chuyển có thể lặp để tránh đánh mất công việc. Thông báo xuất hiện sau booking một khoảng ngắn là hệ quả của worker bất đồng bộ, không tự động chứng minh booking bị lỗi.
<!-- project-walkthrough:end -->

## Sự kiện khác lệnh

Lệnh yêu cầu thực hiện: “hãy xác nhận booking”. Sự kiện thông báo điều đã xảy ra: “booking đã được xác nhận”. `BookingConfirmed` dùng thì quá khứ vì consumer không quyết định lại booking có tồn tại không.

Scheduling phát hai loại chính: `BookingConfirmed` và `BookingCancelled`, routing key lần lượt `booking.confirmed.v1`, `booking.cancelled.v1`.

## Vấn đề dual write

Nếu code commit booking rồi publish RabbitMQ trực tiếp, process chết giữa hai bước sẽ để booking có thật nhưng không ai biết cần phát thông báo. Nếu publish trước rồi database thất bại, Notification lại thông báo một booking không tồn tại.

Đó là **dual write**: cần cập nhật hai hệ thống nhưng không có một transaction chung. Outbox giải bằng cách lưu **ý định phát sự kiện** vào cùng database transaction với booking. Sau commit, worker có thể phát lại cho đến khi thành công hoặc hết số lần tự thử.

## Outbox row chứa gì?

Row có ID event, aggregate ID/type, event type/version, routing key, payload, correlation ID, traceparent, thời gian xảy ra, published time, attempt count, next attempt và last error.

`AggregateId` là Booking ID; `Id` của outbox là Event ID. Một booking có event confirmed và cancelled với hai Event ID khác nhau. Deduplicate theo Booking ID thôi sẽ sai vì có thể bỏ nhầm event hủy hợp lệ.

## Worker chọn và phát thế nào?

OutboxPublisher chạy nền. Mỗi batch xử lý tối đa 20 lần chọn một hàng. Transaction dùng `FOR UPDATE SKIP LOCKED`, chỉ lấy event chưa published, đến hạn thử và attempt count dưới 8.

Nó publish persistent message tới exchange `tutormatching.events`, bật publisher confirms và `mandatory: true`, có timeout publish 5 giây. Sau khi publish được xác nhận thì đánh dấu published và commit transaction database.

Publisher confirm nghĩa là broker xác nhận trách nhiệm nhận message, không phải Notification đã xử lý thành công. Consumer ACK lại là tín hiệu từ bên nhận rằng message đã được xử lý. Đây là hai bước độc lập theo [tài liệu RabbitMQ về confirms và acknowledgements](https://www.rabbitmq.com/docs/confirms).

## Tại sao vẫn có duplicate?

Broker đã nhận event E. Ngay lúc đó process Scheduling chết trước khi lưu PublishedAtUtc. Database vẫn coi E chưa phát. Lần chạy sau worker phát E lần nữa.

Outbox chọn ưu tiên không mất ý định công việc, chấp nhận khả năng gửi lặp. Vì thế mô hình là **at-least-once** trong đường retry/recovery, không phải “mỗi sự kiện đúng một lần trên toàn hệ thống”. Khi hết giới hạn retry, công việc còn được giữ để vận hành can thiệp; không bảo đảm tự động tiến triển vô hạn.

## Exchange, queue, binding và routing key

Exchange giống bàn phân loại thư; queue giống hàng chờ của người nhận. Binding là quy tắc nối exchange tới queue. Routing key là nhãn trên thư để matching với binding.

```mermaid
flowchart LR
    O[Scheduling Outbox] --> E[tutormatching.events]
    E --> Q[notification.booking-events.v1]
    Q --> C[BookingEventConsumer]
    C -->|Lỗi tạm| R[tutormatching.retry]
    R --> RQ[Retry queue TTL 30 giây]
    RQ --> E
    C -->|Poison hoặc hết lượt| D[tutormatching.dlx]
    D --> DQ[notification.booking-events.dlq]
```

Queue và exchange được khai báo durable. Message persistent là một cấu hình khác; cần hiểu độ bền của topology và của message không phải cùng một cờ. Không có cluster broker nhiều node trong Compose này.

## Inbox và xử lý cùng transaction

Consumer đọc MessageId làm Event ID, mở transaction Notification DB rồi gọi projector. Projector lấy advisory lock theo Booking ID, kiểm `processed_events` đã có Event ID chưa. Nếu có thì bỏ việc tạo dữ liệu lần nữa. Nếu chưa thì thêm processed event, notification và reminder liên quan.

Chỉ sau SaveChanges/commit, consumer mới ACK. Nếu process chết trước ACK nhưng sau commit, RabbitMQ có thể giao lại; inbox nhận ra Event ID cũ và không tạo notification trùng.

Unique indexes bảo vệ thêm tổ hợp source event/recipient/type và booking/recipient/reminder type. Dùng kiểm trước và constraint cùng nhau mạnh hơn chỉ giữ một tập ID trong RAM.

## Event đến sai thứ tự

Cancelled có thể được xử lý trước Confirmed do retry hay nhiều consumer. Projector tìm dấu notification hủy trước khi lên lịch reminder từ event confirm đến muộn. Khi xử lý hủy, nó cancel reminder đã có.

Như vậy reminder không bị “hồi sinh” theo đường này chỉ vì confirm đến trễ. Code vẫn có thể tạo notification lịch sử `BookingConfirmed` khi event đó đến sau; không nên nói mọi thông báo đều tự sắp lại hoàn hảo theo thứ tự nghiệp vụ.

## Retry hữu hạn và DLQ

Consumer có prefetch 20, autoAck false. Lỗi JSON bị coi là poison và chuyển DLQ. Lỗi khác tăng `x-attempt`; khi attempt đạt 5 chuyển DLQ, trước đó đưa retry queue chờ 30 giây. Nó publish sang queue xử lý lỗi trước khi ACK bản cũ để tránh mất công việc ở bước chuyển.

Outbox có nhịp riêng: exponential backoff kèm jitter, tối đa 8 thất bại từng event. Kết nối broker thất bại ở ngoài vòng chọn row không nhất thiết làm tăng attempt từng event. Event exhausted còn trong database, không tự nằm trong RabbitMQ DLQ nếu chưa từng publish thành công.

## Wire contract thực tế không giống envelope lý tưởng

Outbox `Payload` chỉ chứa dữ liệu nghiệp vụ, còn ID/type/correlation/version nằm trong properties/headers AMQP. JSON hiện có `bookingId` viết camelCase nhưng các thuộc tính lấy từ Booking như `StudentUserId`, `StartAtUtc` giữ PascalCase theo serializer dùng trực tiếp. Projector đọc đúng các tên này.

Publisher dùng metadata của RabbitMQ cùng JSON payload từ OutboxMessage, không dùng một shared record bao toàn bộ sự kiện. Đổi naming hoặc gói thêm envelope cần cập nhật consumer cùng lúc; nếu chỉ “chuẩn hóa JSON” một phía sẽ làm luồng thông báo lỗi.

Nguồn: `OutboxPublisher.cs`, `OutboxMessage.cs`, `BookingEventConsumer.cs`, `BookingEventProjector.cs`.
