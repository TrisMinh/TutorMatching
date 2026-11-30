> **Tài liệu lưu trữ:** mô tả thiết kế/kế hoạch tại thời điểm biên soạn; không phải hướng dẫn hiện hành. Đọc mục lục chính của docs để chọn tài liệu đang dùng.

# Hiểu toàn bộ TutorMatching — giáo trình giải thích dự án

Bộ tài liệu này dành cho người muốn hiểu dự án từ đầu: ứng dụng giải quyết việc gì, các thành phần phối hợp thế nào, vì sao cần từng công nghệ, dữ liệu đi đâu và những cơ chế bảo vệ hoạt động ra sao. Mỗi chương giải thích ngay trong bài, có tình huống và kết quả minh họa; không có bài tập hoặc yêu cầu người đọc tự suy ra phần còn thiếu.

> **Bản Git cập nhật 30/11/2026:** mã nguồn và giáo trình đã được tập hợp trong cùng checkout. Các mô tả đường dẫn worktree ở chương cũ là bối cảnh biên soạn; liên kết code đã chuyển sang tương đối. Những thư mục tài liệu kỹ thuật cũ được giữ để bảo toàn các hợp đồng và liên kết hiện có; mục lục bên dưới là lộ trình đọc chính.

## Cấu trúc code sau refactor 30/11/2026

Đọc [Cấu trúc theo nghiệp vụ, giải thích từ lần đặt lịch](../01-hoc-du-an/01-kien-truc/cau-truc-theo-nghiep-vu.md) để tìm file theo chức năng và hiểu Api/Application/Domain/Infrastructure. Các liên kết source đã đổi sang vị trí mới. Trích đoạn trong chương cũ dùng để giải thích hành vi; lớp xử lý hiện nằm trong Application thay vì gộp vào Endpoints.

## Nếu bạn mới bắt đầu

Hãy đọc **[Một lần đặt lịch từ đầu đến cuối](../01-hoc-du-an/00-nhap-mon/bat-dau-tu-mot-lan-dat-lich.md)** trước các chương kỹ thuật. Bài bắt đầu từ thao tác của học viên, giải thích thuật ngữ ngay lúc cần dùng, rồi mới dẫn tới code.

## Đọc theo đề tài Scheduling & Time-Constraints

Phần [đối chiếu đề tài và giải thích trọng tâm](../01-hoc-du-an/11-trong-tam-de-tai/README.md) nối yêu cầu trong ảnh đề bài với Tutor, Student, Scheduling, Notification, Gateway và Docker Compose. Ba bài chuyên sâu giải thích thuật toán tìm giờ, chống trùng/giữ chỗ và worker nhắc lịch bằng tình huống cụ thể, kèm giới hạn triển khai hiện tại.

## Đọc trước: ứng dụng được lắp và chạy như thế nào?

Phần bổ sung ngày **29/11/2026** giải thích một khoảng trống của bản trước: từ việc đăng ký object trong C# đến việc các ứng dụng tìm thấy nhau qua Docker. Đọc theo thứ tự này nếu chưa hiểu `Program.cs`, `AddScoped` hoặc “đăng ký service”:

1. [Đăng ký service và DI từ ví dụ giữ chỗ](../01-hoc-du-an/01-kien-truc/dang-ky-service-va-di.md): phân biệt ba nghĩa của service; giải thích interface, constructor, factory, lifetime và cách handler nhận dependency.
2. [Từng bước khởi động Program.cs](../01-hoc-du-an/01-kien-truc/khoi-dong-program.md): CreateBuilder → Add → Build → Use/Map → migration → Run; bản đồ đăng ký của cả sáu ứng dụng.
3. [Docker và Gateway nối các service](../01-hoc-du-an/01-kien-truc/ket-noi-service-docker-gateway.md): DNS, cổng, route/cluster/destination, HAProxy và đường đi của request giữ chỗ.

Ba bài này đối chiếu **source đang làm việc**, gồm thay đổi chưa commit ngày 29/11. Các chương cũ bên dưới được biên soạn từ mốc 28/11; chúng chưa mặc nhiên được cập nhật chỉ vì có phần bổ sung này. Đặc biệt các mô tả thuật toán đã thay đổi cần được đối chiếu lại với báo cáo sửa lỗi và mã hiện tại.

## Bắt đầu từ chức năng bạn nhìn thấy trên ứng dụng

Mỗi chương 01–25 hiện bắt đầu bằng **tình huống của TutorMatching → file và đoạn code thật → diễn biến xử lý → kết quả hoặc giới hạn trên giao diện**. Phần định nghĩa phía sau giải nghĩa các khái niệm xuất hiện trong tình huống đó. Các đoạn code là trích đoạn để giải thích, không phải bài tập yêu cầu tự hoàn thiện.

| Bạn đang muốn hiểu điều gì? | Phần giải thích trực tiếp |
|---|---|
| Bấm Continue rồi Confirm khác nhau thế nào? | [Hai nút đặt lịch](../01-hoc-du-an/00-nhap-mon/bai-toan-va-nghiep-vu.md), [transaction xác nhận](../01-hoc-du-an/03-dich-vu/scheduling.md) |
| Vì sao chọn ngày lại ra các giờ này? | [Gateway ghép hai service rồi loại giờ trùng](../01-hoc-du-an/02-gateway-api/gateway-va-tim-kiem.md) |
| Hai người cùng đặt một giờ thì ai được? | [Bốn khóa thời gian Redis và giờ liền kề](../01-hoc-du-an/11-trong-tam-de-tai/giu-cho-va-xung-dot.md), [ràng buộc PostgreSQL](../01-hoc-du-an/04-du-lieu-dong-thoi/postgresql-va-ef-core.md) |
| Đăng ký rồi sao chưa đăng nhập được? | [Trạng thái chờ xác minh ở Identity](../01-hoc-du-an/03-dich-vu/identity.md) |
| Vì sao không được xem lịch hoặc tin nhắn người khác? | [JWT, role và owner](../01-hoc-du-an/06-bao-mat/jwt-va-phan-quyen.md), [thành viên hội thoại](../01-hoc-du-an/05-su-kien-thong-bao/nhan-tin.md) |
| Lưu lịch rảnh và đăng ký khóa học thay đổi gì? | [Availability của Tutor](../01-hoc-du-an/03-dich-vu/tutor-va-student.md), [enrollment của course](../01-hoc-du-an/03-dich-vu/khoa-hoc.md) |
| Booking thành công nhưng chuông chưa có thông báo? | [Outbox và RabbitMQ](../01-hoc-du-an/05-su-kien-thong-bao/rabbitmq-outbox-inbox.md) |
| Email nhắc lịch có kiểm tra buổi đã hủy không? | [Kiểm tra lại trước lúc gửi SMTP](../01-hoc-du-an/05-su-kien-thong-bao/thong-bao-va-reminder.md) |
| Đổi bộ lọc nhanh vì sao không được hiện dữ liệu cũ? | [Generation guard của React hook](../01-hoc-du-an/07-frontend/react-va-luong-du-lieu.md) |
| Trang vẫn mở mà API lỗi, hoặc một replica chết? | [Đường đi qua container](../01-hoc-du-an/08-van-hanh/docker-mang-va-ha.md), [health và phục hồi](../01-hoc-du-an/08-van-hanh/quan-sat-va-phuc-hoi.md) |

Các liên kết **Code thật** mở file tại worktree tích hợp trên máy này, kèm dòng bắt đầu trích dẫn. Khi sao chép tài liệu sang máy khác, đường dẫn tuyệt đối cần đổi theo vị trí checkout; tên file và cấu trúc `src/...` vẫn là căn cứ để đối chiếu. Ví dụ giờ và tên người là minh họa, không phải dữ liệu cá nhân lấy từ database.

## Một bộ tài liệu chính

Thư mục `docs` này là bộ giải thích dự án đang được cập nhật. Các chương nằm trực tiếp bên dưới, không còn lớp `huong-dan-du-an` và mục lục thiết kế cũ gây trùng lặp.

Báo cáo Word được giữ tại [báo cáo thiết kế gốc](bao-cao-goc/TutorMatching_BaoCaoThietKe_HoanThien.docx). Bản Markdown thiết kế cũ được chuyển ra khỏi bộ đọc chính vào `.superpowers/docs-archive-2026-11-28` để có thể phục hồi khi cần đối chiếu lịch sử.

Thư mục `docs` bên trong `.worktrees/docs-complete-technical-handbook` thuộc một Git worktree khác, đi cùng mã nguồn của nhánh đó. Đây không phải bộ hướng dẫn thứ hai cần đọc; nó được giữ nguyên để không làm thay đổi checkout mã nguồn.

## Căn cứ của tài liệu

Ngày đối chiếu: **28/11/2026**. Mã nguồn chính là worktree tích hợp tại `C:/Users/minht/.codex/worktrees/main-integration/TutorMatching`, commit **`90a0241`**. Thư mục gốc đang mở ở nhánh `main`, commit `793616b`, chủ yếu có tài liệu; vì vậy không thể tìm thấy toàn bộ ứng dụng bằng cách chỉ xem các file ngay tại đó.

Bộ giáo trình được lưu tại `docs` của thư mục đang mở. Các đường dẫn `src/...`, `tests/...`, `scripts/...` được nhắc trong bài đều tính từ **gốc worktree tích hợp**. Chúng không phải lời khẳng định những file đó đã nằm ở nhánh `main` hiện tại. Xem [nguồn và bản đồ mã](../01-hoc-du-an/00-nhap-mon/nguon-va-ban-do.md).

Ba cách diễn đạt được dùng nhất quán:

- **Đang có:** tìm thấy trong mã nguồn/cấu hình của commit nói trên.
- **Thiết kế ban đầu:** mô tả trong báo cáo Word hoặc tài liệu cũ; có thể chưa được triển khai hoặc đã thay đổi.
- **Hướng cải tiến:** giải pháp giải thích thêm để hiểu giới hạn, chưa phải tính năng hiện hữu.

Đây là kết quả đọc mã nguồn và đối chiếu tài liệu, không phải chứng nhận rằng mọi tính năng đã vượt qua kiểm thử chạy thật trong lần biên soạn này.

## Lộ trình đọc từ tổng thể đến chi tiết

| Thứ tự | Nội dung | Đọc xong sẽ hiểu |
|---|---|---|
| 01 | [Dự án làm gì](../01-hoc-du-an/00-nhap-mon/bai-toan-va-nghiep-vu.md) | Người dùng, booking, course, thông báo và các quy tắc |
| 02 | [Kiến thức nền](../01-hoc-du-an/00-nhap-mon/kien-thuc-nen.md) | Client/server, HTTP, API, JSON, database, tiến trình |
| 03 | [Nguồn và bản đồ mã](../01-hoc-du-an/00-nhap-mon/nguon-va-ban-do.md) | Worktree, cấu trúc thư mục, cách liên hệ tài liệu với mã |
| 04 | [Kiến trúc tổng thể](../01-hoc-du-an/01-kien-truc/kien-truc-tong-the.md) | Năm service, gateway, database riêng, giao tiếp |
| 05 | [DDD và cấu trúc backend](../01-hoc-du-an/01-kien-truc/ddd-va-backend.md) | Context, entity, value object, DI, middleware, EF Core |
| 06 | [Công nghệ và vai trò](../01-hoc-du-an/01-kien-truc/cong-nghe.md) | Vì sao có .NET, React, Redis, RabbitMQ, YARP, Docker |
| 07 | [Gateway và tìm gia sư](../01-hoc-du-an/02-gateway-api/gateway-va-tim-kiem.md) | Định tuyến, composition, thuật toán slot, phân trang |
| 08 | [Đọc và hiểu API](../01-hoc-du-an/02-gateway-api/http-va-hop-dong-api.md) | Method, route, body, status, DTO, OpenAPI |
| 09 | [Identity và tài khoản](../01-hoc-du-an/03-dich-vu/identity.md) | Đăng ký, xác minh email, đăng nhập, refresh, recovery |
| 10 | [Tutor và Student](../01-hoc-du-an/03-dich-vu/tutor-va-student.md) | Hồ sơ, availability, sở thích, ID và quyền sở hữu |
| 11 | [Khóa học và đăng ký](../01-hoc-du-an/03-dich-vu/khoa-hoc.md) | Course/session/enrollment, capacity, vòng đời |
| 12 | [Booking từ đầu đến cuối](../01-hoc-du-an/03-dich-vu/scheduling.md) | Hold, confirm, replay, cancel và policy snapshot |
| 13 | [PostgreSQL và EF Core](../01-hoc-du-an/04-du-lieu-dong-thoi/postgresql-va-ef-core.md) | Bảng, index, FK, migration, transaction, isolation |
| 14 | [Redis và chống trùng](../01-hoc-du-an/04-du-lieu-dong-thoi/redis-va-chong-trung.md) | TTL, atomic Lua, race condition, constraint, khóa chung |
| 15 | [RabbitMQ, outbox và inbox](../01-hoc-du-an/05-su-kien-thong-bao/rabbitmq-outbox-inbox.md) | Gửi sự kiện đáng tin, duplicate, ACK, retry, DLQ |
| 16 | [Thông báo và nhắc lịch](../01-hoc-du-an/05-su-kien-thong-bao/thong-bao-va-reminder.md) | Background worker, claim, email, cancellation |
| 17 | [Nhắn tin riêng](../01-hoc-du-an/05-su-kien-thong-bao/nhan-tin.md) | Conversation, membership, cursor, unread, chống gửi trùng |
| 18 | [JWT và phân quyền](../01-hoc-du-an/06-bao-mat/jwt-va-phan-quyen.md) | Hash/ký/mã hóa, token, role, owner, service scope |
| 19 | [Bảo mật từng lớp](../01-hoc-du-an/06-bao-mat/bao-mat-tung-lop.md) | XSS, CSRF, injection, BOLA, rate limit, secrets, giới hạn |
| 20 | [Frontend React](../01-hoc-du-an/07-frontend/react-va-luong-du-lieu.md) | Component, state, routing, API client, refresh, retry |
| 21 | [Docker, mạng và HA](../01-hoc-du-an/08-van-hanh/docker-mang-va-ha.md) | Image/container/volume, DNS, Nginx, HAProxy, replica |
| 22 | [Khởi chạy và cấu hình](../01-hoc-du-an/08-van-hanh/khoi-chay-va-cau-hinh.md) | Các lệnh sẵn có, môi trường, cổng, seed và migration |
| 23 | [Theo dõi và phục hồi](../01-hoc-du-an/08-van-hanh/quan-sat-va-phuc-hoi.md) | Health, logs, transaction rollback, dependency failure, backup |
| 24 | [Kiểm thử và quy trình sửa](../01-hoc-du-an/09-kiem-thu-chat-luong/kiem-thu-va-phat-trien.md) | Unit/integration/E2E, bằng chứng, thay đổi xuyên tầng |
| 25 | [Giới hạn và khác biệt thiết kế](../01-hoc-du-an/09-kiem-thu-chat-luong/hien-trang-va-gioi-han.md) | Điều gì thật sự được bảo đảm, điểm còn thiếu |
| 26 | [Một câu chuyện xuyên hệ thống](../01-hoc-du-an/10-tra-cuu/cau-chuyen-xuyen-he-thong.md) | Ghép tất cả khái niệm vào một phiên sử dụng hoàn chỉnh |
| 27 | [Từ điển thuật ngữ](../01-hoc-du-an/10-tra-cuu/tu-dien.md) | Tra cứu nhanh các khái niệm tiếng Anh |
| 28 | [Danh mục API](../01-hoc-du-an/10-tra-cuu/danh-muc-api.md) | Các route thực tế, quyền và dữ liệu chính |
| 29 | [Danh mục file](../01-hoc-du-an/10-tra-cuu/danh-muc-file.md) | Bản đồ file được quản lý bởi Git ở commit căn cứ |
| 30 | [Nguồn tham khảo chính thức](../01-hoc-du-an/10-tra-cuu/tai-lieu-tham-khao.md) | Tài liệu nền của các công nghệ được đối chiếu |

Các sơ đồ Mermaid trong bài biểu diễn chính cấu trúc và luồng đang giải thích. Nếu trình xem Markdown không dựng sơ đồ, phần văn bản ngay cạnh vẫn giải thích đầy đủ.

## Báo cáo rà soát chức năng

- [Rà soát ngày 29/11/2026: 30 vấn đề và phần cần hoàn thiện](../04-bao-cao-kiem-chung/2026-11-29-ra-soat/README.md) — có mức ưu tiên, tình huống cụ thể và phân biệt kết quả chạy thật với phân tích mã.
