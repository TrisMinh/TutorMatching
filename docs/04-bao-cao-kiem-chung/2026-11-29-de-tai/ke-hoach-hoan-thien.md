# Kế hoạch hoàn thiện theo đề tài

Ngày bắt đầu: 29/11/2026. Mục tiêu: kết quả kiểm thử trung thực, lịch cá nhân được tổng hợp tại Gateway, có bằng chứng nhắc lịch SMTP và quy trình demo tái lập.

## 1. Integration test — hoàn tất

- Hiển thị Skip khi thiếu dependency; chế độ integration bắt buộc phải fail nếu cấu hình thiếu.
- Loại bỏ FLUSHDB khỏi test hold; dùng ID riêng và cleanup đúng dữ liệu của test.
- Script tạo Redis/PostgreSQL test tách biệt, chạy test và tự dọn container test.
- Kiểm tra cả lần chạy không có dependency và lần chạy có dependency thật.

## 2. Lịch tổng Gateway — hoàn tất

- Hợp đồng API riêng cho lịch người đang đăng nhập, không cho truyền userId tùy ý.
- Tổng hợp booking/course và tên gia sư tại Gateway; giữ quyền sở hữu ở upstream.
- Frontend lấy lịch từ một API thay vì tự ghép.
- Test dữ liệu, quyền truy cập, lỗi dependency và kiểm chứng UI.

## 3. Nhắc lịch — hoàn tất kiểm chứng

- Kiểm tra script hiện có, tạo quy trình SMTP qua Mailpit trong môi trường test.
- Chứng minh gửi khi đến hạn, không gửi khi hủy hoặc tắt nhắc.
- Không sử dụng email thật hoặc reset dữ liệu demo.

## 4. Bàn giao/demo — đã có script và hướng dẫn

- Ghi rõ source chính, bộ docs và lệnh chạy từ checkout có ứng dụng.
- Cung cấp cấu hình mẫu, lệnh kiểm thử và kịch bản demo có kết quả mong đợi.
- Build/test các thay đổi rồi cập nhật Docker trong phạm vi dịch vụ bị thay đổi.

Mỗi bước chỉ đánh dấu hoàn tất sau khi có kết quả kiểm chứng; lỗi, phần chưa kiểm chứng và giới hạn sẽ được ghi lại.

## Kết quả đã kiểm chứng

- Backend: 133 test Passed khi chạy với Redis/PostgreSQL test riêng, 0 Skip; đã thử riêng chế độ bắt buộc và xác nhận thiếu cấu hình gây fail.
- Frontend: 125 test Passed khi chạy tuần tự; test mới xác nhận dashboard hiển thị lịch Gateway cùng tên gia sư. Lần chạy đồng thời tải máy cao có timeout ở các test UI; đã chạy lại tuần tự qua toàn bộ, không tăng timeout để che lỗi.
- Stack mới từ database trống: 12 kiểm tra API/SMTP qua Mailpit Passed, gồm calendar composition, ownership, interval boundaries, cancel và opt-out.
- Gateway thật qua Postman simulation: 8 kiểm tra thành công, gồm dependency 503/JSON hỏng, role và khoảng ngày.
- Docker demo: Gateway và web được cập nhật; 19 container healthy. Student/Tutor ở 1440 và 390px nhận API 200, không có page error hoặc tràn ngang toàn trang trong lượt kiểm.
- Bộ ZIP được tạo bằng export-submission.py, gồm source và docs chính; không kèm .env/log/database. Môi trường dựng sạch đã kiểm cho backend acceptance; chưa thử toàn bộ bộ ZIP trên một máy khác.

Xem [hướng dẫn chạy và kiểm chứng](../../03-chay-va-demo/huong-dan-chay-va-kiem-chung.md). Các cải tiến tùy chọn như khóa theo tài nguyên, cấu hình X giờ và tối ưu tìm kiếm chưa nằm trong đợt này.
