# Booking đã xác nhận rồi: ai nhớ gửi email trước giờ học?

[Đối chiếu đề tài](README.md) · [Trước: giữ chỗ và xung đột](giu-cho-va-xung-dot.md)

## Nhìn một lịch nhắc như một dòng dữ liệu

Một dòng lịch nhắc có thể được diễn đạt: “Nhắc An về booking B lúc 18:00, hiện chưa gửi”. Trong database, các phần ấy tương ứng người nhận, bookingId, thời điểm nhắc và trạng thái. Lưu dòng này **chưa gửi email**; nó chỉ ghi nhớ việc phải làm.

Worker là chương trình tìm các dòng đã đến hạn để thực hiện. Sender là phần thực sự gửi email. Như vậy có ba việc: ghi nhớ → chọn đúng lúc → gửi. Lỗi ở mỗi việc có nguyên nhân khác nhau: chưa có dòng nhắc, worker chưa chọn được dòng, hoặc SMTP gửi thất bại.

**SMTP** là giao thức dùng để chuyển email tới hệ thống gửi thư. **Queue** là hàng đợi công việc/thông điệp. Đừng nhầm hàng đợi sự kiện RabbitMQ với bảng lịch nhắc: RabbitMQ giúp chuyển sự kiện booking sang Notification, còn thời điểm cần gửi được lưu và kiểm ở database Notification.

## 1. Không thể giao việc nhắc lịch cho trình duyệt

An đặt buổi học 19:00 ngày mai rồi đóng laptop. Nếu dùng một bộ đếm JavaScript trong trang để chờ đến 18:00, việc nhắc sẽ dừng khi trang đóng. Hơn nữa máy người dùng có thể mất mạng hoặc chạy nền không ổn định.

Vì vậy thời điểm cần nhắc phải được lưu ở backend và có tiến trình chạy nền kiểm tra. TutorMatching đặt việc này trong Notification API, độc lập với tiến trình Scheduling. Notification có database riêng để lưu thông báo, lịch nhắc và các lần thử gửi.

Trong yêu cầu đề tài, Reminder/Cron Service là vai trò đảm nhiệm công việc theo thời gian. Trong source hiện tại, việc đó dùng .NET `BackgroundService`, không dùng cron expression hay một scheduler như Quartz. **Cron expression** là cách mô tả lịch chạy theo mẫu thời gian; **polling worker** là vòng lặp kiểm tra công việc đến hạn, nghỉ một khoảng rồi kiểm lại. Dự án đang dùng cách thứ hai.

## 2. Lịch nhắc được tạo từ booking bằng cách nào?

Đường đi chính của booking 1–1:

```text
Scheduling commit booking + outbox vào cùng database
  → OutboxPublisher gửi sự kiện BookingConfirmed tới RabbitMQ
  → BookingEventConsumer của Notification nhận sự kiện
  → BookingEventProjector lưu notification và reminder
  → ReminderWorker gọi ProcessDueReminders để lấy reminder đến hạn
  → SmtpEmailSender kiểm lại dữ liệu rồi gửi email
```

**Outbox** là bảng chứa sự kiện cần gửi, ghi cùng transaction với booking. **RabbitMQ** chuyển sự kiện giữa hai ứng dụng. **Consumer** là code nhận sự kiện. **Projector** chuyển dữ liệu sự kiện thành những bản ghi Notification cần sử dụng. Các tên này chỉ từng công việc cụ thể trong chuỗi, không phải bốn service mới.

Booking commit thành công không đồng nghĩa email đã gửi. Hệ thống chấp nhận một độ trễ giữa trạng thái booking và các tác vụ phía Notification. Đây là **eventual consistency**: các phần dữ liệu liên quan được cập nhật qua sự kiện sau đó, thay vì cùng một transaction xuyên tất cả service.

Trong [BookingEventProjector.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Application/BookingEventProjector.cs>), mỗi người nhận — học viên và gia sư — được tạo reminder với thời điểm:

```csharp
startAtUtc.AddHours(-1) > now ? startAtUtc.AddHours(-1) : now
```

Nếu buổi bắt đầu 19:00 và sự kiện xử lý lúc 15:00, lịch nhắc là 18:00. Nếu đến 18:30 mới tạo lịch nhắc cho buổi 19:00, thời điểm nhắc là “bây giờ”, không phải đặt một công việc vào quá khứ rồi chờ một mốc đã qua. Trước lúc gửi vẫn phải kiểm buổi học còn hiệu lực và chưa bắt đầu.

Đây là chính sách trước **một giờ** đang có. Đề bài nói “trước X giờ”; hiện không có cơ chế cấu hình X tùy ý cho từng người trong phần code này. Không nên trình bày như đã có lựa chọn nhắc trước 15 phút, 2 giờ hoặc một ngày.

## 3. Worker biết công việc nào đến hạn?

[ReminderWorker.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Workers/ReminderWorker.cs>) chạy vòng lặp: xử lý công việc → nghỉ 15 giây → xử lý tiếp, cho đến khi ứng dụng dừng. Worker gọi [ProcessDueReminders.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Application/ProcessDueReminders.cs); processor mới là nơi lấy và xử lý tối đa 20 reminder trong một lượt.

Nó không đọc toàn bộ bảng rồi gửi tất cả. Truy vấn chọn công việc có `scheduled_for_utc <= now`, đã tới `next_attempt_at_utc`, và đang Pending hoặc Processing nhưng lease đã hết. Công việc được sắp theo thời điểm nhắc; mỗi lần lấy một hàng.

**ScheduledForUtc** là thời điểm nghiệp vụ muốn nhắc. **NextAttemptAtUtc** là thời điểm được phép thử gửi tiếp theo. Hai thời điểm khác nhau vì một reminder đến hạn có thể vừa gửi thất bại và cần chờ trước khi thử lại.

15 giây là thời gian nghỉ **sau lượt xử lý**, không phải bảo đảm mọi email được gửi trong 15 giây kể từ lúc đến hạn. Lượt trước có thể đang gửi nhiều email, dependency có thể chậm, hoặc hàng đợi có thể lớn. Do đó đây là tác vụ gần thời điểm mong muốn, không phải hệ thống thời gian thực cứng cam kết đúng từng giây.

## 4. Nếu hai worker cùng thấy một reminder?

Truy vấn dùng:

```sql
FOR UPDATE SKIP LOCKED
LIMIT 1
```

`FOR UPDATE` khóa hàng đang chọn trong transaction. `SKIP LOCKED` cho worker khác bỏ qua hàng đang bị khóa để tìm việc khác. Nó tránh để hai worker cùng xử lý một hàng ngay trong khoảng khóa được giữ.

Sau khi chọn, `TryClaim` chuyển reminder sang Processing và đặt lease hai phút. **Lease** là thời hạn quyền xử lý tạm; nếu một công việc Processing bị bỏ dở, điều kiện hết lease cho phép thu hồi theo quy tắc của worker. Code hiện giữ row lock qua cả bước gửi có timeout và commit. Nếu transaction bị rollback do tiến trình chết, thay đổi trạng thái chưa commit cũng rollback; không nên cho rằng mọi lần crash đều để lại Processing đã lưu.

Các trạng thái trong [DeliveryStatus.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Domain/DeliveryStatus.cs) có thể hiểu như sau:

| Trạng thái | Ý nghĩa |
|---|---|
| Pending | Đang chờ tới hạn hoặc chờ lần thử lại |
| Processing | Được nhận xử lý theo lease |
| Sent | Lần gửi đã thành công theo kết quả trả về của sender |
| Failed | Đã thất bại đủ số lần cho phép |
| Cancelled | Không còn cần gửi hoặc không đáp ứng điều kiện gửi |

Sent không chứng minh người nhận đã đọc email, thậm chí không chứng minh email nằm trong inbox thay vì spam. Nó phản ánh kết quả gửi mà ứng dụng quan sát được.

## 5. Kiểm tra lại trước khi gửi để tránh nhắc buổi đã hủy

Thông tin trong reminder có thể cũ. [SmtpEmailSender.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Email/SmtpEmailSender.cs), nằm riêng trong Infrastructure/Email, đọc lại tài khoản người nhận: tài khoản phải còn hoạt động và cài đặt EmailReminders phải cho phép. Sau đó nó gọi endpoint nội bộ lấy thông tin buổi học với service token scope `reminders.read`.

Nếu buổi không còn tồn tại, không còn active, đã bắt đầu, hoặc người nhận booking không đúng thành viên, sender dùng cơ chế suppressed để không gửi. Processor chuyển reminder sang Cancelled thay vì coi đó là lỗi SMTP cần thử lại liên tục.

Sự kiện BookingCancelled cũng hủy reminder chưa Sent. Projector lưu dấu sự kiện đã xử lý để tránh áp dụng lại cùng event, và có xử lý tình huống nhận sự kiện hủy/xác nhận khác thứ tự. Dù vậy, kiểm tra trước khi gửi vẫn là cần thiết vì đường truyền sự kiện có độ trễ.

Vẫn tồn tại khoảng rất ngắn giữa lần kiểm cuối và lúc SMTP nhận email: buổi học có thể bị hủy ngay trong khoảng đó. Không có transaction chung giữa database booking và hộp thư người nhận để xóa mọi race như vậy. Báo cáo cần nói đúng mức bảo đảm, không dùng câu “tuyệt đối không bao giờ gửi nhầm”.

## 6. Gửi lỗi thì làm gì?

Mỗi lần gửi có cancellation timeout 10 giây. Nếu lỗi, worker ghi DeliveryAttempt, lưu lỗi và tăng Attempts. Chưa đủ năm lần thất bại thì reminder trở lại Pending và đặt thời điểm thử tiếp theo theo công thức:

```text
chờ min(300, 2^Attempts × 10) giây
```

Với các lần thất bại 1, 2, 3, 4, khoảng chờ lần lượt là 20, 40, 80, 160 giây. Đến lần thất bại thứ năm, trạng thái thành Failed nên không lên lịch retry tự động tiếp bằng nhánh này. Đây là **backoff**: giãn thời gian thử để tránh dồn request vào dependency đang lỗi.

Một vấn đề khó hơn: SMTP đã nhận email nhưng tiến trình chết trước khi commit trạng thái Sent. Khi công việc được xử lý lại, email có thể được gửi lần nữa. Row lock, lease và chống lặp sự kiện không loại bỏ hoàn toàn khoảng hở giữa hệ thống gửi mail và database. Vì vậy không thể tuyên bố exactly-once email delivery chỉ dựa vào cơ chế hiện có.

## 7. Nhắc lịch khóa học liên quan thế nào?

Notification còn đăng ký `CourseReminderSync` trong [Program.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Program.cs>). Nó là nguồn đồng bộ lịch nhắc khóa học, khác với booking nhận sự kiện qua RabbitMQ. Khi gửi, sender phân biệt loại `CourseOneHour` để gọi endpoint nhắc khóa học của Tutor thay vì endpoint booking của Scheduling.

Điểm chung là ReminderWorker xử lý các bản ghi đến hạn và sender xác minh lại dữ liệu. Điểm khác là cách lịch nhắc được tạo và nguồn thông tin buổi học. Không nên vẽ mọi reminder đều xuất phát từ BookingConfirmed.

## 8. Những giới hạn cần ghi trong báo cáo

Reminder chạy trong Notification nên dừng cùng tiến trình này; các lịch đã lưu vẫn ở database, nhưng thời điểm gửi phụ thuộc việc ứng dụng hoạt động lại. Polling và giới hạn batch tạo độ trễ khi tải cao. Gửi email là tác động bên ngoài, không thể rollback giống một hàng database.

Các cơ chế đang có xử lý những vấn đề thực tế: lưu lịch bền vững, nhận việc bằng khóa, retry có giãn cách, kiểm quyền/cài đặt và trạng thái buổi học trước gửi. Những cải tiến như tùy chọn X giờ, tách tiến trình worker riêng hoặc đo độ trễ hàng đợi cần được trình bày là hướng mở rộng, không phải tính năng hiện tại.

Đọc các tình huống đã viết trong [ReminderScheduleTests](<../../../tests/Notification/TutorMatching.Notification.Tests/ReminderScheduleTests.cs>), [BookingEventProjectorTests](<../../../tests/Notification/TutorMatching.Notification.Tests/BookingEventProjectorTests.cs>) và [MultiInstanceRecoveryTests](<../../../tests/Notification/TutorMatching.Notification.Tests/MultiInstanceRecoveryTests.cs>). Lần cập nhật tài liệu này đối chiếu source, không phải kết quả chạy lại toàn bộ hệ thống email.
