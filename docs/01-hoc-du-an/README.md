# Lộ trình học TutorMatching

[Mục lục chung](../README.md)

Đọc từ mục 1 đến mục 11. Mỗi bài giải thích một nhóm kiến thức; các thuật toán của đề tài được đào sâu sau khi đã hiểu luồng đặt lịch. Từ điển ở cuối dùng để tra cứu, không cần học thuộc.

## 1. Làm quen với dự án

- [Bắt đầu từ một lần đặt lịch — không cần biết microservices trước](00-nhap-mon/bat-dau-tu-mot-lan-dat-lich.md).
- [Dự án làm gì và vì sao bài toán không chỉ là lưu lịch?](00-nhap-mon/bai-toan-va-nghiep-vu.md).
- [Kiến thức nền để đọc dự án mà không bị ngợp](00-nhap-mon/kien-thuc-nen.md).
- [Đang đọc phiên bản nào và mã nằm ở đâu?](00-nhap-mon/nguon-va-ban-do.md).

## 2. Hiểu cách hệ thống được tổ chức

- [Kiến trúc tổng thể: chia trách nhiệm và nối các phần lại](01-kien-truc/kien-truc-tong-the.md).
- [Mỗi công nghệ đang giải quyết vấn đề nào?](01-kien-truc/cong-nghe.md).
- [Đọc cấu trúc mới từ một lần đặt lịch](01-kien-truc/cau-truc-theo-nghiep-vu.md).
- [DDD, cấu trúc backend và cách một request được xử lý](01-kien-truc/ddd-va-backend.md).
- [Đăng ký service: bắt đầu từ một request đặt lịch](01-kien-truc/dang-ky-service-va-di.md).
- [Từ Program.cs đến một ứng dụng nhận được request](01-kien-truc/khoi-dong-program.md).
- [Docker chạy service, Gateway tìm service bằng cách nào?](01-kien-truc/ket-noi-service-docker-gateway.md).

## 3. Request đi qua Gateway như thế nào?

- [API Gateway, reverse proxy và tìm gia sư khả dụng](02-gateway-api/gateway-va-tim-kiem.md).
- [Hiểu hợp đồng API từ request đến response](02-gateway-api/http-va-hop-dong-api.md).

## 4. Từng nghiệp vụ được xử lý ở đâu?

- [Identity: từ tài khoản mới đến phiên đăng nhập an toàn](03-dich-vu/identity.md).
- [Tutor và Student: hồ sơ, lịch rảnh và các ID liên quan](03-dich-vu/tutor-va-student.md).
- [Khóa học: course, session, enrollment và vòng đời](03-dich-vu/khoa-hoc.md).
- [Scheduling: giải thích toàn bộ một lần đặt lịch](03-dich-vu/scheduling.md).

## 5. Lưu dữ liệu và chống đặt trùng

- [PostgreSQL, EF Core và các lớp bảo vệ dữ liệu](04-du-lieu-dong-thoi/postgresql-va-ef-core.md).
- [Redis, Lua, TTL và chống trùng khi nhiều request chạy cùng lúc](04-du-lieu-dong-thoi/redis-va-chong-trung.md).

## 6. Sự kiện, thông báo và nhắc lịch

- [Nhắn tin riêng: thành viên, thứ tự, unread và chống gửi trùng](05-su-kien-thong-bao/nhan-tin.md).
- [RabbitMQ, outbox, inbox: chuyển sự kiện mà không mất dấu công việc](05-su-kien-thong-bao/rabbitmq-outbox-inbox.md).
- [Thông báo, reminder và tác vụ nền](05-su-kien-thong-bao/thong-bao-va-reminder.md).

## 7. Xác thực và bảo vệ dữ liệu

- [Bảo mật từng lớp: cơ chế nào đang có, cơ chế nào còn thiếu?](06-bao-mat/bao-mat-tung-lop.md).
- [JWT, mật khẩu và phân quyền: hiểu từng lớp bằng ví dụ](06-bao-mat/jwt-va-phan-quyen.md).

## 8. Frontend kết nối các chức năng

- [Frontend React: dữ liệu từ API trở thành giao diện thế nào?](07-frontend/react-va-luong-du-lieu.md).

## 9. Hiểu cách chạy và phục hồi hệ thống

- [Docker, mạng, Nginx, HAProxy và giới hạn HA](08-van-hanh/docker-mang-va-ha.md).
- [Khởi chạy, cấu hình và ý nghĩa từng lệnh sẵn có](08-van-hanh/khoi-chay-va-cau-hinh.md).
- [Quan sát, lỗi và phục hồi: biết hệ thống đang làm gì](08-van-hanh/quan-sat-va-phuc-hoi.md).

## 10. Hiểu kiểm thử và giới hạn

- [Hiện trạng và giới hạn: tránh hiểu thiết kế thành bảo đảm đã có](09-kiem-thu-chat-luong/hien-trang-va-gioi-han.md).
- [Kiểm thử chứng minh điều gì và một thay đổi đi qua những lớp nào?](09-kiem-thu-chat-luong/kiem-thu-va-phat-trien.md).

## 11. Đi sâu vào trọng tâm đề tài

- [Đọc TutorMatching theo đúng đề tài Scheduling & Time-Constraints](11-trong-tam-de-tai/README.md).
- [Tìm giờ trống: từ lịch trên giấy đến API Composition](11-trong-tam-de-tai/tim-gio-trong-va-composition.md).
- [Hai học viên cùng chọn một giờ: hệ thống xử lý ra sao?](11-trong-tam-de-tai/giu-cho-va-xung-dot.md).
- [Booking đã xác nhận rồi: ai nhớ gửi email trước giờ học?](11-trong-tam-de-tai/nhac-lich-va-tac-vu-nen.md).

## Tra thuật ngữ và bản đồ code khi cần

- [Một phiên sử dụng được giải thích xuyên toàn bộ hệ thống](10-tra-cuu/cau-chuyen-xuyen-he-thong.md).
- [Danh mục API thực tế và cách hiểu dữ liệu](10-tra-cuu/danh-muc-api.md).
- [Danh mục file và bản đồ trách nhiệm](10-tra-cuu/danh-muc-file.md).
- [Nguồn tham khảo và cách đối chiếu](10-tra-cuu/tai-lieu-tham-khao.md).
- [Từ điển thuật ngữ bằng tiếng Việt dễ hiểu](10-tra-cuu/tu-dien.md).
