# Thông báo, reminder và tác vụ nền

[Mục lục](../../README.md)

**Đối chiếu đề tài, cập nhật 29/11/2026:** [Giải thích bằng tình huống và mã nguồn hiện tại](../11-trong-tam-de-tai/nhac-lich-va-tac-vu-nen.md). Phần này làm rõ thuật toán và giới hạn; các trích đoạn cũ bên dưới có thể phản ánh phiên bản trước khi sửa lỗi.

<!-- project-walkthrough:start -->
## Một email nhắc buổi 19:00 được gửi qua những bước nào?

BookingConfirmed được Notification xử lý để tạo thông báo trong ứng dụng và lịch nhắc. Với buổi 19:00 đặt đủ sớm, lịch nhắc một giờ trước rơi vào 18:00. Thông báo trong hộp thư ứng dụng và email nhắc là hai kết quả khác thời điểm; có thông báo xác nhận không có nghĩa email đã gửi.

ReminderWorker gọi ProcessDueReminders rồi nghỉ 15 giây trước lượt tiếp theo. Processor là nơi chọn lịch đã tới hạn và điều phối gửi. Nó không tạo một đồng hồ riêng trong RAM cho từng booking, nên khởi động lại vẫn có thể tìm công việc trong database. Ngay trước khi gửi email, code kiểm tra lại:

**Code thật:** [SmtpEmailSender.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Email/SmtpEmailSender.cs>)

```csharp
var account = await directory.GetAsync(recipientUserId, cancellationToken);
if (account is null || !account.Active || !account.Settings.EmailReminders) throw new ReminderSuppressedException();
var isCourse = await db.ReminderSchedules.AnyAsync(r => r.BookingId == bookingId && r.RecipientUserId == recipientUserId && r.ReminderType == "CourseOneHour", cancellationToken);
var target = isCourse ? $"/internal/v1/course-reminders/{bookingId}?recipient={recipientUserId}" : $"/internal/v1/reminders/{bookingId}";
using var request = new HttpRequestMessage(HttpMethod.Get, target);
request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",
    TutorMatching.BuildingBlocks.Security.AccountDirectoryClient.CreateToken(configuration, "reminders.read"));
using var response = await clients.CreateClient(isCourse ? "tutor-reminders" : "scheduling-reminders").SendAsync(request, cancellationToken);
if (response.StatusCode == HttpStatusCode.NotFound) throw new ReminderSuppressedException();
response.EnsureSuccessStatusCode();
var details = await response.Content.ReadFromJsonAsync<ReminderDetails>(cancellationToken) ?? throw new InvalidOperationException("Missing reminder context.");
if (!details.Active || details.StartAtUtc <= clock.GetUtcNow() || (!isCourse && details.StudentUserId != recipientUserId && details.TutorUserId != recipientUserId)) throw new ReminderSuppressedException();
```

Đọc theo thứ tự: hỏi Identity tài khoản còn active và có bật email reminder không; xác định đây là buổi booking hay course session; gọi endpoint nội bộ lấy tình trạng mới nhất; nếu không tồn tại hoặc không còn phù hợp thì bỏ gửi. Token mang scope `reminders.read` là quyền của worker, không phải token học viên được lưu từ hôm đặt lịch.

Ví dụ Lan tắt email lúc 17:59: lịch nhắc có thể đã được tạo từ trước, nhưng kiểm tra settings trước lúc gửi có thể ngăn email. Tương tự, buổi vừa hủy không nên được nhắc chỉ vì một hàng reminder cũ còn tồn tại. Worker còn kiểm tra người nhận có đúng người tham gia không.

Khi nhiều worker chạy, hàng reminder được khóa `FOR UPDATE SKIP LOCKED`; gửi có timeout 10 giây và transaction chốt trạng thái sau đó. Vẫn tồn tại cửa sổ SMTP đã nhận thư nhưng process chết trước khi ghi Sent: lần thử lại có thể gửi trùng. Khóa database ngăn tranh việc đồng thời, không biến SMTP thành một phần của transaction PostgreSQL.

Nhắc khóa học được [CourseReminderSync.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Workers/CourseReminderSync.cs>) đồng bộ từ session của Tutor service. Trường `booking_id` trong dữ liệu reminder có thể chứa session ID cho loại CourseOneHour; đọc tên cột mà bỏ qua loại reminder sẽ hiểu sai đối tượng đang được nhắc.
<!-- project-walkthrough:end -->

## Notification và reminder là hai việc khác nhau

Notification là bản ghi để hiện trong ứng dụng: booking confirmed/cancelled, unread/read. Reminder là công việc cần chạy gần giờ học, có lịch đến hạn, số lần thử và trạng thái gửi.

Một booking xác nhận có thể tạo ngay notification cho hai người, nhưng email reminder chỉ đến hạn sau đó. Người dùng tắt email không nhất thiết đồng nghĩa xóa lịch booking hoặc xóa mọi dữ liệu notification đã có.

## Ba background service trong Notification

| Worker | Nguồn công việc | Nhịp chính |
|---|---|---|
| BookingEventConsumer | Queue RabbitMQ | Đợi message được giao |
| CourseReminderSync | API Tutor về session sắp tới | Poll mỗi 30 giây |
| ReminderWorker | reminder_schedules trong database | Quét mỗi 15 giây |

`BackgroundService` chạy trong tiến trình Notification API, không phải một container worker riêng trong cấu hình này. Nó có vòng đời độc lập với từng HTTP request nhưng dừng khi process/container Notification dừng.

## Booking reminder

Projector tạo reminder loại `OneHour` cho Student và Tutor. Nếu giờ bắt đầu trừ một giờ đã qua, ScheduledForUtc được đặt về hiện tại để worker kiểm sớm. Trước khi gửi vẫn kiểm buổi học chưa bắt đầu và còn active.

Code hiện không tạo reminder 24 giờ như baseline cũ. Không nên thấy tài liệu có “24h và 1h” rồi kết luận cả hai đang chạy.

## Course reminder không đến từ booking event

CourseReminderSync gọi Tutor hỏi các session bắt đầu trong một giờ tiếp theo, lấy từng recipient gồm Tutor và Student enrollment active. Nó insert processed-event marker và `CourseOneHour` reminder bằng `ON CONFLICT DO NOTHING`.

Unique key làm lần poll sau không tạo reminder đôi. Ở đây cột `booking_id` trong reminder có thể giữ **CourseSession ID** khi reminder type là CourseOneHour. Tên cột lịch sử không phản ánh đầy đủ ý nghĩa mới; worker phân biệt bằng type.

Poll có giới hạn số session ở API và cửa sổ thời gian. Nếu Notification ngừng quá lâu rồi khởi động sau khi một buổi đã bắt đầu, việc không gửi reminder trễ là hợp lý theo mã. Không có cam kết mọi reminder bị bỏ lỡ sẽ được gửi bù vô điều kiện.

## Nhận một công việc bằng claim

Worker chọn một reminder đến hạn, Pending hoặc Processing hết lease, dùng transaction và `FOR UPDATE SKIP LOCKED`. Nó chuyển Processing, đặt lease 2 phút và giữ row lock trong thời gian gửi có deadline 10 giây.

**Lease** là quyền xử lý có thời hạn, không phải quyền sở hữu mãi mãi. Một worker chết không nên khiến job mắc Processing vĩnh viễn. Row lock và lease giúp các instance phối hợp, nhưng external side effect như SMTP vẫn có giới hạn riêng.

## Kiểm lại ngay trước gửi

`SmtpEmailSender` không chỉ lấy địa chỉ từ event cũ. Nó gọi Identity để kiểm account active và EmailReminders. Nó gọi Scheduling hoặc Tutor để xác minh buổi còn hiệu lực, recipient đúng, giờ bắt đầu còn ở tương lai.

Nếu Student đã rút course hoặc Tutor đã hủy buổi, reminder bị suppress/cancel. Nếu dependency lỗi tạm, worker ghi thất bại và lên lịch thử lại. “Không nên gửi” khác “không gửi được”: một bên là quyết định nghiệp vụ, bên kia là lỗi cần retry.

## Trạng thái gửi

Reminder có Pending, Processing, Sent, Cancelled, Failed. DeliveryAttempt lưu kênh, lượt, thời gian và mã lỗi. Thất bại tối đa 5 lần theo lời gọi MarkFailed trong worker, sau đó không tự thử mãi.

Sent nghĩa là code đã hoàn tất thao tác gửi theo SMTP client và lưu trạng thái; không chứng minh người nhận đã mở email. Email delivery/open tracking là một hệ thống khác chưa có ở đây.

## Vì sao email vẫn có thể trùng?

SMTP nhận thư xong, process chết trước database commit Sent. Lần sau job chưa được đánh dấu đã gửi, nên worker có thể gửi lại. Transaction PostgreSQL không bao gồm máy chủ SMTP.

Do đó “inbox chống duplicate event” và “email không bao giờ trùng” là hai tuyên bố khác nhau. Muốn bảo đảm external delivery mạnh hơn cần provider có idempotency hoặc cơ chế reconciliation phù hợp; hiện không thấy cơ chế đó.

## Mailpit và Gmail

Mailpit là hộp thư demo nhận SMTP để xem email local; không cần gửi tới hộp thư người dùng thật. `EMAIL_PROVIDER` chọn mailpit hoặc gmail. SMTP settings chọn host/port/TLS theo provider và kiểm cấu hình.

Với Gmail, app dùng STARTTLS; đó là nâng kết nối SMTP lên TLS, không phải mã hóa nội dung end-to-end để chỉ người nhận đọc được. Tài liệu này không chép secret trong `.env`.

Email reminder hiện định dạng giờ theo `Asia/Ho_Chi_Minh`, không lấy timezone profile cho mọi người nhận. Người ở múi giờ khác cần hiểu đây là giới hạn trình bày hiện tại.

## API notification và chuông ở frontend

`GET /notifications` lấy notification đúng recipient, hỗ trợ phân trang/trạng thái. `PUT /notifications/{id}/read` chỉ đánh dấu bản của người gọi.

Frontend còn ghép course lifecycle notice và enrollment notice từ Tutor, sắp xếp theo thời gian và trả trạng thái partial nếu một nguồn lỗi. Đây là composition ở client, khác composition search ở Gateway. Tổng danh sách ghép bị giới hạn và `total` không phải một truy vấn phân trang hợp nhất hoàn hảo xuyên database.

Nguồn: `NotificationEndpoints.cs`, `NotificationItem.cs`, `ReminderWorker.cs`, `CourseReminderSync.cs`, `GatewayClient.ts`.
