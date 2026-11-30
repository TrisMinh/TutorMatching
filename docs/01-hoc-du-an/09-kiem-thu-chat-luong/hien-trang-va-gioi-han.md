# Hiện trạng và giới hạn: tránh hiểu thiết kế thành bảo đảm đã có

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Bốn tình huống giúp nhận ra giới hạn ngay trên ứng dụng

| Hiện tượng có thể gặp | Chỗ code giải thích nguyên nhân | Ý nghĩa chính xác |
|---|---|---|
| Thấy giờ trống nhưng Continue thất bại | [SearchCompositionService.cs](<../../../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs>) và [RedisBookingHoldStore.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs>) | Tìm kiếm chưa dành chỗ; hold kiểm tra trạng thái mới hơn |
| Hai buổi sát nhau bị chặn giữ chỗ | [RedisBookingHoldStore.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs>) | Bộ khóa ±30 phút giao nhau dù hai khoảng 60 phút chỉ chạm biên |
| Booking đã thành công, thông báo đến muộn | [OutboxPublisher.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxPublisher.cs>) | Worker chuyển sự kiện sau transaction; có retry và giới hạn thử |
| Chat không hiện tức thì | [MessagesScreen.tsx — dòng 68](<../../../src/Web/TutorMatching.Web/src/shared/MessagesScreen.tsx>) | Màn hình lấy tin bằng polling, không dùng WebSocket |

Những ví dụ này giúp đọc đúng các từ “realtime”, “chống trùng”, “HA”, “reliable” nếu gặp trong tài liệu cũ. Muốn biết dự án làm tới đâu phải nối từ hành vi tới đường code cụ thể, không suy ra từ tên công nghệ.

Ví dụ PostgreSQL dùng khoảng `[)` nên 19:00–20:00 và 20:00–21:00 không trùng. Redis lại dựng mốc ±30 phút nên hai bộ khóa giao nhau. Cả hai cùng có mặt trong dự án; mô tả chung “hệ thống cho phép buổi liền kề” sẽ bỏ sót bước hold. Giải thích đúng phải nói rõ lớp nào cho phép, lớp nào đang chặn dư.

Tương tự, có ba Scheduling replica chỉ cho biết nhiều tiến trình Scheduling. Các database, Redis, broker và service khác phải được xem riêng; không thể suy ra toàn hệ thống không có điểm lỗi đơn. Các mục còn lại của chương phân biệt implementation quan sát được với thiết kế dự kiến và cải tiến chưa được triển khai.
<!-- project-walkthrough:end -->

Chương này gom các khác biệt ảnh hưởng cách hiểu dự án. Đây là rà soát tĩnh tại commit `90a0241`; các rủi ro suy ra từ mã được ghi như vậy, không trình bày như lỗi đã tái hiện trên hệ thống chạy thật.

## Thiết kế ban đầu và implementation

| Chủ đề | Tài liệu cũ/điều dễ suy đoán | Mã hiện tại |
|---|---|---|
| Cấu trúc service | Bốn project Domain/Application/Infrastructure/API | Chủ yếu một Api project, chia folder |
| Phạm vi | Booking và notification | Có thêm course, messaging, settings, recovery, verification |
| Student onboarding | Luôn phải hoàn thiện trước mọi màn | Bootstrap profile, frontend gate bỏ qua Student |
| Gateway composition | Gọi Tutor/Scheduling song song | Tutor trước, Scheduling batch sau |
| Search total | Tổng số tutor còn slot | Tổng trước lọc availability trong một trang |
| Reminder | 24 giờ và 1 giờ | OneHour/CourseOneHour hiện được tạo |
| ID | Mọi ID là UUID | Course string, chat message long, phần lớn còn lại UUID |
| Enum JSON | Mọi enum là string | Có string thủ công và enum dạng số |
| Error shape | Problem Details đồng nhất | Còn nhiều `{error}`/`{code,error}` |
| Event envelope | Một JSON envelope chuẩn dùng chung | Metadata AMQP + payload riêng, casing hỗn hợp |
| Notification ownership | Mọi notice ở Notification DB | Course notices ở Tutor DB, frontend ghép |
| Migration | Job riêng trước deploy | Service MigrateAsync lúc khởi động |
| Observability | OTel/Serilog/metrics đầy đủ | Logging/ID/health cơ bản; chưa thấy bộ tích hợp đó |
| CI | Pipeline tự động đã đủ | Không thấy `.github/workflows` ở bản căn cứ |
| HA | Toàn hệ thống nhiều bản sao | Chỉ Scheduling 3; nhiều điểm lỗi đơn còn lại |
| Security nâng cao | mTLS/PKI từ nhánh khác | Không hiện diện trong bản đang giảng |

## Những bảo đảm có cơ chế rõ

Booking cùng Tutor/Student không overlap được cưỡng chế bằng PostgreSQL exclusion constraints trên Confirmed. Booking/outbox cùng transaction bảo vệ việc mất ý định phát sự kiện ở ranh giới commit. Inbox Event ID và transaction chống duplicate projection. Membership chat ngăn người ngoài đọc/gửi theo đường endpoint public đã xét.

Các bảo đảm này có phạm vi: constraint booking không bao trùm course database; inbox không chống trùng SMTP sau external send; owner check trên endpoint public không tự siết internal endpoint khác.

## Các điểm cần biết về scheduling

**Redis hold giữ quá rộng.** Tập key start−30/start/start+30 khiến slot tiếp giáp có thể xung đột tạm. Ví dụ 19:00–20:00 và 20:00–21:00 cùng cần key 19:30 của một người. Đây là suy luận trực tiếp từ BuildLockKeys.

**Khóa toàn cục giảm song song.** Mọi mutation đi qua tiền tố courses/bookings có thể tranh cùng key, kể cả mark course notice read. Đây không phải khóa theo từng Tutor hay slot.

**Lease không có fencing.** Timeout request 45 giây và TTL 2 phút giảm rủi ro, nhưng không chứng minh chủ khóa cũ không thể tiếp tục ghi nếu cancellation không được tuân thủ hoặc tiến trình treo lâu. Redis là single instance.

**Availability nằm ngoài khóa chung.** Confirm đọc lại nhưng chưa có transaction chung với Tutor update. Thời điểm hold hết hạn và slot trở thành quá khứ giữa đọc/commit cũng cần test chính xác nếu muốn bảo đảm chặt.

**Search chưa phản ánh mọi lịch.** Nó không trừ toàn bộ hold/course/Student calendar. UI cần chấp nhận conflict hợp lệ lúc đặt.

## Những điểm về bảo mật và privacy

**HS256 chung secret:** các service có secret có khả năng ký token. Không có phân tách signer/verifier bằng public key ở bản này.

**Access revocation:** thu hồi refresh không làm mọi JWT access hết hạn ngay. Không thấy middleware kiểm session state trên mọi API.

**Internal authorization:** Student by-user, Tutor availability và slots query chỉ RequireAuthorization; account directory/reminder endpoints thì có Service + scope. Không được đánh đồng hai mức bảo vệ.

**Visibility:** search lọc hidden tutor nhưng direct Tutor detail không áp cùng filter. “Ẩn” hiện chủ yếu là ẩn khỏi một số danh sách, không phải policy bảo mật thống nhất.

**Rate limiting:** bộ đếm in-memory và RemoteIpAddress qua proxy có giới hạn. Chưa thấy global distributed limiter hoặc trusted forwarded-header pipeline đầy đủ.

**Storage/logging:** token trong web storage, release hold proof trong query, secret fallback demo, nhiều DB dùng chung password biến local. Không mô tả đây là cấu hình production đã harden.

## Những điểm về dữ liệu và API

Validation không đồng đều: một số domain exception có thể đi ra handler lỗi chung thay vì 400 thân thiện. Có thể cần xác minh input null, enum số ngoài miền, timezone profile chỉ kiểm độ dài, query range đảo chiều và field quá dài theo từng endpoint.

Tutor AvatarUrl mapping giới hạn 500 ký tự, Student cho 2 triệu. Không suy từ helper nén ảnh shared rằng mọi endpoint lưu avatar có cùng contract.

Notification Status được trả trực tiếp enum ở endpoint trong khi frontend type thường kỳ vọng chuỗi; cần xem lớp normalize/presentation tương ứng. Không lấy kiểu TypeScript làm bằng chứng wire format runtime.

Một số `Location` header chỉ tên đường dẫn mang tính định danh, không có GET handler tương ứng. Ví dụ tạo account trả `/users/{id}` nhưng public users endpoint chính là `/users/me`. Danh mục route thực mới là căn cứ endpoint có tồn tại.

## Những điểm về worker

Email có thể gửi lặp trong khoảng SMTP nhận xong nhưng database chưa commit. Cancel event đến trước Confirmed được xử lý để tránh tạo reminder mới, nhưng notification lịch sử Confirmed vẫn có thể được thêm sau Cancelled.

Course reminder dùng polling cửa sổ tương lai và giới hạn batch; không phải scheduler bền vững bao trùm mọi thời điểm mất dịch vụ. Event version được lưu/truyền, nhưng chưa thấy chiến lược reject/upgrade schema version đầy đủ ở projector.

## Test và health không phải bảo đảm toàn hệ thống

Test integration có thể return sớm khi thiếu biến môi trường. Readiness Notification không test broker/SMTP; readiness Gateway không gọi hết dependency. Cần hiểu đúng đầu ra đang đo.

SearchCompositionService nhận TimeProvider; trong Program Gateway không thấy đăng ký TimeProvider tường minh như các service khác. Đây là điểm cần xác minh DI khi chạy search với đúng framework registrations, không kết luận “search chắc chắn hỏng” chỉ từ việc thiếu một dòng local.

## Ý nghĩa của việc ghi giới hạn

Giáo trình không sửa mã để che các khác biệt. Người đọc cần nắm được cả thiết kế có chủ đích và phần triển khai hiện tại. Một hệ thống có thể phù hợp demo đồ án nhưng vẫn cần hoàn thiện consistency, privacy, validation, telemetry và vận hành trước khi nhận dữ liệu người dùng thật trên Internet.
