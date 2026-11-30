# 23. Quan sát, lỗi và phục hồi: biết hệ thống đang làm gì

[Mục lục](../README.md)

<!-- project-walkthrough:start -->
## Trang vẫn mở nhưng đặt lịch lỗi: đọc health như thế nào?

Giả sử Nginx vẫn trả frontend, nhưng PostgreSQL Scheduling không truy cập được. Trang React có thể mở bình thường vì file HTML/JS vẫn được phục vụ. Request đặt lịch lại cần database nên thất bại. “Web mở được” chỉ chứng minh một chặng.

Hai endpoint health được đăng ký như sau:

**Code thật:** [ServiceDefaultsExtensions.cs — dòng 101](<../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ServiceDefaultsExtensions.cs>)

```csharp
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready");
```

`live` đặt predicate false: bỏ qua các dependency check đã đăng ký, chủ yếu cho biết ứng dụng còn trả lời. `ready` chạy các check. Scheduling/Tutor có kiểm tra database và Redis; các service khác có tập check khác. Gateway không tự kiểm tra toàn bộ downstream bằng một phép đệ quy. RabbitMQ/SMTP cũng không được bao phủ đầy đủ bởi readiness hiện tại.

Vì vậy ba trạng thái có thể cùng đúng: web 200, gateway ready 200, tạo booking 503. Phải xác định request hỏng ở chặng nào. ProblemDetails thêm thông tin này:

**Code thật:** [ServiceDefaultsExtensions.cs — dòng 27](<../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ServiceDefaultsExtensions.cs>)

```csharp
context.ProblemDetails.Extensions["service"] = serviceName;
context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
```

`service` chỉ service tạo lỗi; `traceId` giúp nối response với xử lý request tại đó. Đây chưa phải bằng chứng dự án có distributed tracing hoàn chỉnh xuyên tất cả service. Outbox có correlation/trace fields nhưng trường có mặt không đồng nghĩa đã có collector và giao diện truy vết.

Khi process chết trong transaction, PostgreSQL rollback phần chưa commit và thả khóa. Outbox row chưa được đánh dấu published còn để worker khác lấy; reminder còn trạng thái/lease cho phục hồi. Redis hold hết TTL giải phóng chỗ. Mỗi cơ chế phục hồi một loại công việc: TTL không khôi phục database đã mất, rollback không thu hồi email SMTP đã nhận, replica API không thay backup dữ liệu.
<!-- project-walkthrough:end -->

## Log, metric, trace khác nhau thế nào?

**Log** là bản ghi sự kiện riêng lẻ: outbox E phát lỗi lúc nào. **Metric** là số tổng hợp theo thời gian: tỷ lệ lỗi, số request/giây, số job tồn đọng. **Trace** nối các bước của một hành động xuyên nhiều dịch vụ.

Dự án có ASP.NET logging, LoggerMessage cho worker, correlation ID trên booking/outbox, traceparent từ Activity và header instance khi bật diagnostics. Không thấy cấu hình SDK/exporter OpenTelemetry, Serilog hoặc metrics backend hoàn chỉnh trong source hiện tại. Tài liệu cũ nói mục tiêu observability không đồng nghĩa các công cụ đó đã hoạt động.

## Correlation ID và trace ID

Correlation ID giúp gom các việc liên quan theo một định danh nghiệp vụ/request. Booking endpoint đọc `X-Correlation-ID` nếu là Guid, không có thì tự tạo, đưa vào outbox/AMQP property.

Traceparent là định dạng truyền ngữ cảnh trace giữa các hệ thống. Việc có một header traceparent không tự tạo dashboard hoặc đầy đủ span; cần instrumentation/export và consumer tiếp nối trace đúng.

Defaults thêm HttpContext.TraceIdentifier vào Problem Details. Không nên ghép mọi loại ID thành một: Event ID để deduplicate, Booking ID để nhận diện nghiệp vụ, correlation để liên hệ và trace ID để quan sát đường thực thi.

## Liveness và readiness

Liveness hỏi tiến trình có đang phục vụ probe không. Readiness hỏi các điều kiện đã đăng ký có đủ để nhận traffic không. `/health/live` bỏ qua dependency checks, `/health/ready` chạy các check được thêm.

Identity/Student/Notification kiểm database. Tutor/Scheduling kiểm database và Redis. Gateway chỉ có các health registrations sẵn có, chưa thêm probe upstream trong Program. Broker/SMTP có thể hỏng mà API health vẫn xanh theo thiết kế probe hiện tại.

## Đọc trạng thái không thay đổi dữ liệu

```powershell
docker compose -f compose.yaml -f compose.ha.yaml ps
docker compose -f compose.yaml -f compose.ha.yaml logs --tail 100 scheduling-service
docker compose -f compose.yaml -f compose.ha.yaml logs --tail 100 notification-service
```

Các lệnh này đọc trạng thái/log. Log có thể chứa dữ liệu nhạy cảm nên khi chia sẻ phải bỏ token, email riêng, connection string và nội dung người dùng. Không chạy `docker compose config` rồi dán nguyên kết quả vì config đã resolve có secret.

## Hiểu từng kiểu sự cố

| Hiện tượng | Giải thích theo cơ chế hiện có |
|---|---|
| Confirm 503 schedule-busy | Khóa ghi toàn cục đang do request khác giữ hoặc chờ TTL sau crash |
| Confirm 409 | Xung đột nghiệp vụ/hold, không nên retry mù |
| Booking có nhưng chưa có thông báo | Kiểm outbox, broker, consumer, preferences; có độ trễ bất đồng bộ |
| Reminder chưa gửi dù có row | Chưa đến hạn, preferences tắt, buổi đã hủy, dependency lỗi hoặc hết lượt |
| Health xanh nhưng email lỗi | Probe không kiểm SMTP delivery |
| Refresh khiến bị đăng xuất | Token hết hiệu lực/replay family, có thể liên quan nhiều tab |
| pgAdmin không vào DB sau đổi password | Volume giữ credential cũ, cấu hình init không tự sửa account đã có |

## Rollback trước commit và lỗi sau commit

Trước commit, exception trong transaction làm các thay đổi chưa xác nhận không tồn tại bền vững. Sau commit, mất response hoặc cleanup Redis lỗi không hoàn tác booking.

Đây là lý do UI không được tự tạo lại một hold mới rồi confirm lại ngay chỉ vì lần trước timeout. Nó cần giữ identity của operation để replay/tra cứu kết quả trước.

## Outbox hết lượt không bị xóa

Event có attempt count từ 8 và chưa published được giữ trong Scheduling DB. Script `replay-outbox.mjs` nhận một Event UUID, chỉ reset đúng event exhausted chưa published để worker thử lại, giữ nguyên Event ID.

Replay không phải tạo event mới để “né deduplication”. Nếu Notification đã xử lý nhưng sender chưa biết, giữ Event ID giúp bên nhận nhận ra duplicate. Phải xử lý nguyên nhân gốc trước, như binding không có hoặc broker không truy cập được.

Script này là thao tác ghi vận hành, không được tự chạy chỉ để đọc hiểu giáo trình. Cũng cần đúng Compose project context vì script dùng `docker compose exec` và giả định stack tương ứng.

## Retry, backoff và jitter

Retry là thử lại lỗi có khả năng tạm thời. Backoff tăng khoảng nghỉ để không dồn tải vào dependency đang yếu. Jitter thêm độ ngẫu nhiên để nhiều client không cùng thức dậy ở một millisecond rồi gây đợt quá tải mới.

Retry cần giới hạn và ý nghĩa idempotency. Sai mật khẩu, người không sở hữu booking hoặc lịch thật sự trùng không thể sửa bằng chờ 1 giây gửi lại cùng request hàng trăm lần.

Code chưa có một circuit breaker đầy đủ được đăng ký chung. Circuit breaker sẽ ngừng gọi dependency một thời gian khi lỗi vượt ngưỡng; không nên gọi mọi vòng retry có delay là circuit breaker.

## Backup, RPO và RTO

**RPO** là lượng dữ liệu tối đa có thể mất tính theo thời gian. Backup mỗi ngày có thể để mất thay đổi từ backup cuối đến sự cố. **RTO** là thời gian mong muốn khôi phục phục vụ. Hai chỉ tiêu này cần được đặt và diễn tập; source chưa chứng minh đạt một con số cụ thể.

PostgreSQL logical backup như pg_dump lưu cấu trúc/dữ liệu để restore. Volume snapshot là cơ chế khác, cần đảm bảo tính nhất quán. Một file backup có tồn tại chưa đủ: cần restore trên môi trường riêng và kiểm booking, FK, outbox/inbox, phiên bản migration.

Restore các database ở thời điểm lệch có thể làm notification tham chiếu booking không có trong bản restore hoặc thiếu enrollment mới. Sau phục hồi cần đối chiếu lịch, công việc chờ và tránh gửi bù hàng loạt email không còn đúng.

## Phục hồi không đồng nghĩa exactly-once

Outbox/inbox có thể bảo vệ notification khỏi duplicate event, nhưng SMTP vẫn có khoảng lỗi nhận thư xong/chưa commit Sent. Tương tự load balancer chuyển request mới sang replica khác không chuyển được computation đang chạy. Hiểu rõ giới hạn giúp giải thích hành vi thật khi demo mất kết nối hoặc restart.
