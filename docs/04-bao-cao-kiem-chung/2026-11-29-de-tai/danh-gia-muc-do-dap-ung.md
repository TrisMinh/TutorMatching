# Đánh giá mức đáp ứng đề tài — 29/11/2026

[Đối chiếu đề tài](../../01-hoc-du-an/11-trong-tam-de-tai/README.md)

> **Cập nhật sau khi thực hiện:** bốn ưu tiên bên dưới là kết quả rà soát trước sửa. Xem [tiến độ và bằng chứng mới](ke-hoach-hoan-thien.md): integration tests đã sửa, dashboard đã dùng Gateway composition và kiểm chứng Mailpit đã chạy.

## Kết luận

TutorMatching phù hợp hướng Scheduling & Time-Constraints và có đủ các thành phần bắt buộc nhìn thấy trong ảnh đề bài. Không cần thêm microservice chỉ để đủ số lượng. Tuy nhiên cần hoàn thiện bằng chứng kiểm thử và luồng lịch tổng trước khi coi bản demo là hoàn chỉnh.

Đánh giá này dựa trên source đang làm việc trong worktree `main-integration`, kiểm tra trạng thái Docker và một lần chạy `dotnet test TutorMatching.slnx --verbosity quiet`. Không triển khai thay đổi chức năng, không gửi email thật và không reset dữ liệu trong lần rà soát này.

## 1. Từng yêu cầu được đáp ứng đến đâu?

| Yêu cầu trong ảnh | Căn cứ thực tế | Đánh giá |
|---|---|---|
| Provider/Resource quản lý người cung cấp và giờ khả dụng | Tutor API quản lý hồ sơ, môn, availability, course | Có triển khai đúng vai trò |
| Consumer quản lý người đặt lịch | Student API quản lý hồ sơ và lịch bận cá nhân | Có triển khai đúng vai trò |
| Scheduling kiểm slot và giữ chỗ | Scheduling kiểm lại lịch khi hold/confirm; Redis giữ chỗ; PostgreSQL chặn booking trùng | Có; phần tạo danh sách slot hiện nằm ở Gateway, cần giải thích ranh giới này |
| Reminder/Cron độc lập quét DB nhắc trước X giờ | Notification là ứng dụng riêng; ReminderWorker quét reminder_schedules; chính sách nhắc trước 1 giờ | Đáp ứng chức năng với X=1; worker nằm trong Notification, không phải container Cron riêng |
| API Gateway trước hệ thống | Gateway/YARP và đường API qua Nginx/HAProxy trong Docker | Có; internal calls không cần quay lại Gateway public |
| Tối thiểu 4 core microservices | Tutor, Student, Scheduling, Notification; Identity bổ sung | Đủ; không cần tính Redis, PostgreSQL hay Gateway vào bốn core |
| API Composition tại Gateway | SearchCompositionService gọi Tutor, Scheduling, Student và ghép kết quả | Có minh chứng ở tìm gia sư; lịch dashboard còn ghép ở frontend |
| Docker Compose chạy cục bộ | compose.yaml và compose.ha.yaml; stack đang chạy | Có; chưa kiểm chứng dựng từ checkout sạch/máy mới trong lượt này |

Ảnh nêu ví dụ tổng hợp lịch tại Gateway. Vì dự án đã có composition trong tìm kiếm nên không thể kết luận “thiếu API Composition”. Nhưng bổ sung composition cho lịch cá nhân sẽ bám sát ví dụ của đề hơn và giúp demo rõ ràng hơn.

Đề bài không ghi bắt buộc người dùng tự chọn X, không ghi phải dùng Quartz/Hangfire, và không ghi phải có container chỉ chạy cron. Do đó X=1 và BackgroundService không tự động là sai yêu cầu. Nếu có rubric riêng ngoài ảnh thì cần đối chiếu bổ sung; không tự đặt thêm yêu cầu rồi đánh giá dự án thiếu.

## 2. Những việc nên hoàn thiện trước khi demo

### Ưu tiên 1 — Sửa cách báo kết quả integration test

Trong `RedisBookingHoldStoreIntegrationTests`, thiếu `TEST_REDIS_CONNECTION` thì test return ngay. `MultiInstanceRecoveryTests` cũng return nếu thiếu `TEST_NOTIFICATION_DB`. Test runner vẫn báo Passed dù phần thao tác Redis/PostgreSQL chưa chạy.

Lần rà soát này đã xác nhận cả hai biến không có giá trị. Bộ test báo **130 Passed, 0 Failed**, nhưng con số đó không chứng minh toàn bộ integration test đã thực thi. Cần cho test bị thiếu dependency hiển thị Skip rõ ràng; trong job integration bắt buộc thì cấu hình thiếu phải làm job thất bại. Báo cáo cần phân biệt unit test, integration test và kiểm thử xuyên hệ thống.

Một test tranh chấp Redis còn gọi `FLUSHDB`. Chỉ được chạy nó trên Redis dành riêng cho test; không cấu hình vào Redis demo rồi chạy toàn bộ bộ test. Nên cung cấp môi trường test độc lập và lệnh chạy tái lập, lưu bằng chứng rõ test nào thực sự sử dụng Redis/PostgreSQL.

Căn cứ: [RedisBookingHoldStoreIntegrationTests.cs](<../../../tests/Scheduling/TutorMatching.Scheduling.Tests/RedisBookingHoldStoreIntegrationTests.cs>), [MultiInstanceRecoveryTests.cs](<../../../tests/Notification/TutorMatching.Notification.Tests/MultiInstanceRecoveryTests.cs>).

### Ưu tiên 2 — Hoàn thiện API tổng hợp lịch cá nhân

Trong `StudentRoutes.tsx`, `loadPersonalSchedule` gọi đồng thời listMyCourses, listBookings, listSubjects rồi ghép các buổi tại frontend. Booking 1–1 được đặt nhãn instructor là `Private lesson`, chưa phải tên gia sư lấy từ Provider. Đây là thiếu sót cụ thể nếu dùng màn lịch tổng để minh họa ví dụ trong đề.

Hướng hoàn thiện: một endpoint Gateway nhận khoảng ngày, lấy dữ liệu thuộc người đang đăng nhập, tổng hợp booking/course và thông tin tên cần hiển thị, trả về một danh sách sự kiện thống nhất. Frontend hiển thị danh sách thay vì tự ghép nhiều response. Lịch bận cá nhân có thể là một loại sự kiện riêng để dễ thấy giờ đã bị chặn.

Điều kiện hoàn tất: lịch hiển thị tên người liên quan, đúng giờ và đúng chủ sở hữu; lỗi dependency có thông báo rõ; có test xác minh luồng tổng hợp. Tên endpoint và cấu trúc response mới chưa được triển khai trong lần đánh giá này.

Căn cứ: [StudentRoutes.tsx](<../../../src/Web/TutorMatching.Web/src/features/student/StudentRoutes.tsx>), [SearchCompositionService.cs](<../../../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs>).

### Ưu tiên 3 — Chuẩn bị minh chứng nhắc lịch đầu cuối

Worker, lịch nhắc và retry đã có. Nhưng test worker với sender giả không chứng minh email thật đã đi qua SMTP; health xanh cũng không chứng minh đã gửi nhắc thành công.

Cần một kịch bản demo có thể tái lập trong môi trường Mailpit: booking được xác nhận → reminder được tạo → đến hạn → email xuất hiện; thêm trường hợp hủy trước khi gửi và người dùng tắt email reminders. Lưu thời điểm cùng trạng thái để giải thích độ trễ. Không cần gửi thư tới địa chỉ thật để chứng minh chức năng.

Có thể giữ chính sách nhắc trước một giờ; tạo fixture bắt đầu trong vòng một giờ để reminder đến hạn sớm, không phải đợi cả tiếng. Nếu sau này đưa X vào cấu hình, phải đồng bộ cả booking projector lẫn course reminder sync; đổi một chỗ sẽ làm hai loại lịch nhắc khác nhau.

Căn cứ: [ReminderWorker.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Workers/ReminderWorker.cs>), [BookingEventProjector.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Application/BookingEventProjector.cs>).

### Ưu tiên 4 — Chứng minh chạy demo từ một bộ source rõ ràng

Hiện bộ docs chính nằm ở thư mục đang mở, source ứng dụng ở worktree tích hợp khác. Trên máy hiện tại vẫn làm việc được, nhưng một người nhận bài cần một checkout/gói bàn giao xác định, có source, Compose, hướng dẫn cấu hình và dữ liệu demo khớp nhau.

Cần thử quy trình dựng sạch trong môi trường tách biệt, không xóa volume demo đang dùng. Tài khoản/fixture nên có lịch theo ngày demo hoặc có cách điều hướng rõ; tránh mở màn lịch trống vì seed ở ngày cũ. Cổng sử dụng và các bước cấu hình email phải được ghi đúng. Không đưa secret thật vào bộ nộp.

Điều kiện hoàn tất: từ bộ bàn giao có thể chạy Compose, đăng nhập, tìm giờ, giữ/confirm/cancel và quan sát nhắc lịch theo kịch bản đã mô tả.

## 3. Những cải tiến kỹ thuật có ích nhưng không phải điều kiện tối thiểu trong ảnh

**Phân định thuật toán giữa Gateway và Scheduling.** Hiện Gateway tạo/lọc slot trong SlotComposer; Scheduling kiểm tính hợp lệ lúc ghi. Kiến trúc này có logic nhưng phần thuật toán scheduling ở Gateway khá nhiều. Có thể chuyển tính slot sang Scheduling hoặc một module dùng chung với hợp đồng rõ, để Gateway chủ yếu thu thập/ghép dữ liệu. Nếu giữ hiện trạng, báo cáo phải vẽ đúng nơi tính toán, không nói toàn bộ core logic nằm trong Scheduling.

**Giảm phạm vi khóa ghi chung.** ScheduleWriteLock dùng một khóa Redis cho các thao tác lịch được bảo vệ, nên hai người đặt hai gia sư không liên quan cũng có thể chặn nhau và nhận 503. Đây là giới hạn thông lượng nhìn thấy từ code, chưa phải kết quả benchmark. Cải tiến khóa theo tài nguyên phải xử lý thứ tự lấy nhiều khóa, tránh deadlock và vẫn bảo vệ ràng buộc học viên/gia sư/course; không nên đơn giản xóa khóa.

**Quan sát worker rõ hơn.** Health của Notification hiện chủ yếu kiểm database. Có thể bổ sung số reminder Pending/Failed, độ trễ và trạng thái consumer để phân biệt “API còn sống” với “nhắc lịch đang hoạt động”. Không nhất thiết cần một màn quản trị lớn để đáp ứng đề.

**Khả năng cấu hình thời gian nhắc.** X=1 đang đáp ứng một chính sách trước X giờ. Đưa X vào cấu hình giúp demo và mở rộng thuận tiện hơn; đây là cải tiến, không phải lỗi thiếu chức năng bắt buộc từ ảnh.

**Tối ưu tìm kiếm khi dữ liệu lớn.** Gateway lọc toàn bộ các trang nguồn trước khi phân trang kết quả để không bỏ sót; chi phí tăng theo số gia sư. Nên đo trước khi tối ưu. Chưa có kết quả trong lượt này để kết luận hệ thống đáp ứng một mức tải cụ thể.

## 4. Bằng chứng và giới hạn của lần rà soát

- `docker ps`: 19 container đang chạy và báo healthy tại thời điểm kiểm tra.
- `dotnet test TutorMatching.slnx --verbosity quiet`: 8 project test, tổng 130 Passed, 0 Failed theo runner.
- Xác nhận `TEST_REDIS_CONNECTION` và `TEST_NOTIFICATION_DB` chưa cấu hình; các nhánh integration phụ thuộc chúng return sớm. Không dùng tổng Passed như bằng chứng Redis/PostgreSQL integration thành công.
- Đọc Program, Compose, Gateway composition, dashboard composition, khóa ghi và reminder worker.
- Chưa chạy lại browser E2E, thử tải, SMTP đầu cuối hay dựng môi trường từ đầu trong lần này.

Kết luận phù hợp là **đã có kiến trúc và nghiệp vụ đúng hướng, còn cần củng cố bản demo và bằng chứng kiểm chứng**. Không có cơ sở để nói “không còn lỗi” hoặc “chắc chắn đạt mọi tiêu chí chấm” chỉ từ ảnh đề bài và các kiểm tra trên.
