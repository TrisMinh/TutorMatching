# Một phiên sử dụng được giải thích xuyên toàn bộ hệ thống

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Theo dõi một buổi 19:00 qua dữ liệu ở từng nơi

Giả sử Lan đặt buổi 19:00–20:00 ngày 05/12/2026, giờ Việt Nam. Giá trị gửi server là `2026-12-05T12:00:00Z`: Z chỉ UTC, không có nghĩa buổi bị đổi sang 12 giờ trưa địa phương. H1/B1/E1 dưới đây là nhãn minh họa để theo dõi; implementation dùng các ID thật.

| Chặng | Dữ liệu | Nằm ở đâu | Code chịu trách nhiệm |
|---|---|---|---|
| Chọn ngày | Candidate giờ bắt đầu | Response tìm kiếm và state UI | [SearchCompositionService.cs](<../../../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs>) |
| Continue | Hold H1, proof, hạn 5 phút | Redis và dữ liệu trả trình duyệt | [RedisBookingHoldStore.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs>) |
| Review | H1 và token để xác nhận | sessionStorage | [BookingFlow.tsx](<../../../src/Web/TutorMatching.Web/src/features/student/BookingFlow.tsx>) |
| Confirm | Booking B1 gắn H1 và event E1 | Hai bảng cùng database Scheduling | [BookingEndpoints.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs>) |
| Worker publish | E1 mang payload về B1 | RabbitMQ sau khi đọc outbox | [OutboxPublisher.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxPublisher.cs>) |
| Gần giờ học | Lịch nhắc người tham gia | Database Notification và SMTP | [ReminderWorker.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Workers/ReminderWorker.cs>) |

Trước Confirm, xóa dữ liệu trình duyệt có thể làm Lan mất màn hình Review nhưng không tự xóa hold Redis; TTL vẫn chạy. Sau Confirm, xóa dữ liệu trình duyệt không xóa B1 trong PostgreSQL. Nếu response Confirm mất, gửi lại H1/proof cho phép tìm lại B1, không cần tạo B2. Nếu E1 bị broker giao lặp, inbox dùng ID E1 để tránh tạo thông báo database lần nữa.

Mỗi ID theo dõi một đối tượng khác nhau. H1 là quyền giữ chỗ tạm; B1 là lịch chính thức; E1 là công việc thông báo sự kiện B1. Một booking có thể có event hủy sau này, nên booking ID không thay cho event ID. Transaction, TTL, idempotency và inbox đều có vai trò ở một chặng cụ thể trong bảng này.
<!-- project-walkthrough:end -->

## Lan đăng ký tài khoản

Lan nhập tên, email, password và chọn Student. React gọi GatewayClient.register. Nginx chuyển `/api` tới Gateway, YARP chuyển auth route tới Identity. Identity kiểm input, hash password, ghi account PendingVerification và gửi mã email. Không có hồ sơ Tutor/Student được ghi bằng một transaction xuyên ba database ở bước này.

Lan nhập mã đúng. Identity kiểm HMAC code, expiry và số lần sai trong transaction khóa account, đổi Active rồi xóa verification row. Email verification chứng minh khả năng nhận thư ở địa chỉ đó, không chứng minh danh tính pháp lý ngoài đời.

## Lan đăng nhập và mở dashboard

Login trả token pair. Client gọi `/users/me` lấy role/tên, lưu session. Khi mở dashboard Student, backend có thể bootstrap profile từ account nếu chưa có. Bootstrap xử lý hai request đồng thời bằng unique UserId và đọc lại hàng thắng.

UI đọc booking và các khóa đã đăng ký qua Gateway. Dữ liệu được biến thành thẻ/lịch; state loading/empty/error diễn tả kết quả hiện tại. Nếu một request cũ về sau khi Lan đổi trang, generation guard ngăn dữ liệu cũ đè màn mới.

## Minh chuẩn bị lịch gia sư

Minh đăng nhập Tutor, tạo profile, gán môn và thay availability 19:00–22:00. Owner lấy từ JWT sub. Môn phải tồn tại/active; availability không chồng và dùng UTC. Tutor DB lưu profile ID khác account ID.

Minh còn tạo một course có session 20:00–21:30. Course nằm Tutor DB; nó không phải row Booking Scheduling. Vì vậy hệ thống cần kiểm course khi Lan thật sự đặt lịch, không chỉ nhìn danh sách booking.

## Lan tìm thời gian

Lan chọn ngày theo giờ Việt Nam. Gateway đổi biên ngày sang UTC, lấy trang Tutor dạy môn đó, rồi batch hỏi Scheduling về booking. SlotComposer tạo candidate 60 phút theo lưới 30 và loại booking overlap.

Search có thể vẫn hiển thị candidate đụng course vì composition hiện chưa trừ mọi course. Điều đó không làm server được phép xác nhận sai: create hold/confirm còn gọi Tutor validation. Đây là ví dụ phân biệt dữ liệu gợi ý cho màn hình với quyết định ghi cuối.

## Lan giữ 19:00–20:00

Request đi tới một Scheduling replica. Middleware lấy global write lock. Handler kiểm hồ sơ, môn, thời gian, course conflict, confirmed booking và account Tutor. Nó tạo Redis hold bằng Lua, chụp policy cancellation 12 giờ và trả hold ID/proof.

Một người khác muốn cùng Tutor lúc 19:30 không lấy được key cần thiết. Lan có thời hạn 5 phút để confirm. Đồng hồ UI là thông tin hỗ trợ; Redis TTL mới quyết định metadata còn tồn tại.

## Lan xác nhận

Confirm có thể tới replica Scheduling khác. Vì Redis/DB dùng chung, replica này vẫn kiểm được hold. Nó kiểm owner/proof, đọc lại availability, tạo Booking Confirmed và OutboxMessage trong cùng transaction PostgreSQL.

Nếu có booking xung đột lọt tới bước ghi, exclusion constraint từ chối. Nếu commit thành công, cleanup Redis diễn ra sau. Lỗi cleanup không làm mất booking đã được xác nhận.

Trong ví dụ ngày học còn vài ngày phía trước, hạn hủy của Lan là 12 giờ trước start. Giá trị này giữ nguyên dù Minh đổi setting sau đó.

## Response bị mất nhưng booking vẫn có

Lan thấy mạng chập chờn. Client retry operation confirm bằng cùng hold/proof theo whitelist. Server tìm SourceHoldId đã có và trả chính Booking cũ sau kiểm proof. Không tạo thêm booking hoặc event mới chỉ vì response đầu không đến trình duyệt.

Điểm này cho thấy API outcome và cảm nhận client có thể lệch tạm thời. Timeout không có nghĩa server chưa làm gì.

## Notification nhận công việc sau

Outbox worker lấy event bằng row lock, publish RabbitMQ, đánh dấu đã phát. Consumer Notification nhận event, khóa projection theo Booking ID, kiểm inbox, lưu hai notification và hai OneHour reminder rồi ACK.

Nếu E bị giao lại, inbox nhận ra Event ID và không nhân đôi notification. Lan có thể thấy booking trước chuông thông báo một chút; đó là độ trễ bất đồng bộ.

## Gần đến giờ học

ReminderWorker claim job đến hạn. Nó hỏi Identity preferences và Scheduling trạng thái hiện tại. Nếu Lan tắt EmailReminders hoặc booking đã hủy, email bị suppress. Nếu hợp lệ, SMTP nhận thư và worker lưu Sent/DeliveryAttempt.

Mailpit giữ thư trong môi trường demo; Gmail có thể gửi ra hộp thư thật khi cấu hình provider phù hợp. Sent không chứng minh Lan đã đọc thư.

## Lan nhắn Minh

Nút Message tutor gửi Tutor ID. Notification xác minh cặp Student/Tutor và tạo hoặc trả conversation hiện có. Lan gửi text với clientMessageId. Server kiểm membership, khóa conversation, ghi message và chống reuse key khác nội dung.

Màn Minh poll sau đó thấy message. Khi ở cuối hội thoại và tab visible, client gửi read cursor; unread giảm. Đây là HTTP polling, không liên quan RabbitMQ booking queue hay một WebSocket connection.

## Minh hủy một course khác

Status update kiểm owner và version, đặt Cancelled và thêm lifecycle notices trong Tutor transaction. Những course sessions bị hủy không tiếp tục được xét như lịch active; reminder kiểm lại sẽ không gửi cho session không còn active.

Chuông UI hợp nhất notice từ Tutor với notification từ Notification. Người dùng thấy một danh sách, nhưng backend có nhiều nguồn dữ liệu vì quyền sở hữu nghiệp vụ khác nhau.

## Một replica Scheduling dừng

HAProxy phát hiện readiness fail và điều phối request mới sang replica còn khỏe. Request đang dở có thể lỗi; DB transaction chưa commit rollback khi session chết, khóa Redis chung có thể phải chờ TTL. Outbox đã commit vẫn còn để worker khác phát.

Nếu chính Redis hoặc Scheduling DB dừng, ba replica không thể biến dependency hỏng thành healthy. Đây là giới hạn thực tế của HA demo.

## Gắn các kỹ thuật với mục đích

| Kỹ thuật | Bài toán được giải quyết trong câu chuyện |
|---|---|
| JWT và owner checks | Biết người gọi và chặn thao tác lên dữ liệu không thuộc họ |
| Database riêng | Mỗi service chịu trách nhiệm một loại sự thật |
| Composition | Ghép dữ liệu phân tán cho màn hình |
| Redis Lua/TTL | Giữ chỗ tạm, tránh tranh chỗ trong khoảng UX |
| Khóa ghi chung | Phối hợp một số ghi course/booking giữa service |
| Exclusion constraint | Chặn booking–booking overlap ở nơi lưu cuối |
| Outbox/inbox | Giữ ý định sự kiện và xử lý giao lặp |
| Background worker | Làm việc không cần giữ HTTP request mở |
| Idempotency | Khôi phục từ phản hồi mất mà không nhân đôi tác động |
| Health/load balancing | Giảm gửi request mới vào replica đã hỏng |

Mỗi kỹ thuật giải một phần cụ thể. Không có một công nghệ duy nhất thay thế tất cả các lớp còn lại.
