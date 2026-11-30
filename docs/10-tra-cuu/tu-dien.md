# 27. Từ điển thuật ngữ bằng tiếng Việt dễ hiểu

[Mục lục](../README.md)

Các định nghĩa dưới đây dùng đúng ngữ cảnh TutorMatching; phần giải thích sâu nằm trong chương tương ứng.

## Nghiệp vụ và mô hình

| Thuật ngữ | Nghĩa và ví dụ |
|---|---|
| Domain | Lĩnh vực cần giải quyết: lịch dạy/học và các quy tắc liên quan |
| Core domain | Phần tạo giá trị chính; ở đây là matching/scheduling |
| Bounded context | Ranh giới mà một mô hình có nghĩa nhất quán; account khác tutor profile |
| Entity | Đối tượng có ID và vòng đời, như Booking |
| Value object | Đối tượng hiểu qua giá trị, như khoảng TimeSlot |
| Aggregate root | Điểm vào quản lý thay đổi nhất quán của một nhóm dữ liệu |
| Invariant | Quy tắc phải luôn đúng, như booking dài 60 phút |
| Availability | Khoảng gia sư khai báo có thể nhận lịch |
| Slot | Một khoảng cụ thể có thể chọn để học |
| Hold | Giữ tạm có hạn, chưa phải booking |
| Booking | Buổi học 1–1 đã xác nhận hoặc đã hủy |
| CourseSession | Một buổi trong khóa học nhiều buổi/người |
| Enrollment | Quan hệ Student đăng ký một course |
| Snapshot | Chụp giá trị tại thời điểm giao dịch, như policy hủy |
| Projection | Dữ liệu được tạo từ sự kiện để phục vụ một mục đích đọc/xử lý |
| Denormalization | Lưu thêm bản sao giá trị để giảm phụ thuộc đọc, như tên trong notice |

## Backend và API

| Thuật ngữ | Nghĩa và ví dụ |
|---|---|
| Endpoint | Một method + route nhận request, như POST bookings |
| DTO | Cấu trúc dữ liệu qua ranh giới API, không phải nguyên entity database |
| Middleware | Bước xử lý nằm trên pipeline HTTP |
| DI | Đăng ký rồi truyền dependency vào nơi cần dùng |
| Singleton | Một instance trong tiến trình, không phải một instance toàn hệ thống |
| Scoped | Một instance trong scope/request |
| ORM | Ánh xạ object với dữ liệu quan hệ; EF Core là ORM |
| DbContext | Phiên làm việc EF với database |
| LINQ | Cú pháp truy vấn C# có thể được EF dịch thành SQL |
| Async/await | Chờ I/O không chặn thread theo cách đồng bộ thông thường |
| CancellationToken | Tín hiệu yêu cầu hủy hợp tác, không tự rollback việc đã commit |
| Reverse proxy | Server nhận rồi chuyển request tới backend |
| Gateway | Cửa vào API thống nhất, có thể route và ghép dữ liệu |
| BFF | Backend phục vụ nhu cầu riêng một frontend; composition ở đây mang tính BFF mỏng |
| Composition | Tổng hợp dữ liệu nhiều nguồn thành response cho một nhu cầu |
| Contract | Thỏa thuận method/input/output/quyền/lỗi giữa hai bên |
| OpenAPI | Định dạng mô tả HTTP API cho máy đọc |
| Breaking change | Thay đổi khiến consumer cũ không còn hoạt động đúng |

## Dữ liệu và đồng thời

| Thuật ngữ | Nghĩa và ví dụ |
|---|---|
| Transaction | Nhóm thay đổi được commit/rollback như một đơn vị database |
| Commit | Xác nhận thay đổi của transaction |
| Rollback | Bỏ thay đổi chưa commit của transaction |
| Atomicity | Không để một phần thao tác thành công dang dở |
| Isolation | Quy tắc các transaction đồng thời ảnh hưởng/nhìn thấy nhau |
| Serializable | Mức cô lập hướng tới kết quả tương đương một thứ tự tuần tự |
| Unique constraint | Cấm trùng một giá trị/tổ hợp khóa |
| Exclusion constraint | Cấm tổ hợp điều kiện đồng thời đúng, như cùng Tutor và range overlap |
| GiST | Cơ chế index tổng quát hỗ trợ các phép tìm như quan hệ giữa range |
| Foreign key | Tham chiếu có ràng buộc tới hàng khác trong database |
| Migration | Bước thay đổi schema theo phiên bản |
| Race condition | Kết quả sai phụ thuộc cách các request xen kẽ |
| Optimistic concurrency | Phát hiện version cũ khi ghi, thay vì khóa suốt lúc đọc/sửa |
| Pessimistic lock | Lấy khóa để giới hạn các thay đổi cạnh tranh |
| Advisory lock | Khóa do các đoạn ứng dụng chủ động thống nhất dùng |
| SKIP LOCKED | Bỏ hàng đang bị worker khác khóa để nhận việc khác |
| TTL | Thời gian key còn được giữ trước khi hết hạn |
| Lease | Quyền xử lý có thời hạn, cần xét chủ cũ khi hết hạn |
| Fencing token | Số thứ tự cho nơi ghi từ chối chủ khóa lỗi thời; chưa có trong khóa Redis này |
| Idempotency | Lặp cùng ý định không tạo thêm tác động ngoài lần đầu |
| Eventual consistency | Các bản dữ liệu đồng bộ sau một khoảng trễ |

## Messaging và phục hồi

| Thuật ngữ | Nghĩa và ví dụ |
|---|---|
| Event | Thông báo điều đã xảy ra, như BookingConfirmed |
| Broker | Thành phần chuyển/lưu đợi message; RabbitMQ |
| Exchange | Nơi phân loại message đến queue theo quy tắc |
| Binding | Quy tắc nối exchange với queue |
| Routing key | Nhãn message dùng để chọn binding |
| Queue | Hàng công việc chờ consumer |
| Publisher confirm | Broker xác nhận nhận trách nhiệm message, chưa phải consumer xử lý xong |
| Consumer ACK | Consumer báo message đã được xử lý theo quy trình |
| Outbox | Ý định phát sự kiện lưu cùng transaction nghiệp vụ |
| Inbox | Dấu đã xử lý Event ID để tránh projection lặp |
| At-least-once | Đường giao có thể giao lặp; consumer cần idempotency |
| DLQ | Hàng giữ message không xử lý được sau chính sách lỗi |
| Poison message | Message có dữ liệu không xử lý được, ví dụ JSON sai |
| Backoff | Tăng thời gian nghỉ giữa các lần thử |
| Jitter | Độ ngẫu nhiên để các bên không retry đồng loạt |
| Circuit breaker | Tạm ngừng gọi dependency khi lỗi vượt ngưỡng; chưa có tích hợp chung ở đây |
| Graceful degradation | Giữ phần chức năng có ích khi phần phụ lỗi |
| Fail closed | Không đủ điều kiện an toàn thì từ chối thay vì cứ cho qua |

## Security, frontend và vận hành

| Thuật ngữ | Nghĩa và ví dụ |
|---|---|
| Authentication | Xác thực danh tính người gọi |
| Authorization | Quyết định danh tính đó có được làm hành động cụ thể không |
| RBAC | Phân quyền theo role; vẫn cần owner/membership |
| Claim | Một thông tin trong token, như sub/role |
| Scope | Nhãn năng lực hẹp được endpoint kiểm |
| Bearer | Người giữ token có thể dùng nó để truy cập |
| Hash | Dấu kiểm một chiều, không dùng để giải mã lại mật khẩu |
| HMAC | Mã xác thực dùng secret chung |
| TLS | Bảo vệ dữ liệu trên đường truyền |
| XSS | JavaScript không mong muốn chạy trong origin ứng dụng |
| CSRF | Lợi dụng phiên trình duyệt để gửi hành động từ website khác |
| CORS | Chính sách trình duyệt về đọc response giữa origin, không phải kiểm đăng nhập |
| BOLA/IDOR | Thiếu kiểm quyền object khi người dùng đổi ID |
| Polling | Client hỏi định kỳ; chat đang dùng cơ chế này |
| Cursor | Mốc tiếp tục đọc dữ liệu, như message ID cuối |
| SPA | Ứng dụng web điều hướng/render nhiều màn trong một shell phía browser |
| Hook | Hàm React dùng state/effect và tái sử dụng logic |
| Image/container | Mẫu môi trường chạy / bản thực thi từ mẫu đó |
| Volume | Dữ liệu ngoài vòng đời thay thế container |
| Service discovery | Tìm địa chỉ service; dự án dùng Docker DNS |
| Replica | Một bản chạy của cùng service |
| HA | Tăng khả năng tiếp tục phục vụ khi thành phần lỗi; phải nêu rõ phạm vi |
| Readiness/liveness | Sẵn sàng nhận việc / tiến trình có đang hoạt động |
| RPO/RTO | Mức mất dữ liệu theo thời gian / mục tiêu thời gian khôi phục |
| CI/CD | Kiểm tra tích hợp và cung cấp/triển khai tự động; không thấy pipeline đầy đủ trong bản này |
| ADR | Bản ghi quyết định kiến trúc và lý do/đánh đổi |
