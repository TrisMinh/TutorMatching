# Chuyển sang cấu trúc theo nghiệp vụ

Bắt đầu 30/11/2026. Giữ kiến trúc microservices, URL, quyền, JSON, database và migration IDs. Nhánh: codex/feature-architecture-20261130.

1. Gom từng nghiệp vụ thành module có Api/Application/Domain/Infrastructure; persistence dùng chung đặt tại Infrastructure/Persistence của service.
2. Tách xử lý khỏi endpoint: endpoint khai báo route/quyền, chuyển context và ánh xạ kết quả; Application điều phối use case; Domain chứa mô hình/quy tắc; Infrastructure chứa triển khai Redis, SMTP, JWT, HTTP, database.
3. Tách Gateway thành Search và Schedule; không tạo Domain giả cho phần chỉ tổng hợp dữ liệu.
4. Cập nhật namespace, DI, tests, script và liên kết docs. Giữ nguyên tên bảng, schema và ID migration.
5. Thêm kiểm tra kiến trúc; chạy toàn bộ backend, frontend, integration Redis/PostgreSQL, acceptance SMTP/API và browser.

Đây là phân tầng thực dụng: Application được dùng EF Core qua DbContext chung để điều phối transaction/query. Không tuyên bố hexagonal thuần hoặc thêm repository chỉ để bọc DbContext. Domain không phụ thuộc ASP.NET/EF/Redis. Kết quả use case không triển khai IResult; lớp Api ánh xạ sang HTTP.

Frontend đã chia theo feature; đợt này chuyển kiến trúc backend và Gateway, giữ chức năng/UI và các service độc lập.

## Kết quả thực hiện ngày 30/11/2026

- Đã chuyển cả 5 service và Gateway theo module nghiệp vụ; giữ các project/container độc lập.
- Tách 66 thao tác khỏi endpoint; có hợp đồng kết quả Application và adapter HTTP. Đối chiếu 81 khai báo route/group trước và sau: không thiếu hoặc thêm route.
- Tách model và adapter thành file theo trách nhiệm, đưa persistence/migration về Infrastructure/Persistence, giữ tên bảng/cột và ID migration.
- Worker nhắc lịch gọi ProcessDueReminders; gửi SMTP, Redis và HTTP client có thư mục riêng. Application vẫn dùng EF Core và một số client dùng chung, không tuyên bố Hexagonal thuần.
- Thêm 4 kiểm thử ranh giới kiến trúc và 3 kiểm thử ánh xạ kết quả HTTP. Tổng 140 backend tests qua với Redis/PostgreSQL riêng, không skip.
- Frontend: 125/125 qua khi giới hạn 2 worker. Lượt chạy đồng thời với build Docker trước đó có 1 bài đăng nhập không tìm thấy heading đúng hạn; lượt chạy lại toàn bộ đã qua, không sửa logic frontend để che lỗi.
- Docker chính đã rebuild và khởi động khỏe trên database hiện có. Không xóa volume.
- Kiểm tra browser: Student/Tutor ở 1440px và 390px; lịch trả 200, không lỗi JavaScript hoặc tràn ngang toàn trang. Ảnh và JSON tại src/Web/TutorMatching.Web/.logs/personal-schedule.
- Tài liệu mới: [đọc cấu trúc từ một lần đặt lịch](../01-hoc-du-an/01-kien-truc/cau-truc-theo-nghiep-vu.md). Đã cập nhật liên kết source và vị trí trích đoạn; kiểm tra không có liên kết source tương đối bị hỏng.

Log kiểm chứng cục bộ nằm trong `.superpowers/architecture-refactor/`; log/TRX tích hợp nằm ở `.logs/integration-tests`. Các thư mục log không đưa vào Git.

- Acceptance cuối: **12/12 PASS**, stack tách biệt `tm-acceptance-5493b43507`, bằng chứng `.logs/tm-acceptance-5493b43507/results.json`. Bao gồm đăng ký/xác minh, dữ liệu booking/khóa học, lịch có tên gia sư, quyền sở hữu, biên thời gian liền kề, gửi SMTP và trạng thái nhắc lịch. Stack thử được script dọn sau khi chạy.
