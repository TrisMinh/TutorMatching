# Đọc TutorMatching theo đúng đề tài Scheduling & Time-Constraints

[Mục lục tài liệu](../README.md)

Phần này dựa trên **phần đề tài nhìn thấy trong ảnh người dùng cung cấp** và mã nguồn đang làm việc ngày 29/11/2026 tại `C:/Users/minht/.codex/worktrees/main-integration/TutorMatching`. Ảnh không phải toàn bộ văn bản đề bài; tài liệu không suy thêm yêu cầu ở những phần không được cung cấp.

## Bản hoàn thiện và cách chạy

- [Kế hoạch và kết quả triển khai](ke-hoach-hoan-thien.md).
- [Hướng dẫn chạy, kiểm thử và đóng gói](huong-dan-chay-va-kiem-chung.md).

## Đánh giá dự án hiện tại

[Đánh giá mức đáp ứng và các việc cần hoàn thiện](danh-gia-muc-do-dap-ung.md) — đối chiếu source, trạng thái Docker và kết quả kiểm thử ngày 29/11/2026; phân biệt yêu cầu tối thiểu với cải tiến thêm.

## Người mới nên bắt đầu ở đây

Đọc [Một lần đặt lịch từ đầu đến cuối](bat-dau-tu-mot-lan-dat-lich.md) trước. Bài giải thích frontend/backend, API, service, Gateway, slot, Redis, database, worker và Docker ngay trong câu chuyện của một học viên. Có bảng tính từng giờ và không yêu cầu biết thuật ngữ trước. Sau đó mới đọc ba bài chuyên sâu bên dưới.

## Đề tài muốn giải quyết vấn đề gì?

Đây là một hệ thống lập lịch có ràng buộc thời gian. Với lựa chọn gia sư, câu hỏi chính không chỉ là “ai dạy Toán?” mà là “ai dạy Toán, rảnh khi học viên rảnh, và giờ ấy có thể được đặt an toàn khi nhiều người cùng chọn?”. Sau khi đặt thành công, hệ thống còn phải nhớ gửi nhắc lịch mà không cần người dùng giữ trang web mở.

Ba phần liên kết thành một câu chuyện: tìm giờ hợp lệ → giữ và xác nhận giờ ấy → nhắc trước khi buổi học bắt đầu. Gateway đứng phía trước để frontend không phải tự thu thập và ghép lịch từ nhiều service. Docker Compose cho phép chạy toàn bộ các thành phần cần thiết trên máy demo.

## Bốn vai trò bắt buộc nằm ở đâu trong dự án?

| Vai trò trong đề tài | Thành phần TutorMatching | Công việc cụ thể |
|---|---|---|
| Provider/Resource Service | Tutor API | Hồ sơ gia sư, môn dạy, cửa sổ thời gian có thể dạy; đồng thời quản lý khóa học và buổi học |
| Consumer Service | Student API | Hồ sơ học viên, thông tin học tập và thời gian bận cá nhân |
| Scheduling Service | Scheduling API | Kiểm tra lịch, giữ chỗ tạm, xác nhận/hủy booking; bảo vệ trước xung đột đặt lịch |
| Reminder/Cron Service | Notification API | Nhận sự kiện booking, lưu lịch nhắc, worker tìm việc đến hạn và gửi email |

Identity là service bổ sung quản lý tài khoản/xác thực. Gateway là lớp vào hệ thống, không nên dùng nó thay cho một trong bốn service nghiệp vụ tối thiểu. PostgreSQL, Redis và RabbitMQ là hạ tầng hỗ trợ, không được đếm như Provider/Consumer/Scheduling/Reminder.

Notification là ứng dụng riêng với database riêng, nhưng reminder worker nằm **trong tiến trình Notification**, cùng chức năng thông báo/chat. Không có một container tên Cron chuyên biệt. Cách triển khai này tách việc nhắc lịch khỏi Scheduling; nếu giảng viên yêu cầu một tiến trình chỉ chuyên reminder thì đó là yêu cầu cần xác nhận thêm, không nên tự kết luận đã đáp ứng theo cách đếm container.

## Đối chiếu các tiêu chí nhìn thấy trong ảnh

| Tiêu chí | Căn cứ hiện có | Điều cần diễn đạt chính xác |
|---|---|---|
| Có API Gateway trước hệ thống | Gateway dùng YARP; frontend gọi API qua web proxy/Gateway | Lời gọi nội bộ giữa service không nhất thiết quay lại Gateway |
| Ít nhất 4 core microservices | Tutor, Student, Scheduling, Notification; thêm Identity | Phân biệt service nghiệp vụ với Gateway và hạ tầng |
| Chạy cục bộ qua Docker Compose | `compose.yaml`, overlay `compose.ha.yaml` | Cần cấu hình môi trường và image tương ứng; có file Compose không chứng minh mọi chức năng chạy đúng |
| Tìm khoảng thời gian trống | `SearchCompositionService` và `SlotComposer` | Phần tổng hợp/tạo ứng viên hiện ở Gateway, không nằm toàn bộ trong Scheduling |
| Xử lý xung đột | Kiểm lịch, Redis hold, khóa ghi lịch, PostgreSQL exclusion constraints | “Resolution” hiện là từ chối xung đột và để người dùng chọn lại; không có tự dời lịch tối ưu |
| Tác vụ nhắc trước X giờ | Lịch nhắc trong Notification; ReminderWorker | Hiện thời điểm nhắc thông thường là trước 1 giờ; không có UI cho mỗi người tùy chọn X bất kỳ |
| API Composition | Endpoint tìm gia sư gọi Tutor, Scheduling, Student rồi ghép kết quả | Không phải chỉ chuyển tiếp HTTP bằng reverse proxy |

## Thứ tự đọc phần trọng tâm

1. [Tìm giờ trống và API Composition](tim-gio-trong-va-composition.md): bắt đầu từ lịch cụ thể, tính từng ứng viên, rồi nối vào code Gateway.
2. [Giữ chỗ và giải quyết xung đột](giu-cho-va-xung-dot.md): vì sao giờ đang thấy trống vẫn phải kiểm lại, hai người chọn cùng giờ thì sao, database bảo vệ gì.
3. [Nhắc lịch và tác vụ chạy nền](nhac-lich-va-tac-vu-nen.md): thời điểm đến hạn, worker quét database, xử lý lỗi và giới hạn gửi email.

Các bài là phần giải thích hoàn chỉnh, không phải bài tập. Code thật được liên kết tại từng bài. Những ý cải tiến được gọi rõ là cải tiến, không mô tả như chức năng đã triển khai.

## Cách tổ chức phần báo cáo theo đề tài

Mở đầu bằng vấn đề xung đột giờ học và ví dụ một gia sư/hai học viên. Sau đó giới thiệu bốn service theo trách nhiệm và dữ liệu sở hữu. Khi người đọc đã hiểu mỗi service giữ dữ liệu gì, trình bày API Composition để giải thích vì sao cần ghép dữ liệu tại Gateway.

Tiếp theo là thuật toán khoảng thời gian, rồi cơ chế giữ/xác nhận chỗ khi có truy cập đồng thời. Chỉ sau khi booking được ghi bền vững mới giải thích sự kiện và reminder. Cuối cùng trình bày cách Compose chạy các tiến trình, kiểm thử những tình huống biên và các giới hạn.

Các chương [đăng ký service](../01-kien-truc/dang-ky-service-va-di.md), [Program.cs](../01-kien-truc/khoi-dong-program.md) và [Docker/Gateway](../01-kien-truc/ket-noi-service-docker-gateway.md) giải thích việc lắp ráp kỹ thuật của kiến trúc đó. JWT, bảo mật, chat và frontend là phần hỗ trợ cần thiết, nhưng không nên chiếm hết phần giải thích thuật toán lập lịch vốn là trọng tâm đề tài.
