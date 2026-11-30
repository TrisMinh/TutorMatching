# Đối chiếu docs với cấu trúc feature — 30/11/2026

[Mục lục báo cáo](README.md)

Căn cứ: source của commit `f5f92e1` trong cùng checkout. Phạm vi lần này là nội dung Markdown hiện hành, không phải thay đổi runtime hoặc chạy lại bộ kiểm thử phần mềm.

## Những điểm đã phát hiện và sửa

- DI: endpoint được ASP.NET cung cấp dependency rồi gọi static Application handler; không nói framework tự inject vào CreateHoldAsync bên trong Application.
- DDD và phân tầng: điều phối booking/course ở Application; Domain giữ quy tắc mô hình; persistence chung vẫn ở cấp service. Ghi rõ Application còn dùng EF Core, không gọi là Hexagonal thuần.
- Worker: tách ReminderWorker, ProcessDueReminders, IEmailSender, SmtpEmailSender và DeliveryStatus đúng file hiện tại; bổ sung đăng ký singleton/scoped trong bài khởi động.
- Gateway: tách Search/Application và Search/Domain, Schedule/Application; sửa trích đoạn thuật toán cũ và mô tả truy vấn song song/lọc trước phân trang.
- Redis: bỏ mô tả sáu khóa có mốc trước start; thay bằng bốn khóa thời gian và một metadata key; giải thích ca liền kề bằng ví dụ.
- API: bổ sung BusyTimes, lịch tổng hợp /schedule/me; sửa quyền Student internal profile, ý nghĩa total và trạng thái JSON thông báo.
- Bản đồ file: thay danh sách 572 file từ commit cũ bằng chỉ mục theo module/thao tác của source hiện tại.
- Chương giới hạn: phân biệt lỗi đã sửa với giới hạn còn có; không giữ lỗi cũ như hiện trạng.
- Bổ sung vị trí module và persistence cho tài liệu tra cứu cả năm service.

## Cách kiểm chứng tài liệu

Kiểm tra liên kết Markdown tới file/thư mục trong checkout; tìm các tên file đã tách và câu mô tả cũ; đối chiếu Program, endpoint, use case, model và adapter thực tế. Báo cáo/kế hoạch lịch sử ở nhóm 04/99 được giữ nguyên ngữ cảnh ngày tháng, không tự viết lại như kết quả hiện tại.
