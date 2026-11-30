# Tài liệu TutorMatching

Nếu mới đọc dự án, bắt đầu tại **[Một lần đặt lịch từ đầu đến cuối](01-hoc-du-an/00-nhap-mon/bat-dau-tu-mot-lan-dat-lich.md)**, rồi theo [lộ trình học](01-hoc-du-an/README.md). Các bài giải thích khái niệm bằng chức năng và code của TutorMatching, không giao bài tập.

## Chọn đúng nhóm tài liệu

| Nhóm | Dùng khi nào? |
|---|---|
| **[01 · Học dự án](01-hoc-du-an/README.md)** | Muốn hiểu hệ thống từ tổng thể đến chi tiết: kiến trúc, DI, booking, thuật toán, dữ liệu, bảo mật, frontend |
| **[02 · Tra cứu kỹ thuật](02-tra-cuu-ky-thuat/README.md)** | Cần tra hợp đồng API, cấu hình, dữ liệu, sự kiện hoặc sơ đồ; không cần đọc tuần tự |
| **[03 · Chạy và demo](03-chay-va-demo/README.md)** | Muốn chạy Docker, chuẩn bị demo, kiểm thử hoặc xử lý sự cố |
| **[04 · Báo cáo kiểm chứng](04-bao-cao-kiem-chung/README.md)** | Muốn biết đã kiểm tra gì, kết quả tại thời điểm nào và vấn đề nào từng được ghi nhận |
| **[99 · Lưu trữ](99-luu-tru/README.md)** | Cần đối chiếu thiết kế ban đầu, kế hoạch cũ, phân công hoặc báo cáo gốc |

`images/` chỉ chứa hình minh họa được các bài sử dụng.

## Ba điểm thường cần tìm

- [Cấu trúc code mới và vai trò Api/Application/Domain/Infrastructure](01-hoc-du-an/01-kien-truc/cau-truc-theo-nghiep-vu.md).
- [Đăng ký service và Dependency Injection](01-hoc-du-an/01-kien-truc/dang-ky-service-va-di.md).
- [Đề tài yêu cầu gì, dự án đáp ứng bằng thành phần nào?](01-hoc-du-an/11-trong-tam-de-tai/README.md).

## Cách hiểu trạng thái tài liệu

Bài học giải thích cơ chế; tài liệu tra cứu mô tả chi tiết kỹ thuật; báo cáo ghi nhận kết quả có ngày tháng. Một lỗi xuất hiện trong báo cáo cũ không có nghĩa là hiện tại chưa được sửa. Kế hoạch trong kho lưu trữ cũng không phải cam kết rằng chức năng đã có.

Liên kết code là đường dẫn tương đối tới `src/`, `tests/`, `scripts/` trong cùng checkout. Cấu trúc backend hiện tổ chức theo nghiệp vụ; xem bài cấu trúc mới trước khi đọc các trích đoạn lịch sử.

Đợt đối chiếu nội dung 30/11/2026 đã cập nhật bài DI, điểm khởi động, worker, bản đồ file, API và các giới hạn theo cấu trúc feature; xem [biên bản rà docs](04-bao-cao-kiem-chung/2026-11-30-doi-chieu-docs.md).
