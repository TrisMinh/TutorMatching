# Hiện trạng và giới hạn của cấu trúc mới

[Mục lục học](../README.md)

Cập nhật theo code sau refactor ngày 30/11/2026 (`f5f92e1`). Lỗi và số liệu cũ được giữ trong [báo cáo theo ngày](../../04-bao-cao-kiem-chung/README.md); không xem chúng như danh sách lỗi còn tồn tại.

## Những điều đã thay đổi

| Chủ đề | Hiện tại | Code đối chiếu |
|---|---|---|
| Cấu trúc backend | Feature trước, chia Api/Application/Domain/Infrastructure bên trong; một project chạy cho mỗi service | [Hướng dẫn cấu trúc](../01-kien-truc/cau-truc-theo-nghiep-vu.md) |
| Xử lý booking | Endpoint gọi use case; query/transaction nằm ở Application | [ConfirmAsync](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ConfirmAsync.cs) |
| Hai giờ liền kề | Hold dùng các đoạn 30 phút thực sự bị chiếm; 12–13 và 13–14 không dùng chung khóa thời gian | [RedisBookingHoldStore](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs) |
| Phù hợp lịch | Xét booking, session khóa học và giờ bận người dùng khai báo; lọc trước khi phân trang kết quả | [SearchCompositionService](../../../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs) |
| Trạng thái thông báo | ReadStatus có JSON string enum converter; không còn mô tả lỗi enum số cũ như hiện trạng | [ReadStatus](../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Domain/ReadStatus.cs) |
| Hồ sơ Student nội bộ | Yêu cầu role Service và scope student.profile | [StudentEndpoints](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Api/StudentEndpoints.cs) |
| Worker nhắc lịch | Worker điều khiển chu kỳ; processor điều phối xử lý; sender SMTP nằm riêng | [ProcessDueReminders](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Application/ProcessDueReminders.cs) |
| Kiểm thử tích hợp | Thiếu dependency được ghi nhận skip; chế độ REQUIRE_INTEGRATION_TESTS buộc có dependency | [IntegrationDependencies](../../../tests/IntegrationDependencies.cs) |

## Tách thư mục chưa đồng nghĩa với DDD/Hexagonal hoàn chỉnh

Domain không import EF Core, ASP.NET hoặc Redis. Tuy nhiên Application vẫn dùng DbContext để query và mở transaction; một số use case gọi client kỹ thuật trực tiếp. Các module nằm chung project nên trình biên dịch không tạo hàng rào assembly giữa chúng. Kiểm thử kiến trúc giúp phát hiện một số vi phạm thường gặp, không chứng minh mọi dependency đều đúng.

Course vẫn có nhiều property cho phép gán; không phải mọi luật đều được đóng trong aggregate. Tách `SaveCourse.cs` khỏi endpoint giúp tìm và kiểm thử công việc đó dễ hơn, nhưng không tự biến mô hình Course thành rich domain model.

## Tìm thấy giờ trống chưa có nghĩa đã giữ được giờ

Search trả ảnh chụp lịch tại lúc đọc. Người khác có thể giữ/đặt sau đó; danh sách tìm kiếm chưa trừ toàn bộ hold Redis đang tồn tại. Bước CreateHold và Confirm vẫn phải kiểm tra lại. Đây là lý do UI cần xử lý conflict hợp lệ dù kết quả tìm kiếm vừa hiển thị một giờ trống.

Giờ bận bên ngoài là dữ liệu người dùng tự khai báo trong Student BusyTimes. Không có nghĩa hệ thống tự đồng bộ lịch trường học hay Google Calendar. Lịch chưa khai báo thì thuật toán không biết.

## Ghi dữ liệu và gửi sự kiện có những ranh giới khác nhau

Booking và Outbox được lưu cùng transaction; PostgreSQL exclusion constraints bảo vệ booking Confirmed khỏi chồng lấn. Các quy tắc kết hợp course/booking còn dựa vào kiểm tra ứng dụng và khóa ghi lịch chung; không có một transaction SQL bao trùm database của mọi service.

Outbox và consumer có cơ chế retry/idempotency. Gửi SMTP lại là tác dụng bên ngoài database: nếu máy chủ mail đã nhận thư nhưng process chết trước commit Sent, lần retry có thể gửi lại. Không gọi đây là exactly-once email delivery.

Khóa ghi lịch dùng lease Redis và có giới hạn thời gian; không có fencing token để chứng minh một chủ khóa cũ tuyệt đối không tiếp tục làm việc sau khi hết lease. Khóa chung cũng làm giảm mức song song giữa các thao tác không liên quan.

## Bảo mật và vận hành vẫn cần hiểu đúng phạm vi

JWT HS256 dùng secret chung giữa các bên được cấu hình; thu hồi refresh token không tự làm mọi access token đang tồn tại hết hạn ngay. Token frontend được lưu trong sessionStorage hoặc localStorage theo lựa chọn phiên, không chỉ nằm trong RAM. Cần bảo vệ chống XSS và không coi cấu hình demo là cấu hình production đã kiểm định.

Nhiều Scheduling replica không đồng nghĩa mọi database/broker/cache đều có nhiều bản sao. Readiness chỉ đo các dependency thực sự được đăng ký. Kết quả test chức năng không thay thế kiểm thử tải, phục hồi thảm họa hoặc đánh giá bảo mật độc lập.

## Căn cứ kiểm chứng

Bản refactor có 140 backend tests qua với Redis/PostgreSQL, 125 frontend tests, 12 kiểm tra acceptance và kiểm tra lịch trên trình duyệt ở hai kích thước. Phạm vi và giới hạn của lần chạy được ghi tại [báo cáo chuyển cấu trúc](../../04-bao-cao-kiem-chung/2026-11-30-cau-truc-moi.md). Việc cập nhật tài liệu này không phải một lượt chạy lại toàn bộ hệ thống.
