# Mã nguồn và tài liệu nằm ở đâu?

[Mục lục học](../README.md)

## Một checkout có cả code và docs

Trong repository chứa ứng dụng, `src/` là mã chạy, `tests/` là kiểm thử, `scripts/` là các lệnh hỗ trợ, còn `docs/` là tài liệu. Những liên kết trong giáo trình được tính từ file Markdown tới code trong cùng checkout, nên không phụ thuộc tên tài khoản Windows.

**Checkout** là bộ file đang mở của một phiên bản Git. **Worktree** là một thư mục làm việc bổ sung của cùng repository. Hai worktree có thể mở hai nhánh khác nhau; sửa file ở một nơi không tự sửa nơi còn lại. Vì thế khi nhìn thấy docs nhưng không thấy src, cần mở đúng checkout chứa ứng dụng.

## Tìm code theo chức năng

| Muốn hiểu | Nơi bắt đầu |
|---|---|
| Xác nhận booking | [ConfirmAsync.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ConfirmAsync.cs) |
| Nhận request đặt lịch và kiểm tra policy | [BookingEndpoints.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs) |
| Quy tắc trạng thái booking | [Booking.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Domain/Booking.cs) |
| Lưu booking vào PostgreSQL | [SchedulingDbContext.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/SchedulingDbContext.cs) |
| Gửi sự kiện sau khi lưu | [OutboxPublisher.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxPublisher.cs) |

Ví dụ khi bấm Confirm, endpoint nhận request rồi gọi Application; Application kiểm tra và ghi booking cùng Outbox; publisher đọc Outbox để gửi sự kiện. Mỗi file có một trách nhiệm, nên đọc một file riêng lẻ không đủ để hiểu toàn bộ luồng.

Đọc [cấu trúc theo nghiệp vụ](../01-kien-truc/cau-truc-theo-nghiep-vu.md) để hiểu vì sao có các tầng Api, Application, Domain và Infrastructure.

## Phân biệt giải thích với bằng chứng

Bài học giúp hiểu cách hoạt động. [Báo cáo kiểm chứng](../../04-bao-cao-kiem-chung/README.md) ghi việc đã chạy/test tại một thời điểm. [Kho lưu trữ](../../99-luu-tru/README.md) giữ thiết kế và kế hoạch cũ. Không dùng số liệu của một báo cáo cũ để khẳng định phiên bản hiện tại đã được kiểm thử.
