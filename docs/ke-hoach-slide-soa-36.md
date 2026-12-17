# TutorMatching • Kế hoạch thuyết trình SOA

[Mở bản PowerPoint](../TutorMatching-SOA.pptx) gồm **36 trang, không có phụ lục.** Dự kiến 25 phút gồm 3 phút demo. Bìa và thành viên 1 phút, bài toán 2 phút, thiết kế hướng dịch vụ 4 phút, kiến trúc và hợp đồng 4 phút, luồng đặt lịch 5 phút, triển khai và xử lý lỗi 3 phút, kiểm chứng và kết luận 6 phút.

Bản 18 phút gồm 26 trang. Trình bày các trang 1–4, 6–12, 15–16, 18–22, 25, 27, 29, 31–33, 35–36. Dành 3 phút cho demo.

**Quy tắc gộp.** Đặt tác nhân cùng chức năng, so sánh năm dịch vụ trong một bảng, ghép công nghệ với sơ đồ triển khai và ghép kết luận với giới hạn. Giữ riêng sơ đồ xác nhận, thử lại và đăng ký khóa để người nghe đọc được từng bước.

**Nguồn.** Báo cáo TutorMatching (`TutorMatching-BaoCao.docx`) tháng 12/2026, các tệp dự án liên kết bên dưới và [Thomas Erl, chương 8](https://www.thomaserl.com/book/service-oriented-architecture-concepts-technology-and-design/table-of-contents/index.html). Số liệu kiểm thử trích từ báo cáo. Ảnh và sơ đồ dùng hình gốc của nhóm.

**Thiết kế.** Khung 16:9, Arial, nền trắng, xanh đậm cho tiêu đề và xanh lam cho dữ liệu cần chú ý. Sử dụng ghi chú trình bày cho mã nguồn và lời dẫn.

## Mở đầu

### 1. TutorMatching

Nền tảng kết nối gia sư và học sinh

Mở đầu bằng tình huống hai học sinh cùng nhìn thấy một giờ trống. Mời lớp dự đoán bước nào thực sự quyết định ai đặt được lịch.

*Bìa* [auth-tutor-02.jpg](../src/Web/TutorMatching.Web/public/assets/figma/auth-tutor-02.jpg)

### 2. Nhóm thực hiện và nội dung trình bày

Lớp 23NH11, học phần Kiến trúc hướng dịch vụ

Giới thiệu các thành viên. Bài trình bày đi từ một xung đột giờ học đến cách kiểm chứng kiến trúc bằng yêu cầu đồng thời.

*Bìa và mục lục*

## Bài toán và yêu cầu

### 3. Hai học sinh chọn giờ giao nhau thì sao?

A muốn học lúc 09:00. B chọn 09:30. Mỗi buổi kéo dài một giờ.

Hai giờ bắt đầu khác nhau vẫn có thể giao nhau. Giả sử A đã giữ được giờ đầu, hãy so sánh hai lựa chọn của B. Cả ba mốc dùng cùng múi giờ.

*§2.1, §6.2.1, hình 21* [SlotComposer.cs](../src/Gateway/TutorMatching.Gateway/Search/Domain/SlotComposer.cs), [RedisBookingHoldStore.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs)

### 4. Ai cung cấp dữ liệu cho một buổi học?

Học sinh và gia sư cùng quyết định những giờ có thể đặt.

Đọc sơ đồ bối cảnh C4 từ hai vai trò bên trái đến máy chủ thư bên phải. SMTP tiếp nhận thư xác minh, khôi phục mật khẩu và nhắc lịch.

*§1.1–1.3, §3.1, hình 2* [BusyScheduleEndpoints.cs](../src/Services/Student/TutorMatching.Student.Api/BusyTimes/Api/BusyScheduleEndpoints.cs), [CourseEndpoints.cs](../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Api/CourseEndpoints.cs)

### 5. Điều kiện để hệ thống chấp nhận lịch

Các yêu cầu chất lượng quyết định cách nhóm chia dịch vụ và kiểm thử.

Máy chủ so sánh theo UTC và giao diện chuyển sang múi giờ người dùng. Khi thiếu dữ liệu lịch, trả lỗi để tránh suy ra một giờ trống giả.

*§1.2, §2.1, §8.3, §8.7* [SlotComposerTests.cs](../tests/Gateway/TutorMatching.Gateway.Tests/SlotComposerTests.cs), [ConfirmAsync.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ConfirmAsync.cs)

## Thiết kế hướng dịch vụ

### 6. Kiến trúc hướng dịch vụ qua một lần đặt lịch

Trong SOA, bên sử dụng gọi một chức năng qua hợp đồng mà dịch vụ công bố.

Web là bên sử dụng, Scheduling là bên cung cấp. Qua hợp đồng HTTP, Web nhận mã giữ và hạn dùng mà không cần biết cấu trúc khóa Redis. Gateway định tuyến, còn Scheduling quyết định kết quả.

*§3.2, §5.4* [BookingEndpoints.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs), [CreateHoldAsync.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/CreateHoldAsync.cs)

### 7. Vì sao nhóm tách dịch vụ đặt lịch?

SOA định hướng cách chia trách nhiệm. Nhóm dùng microservice để triển khai từng phần.

Cột giữa là phương án giả định để so sánh. Nhóm không đo hiệu năng của phiên bản nguyên khối. Giải thích chi phí của việc có thể mở rộng riêng một thành phần.

*§4.1–4.3, §9.1–9.5* [compose.ha.yaml](../compose.ha.yaml)

### 8. Tám nguyên lý SOA trong TutorMatching

Mức độ áp dụng khác nhau giữa giao diện dịch vụ và hạ tầng vận hành.

Đánh giá theo tám nguyên lý của Thomas Erl. DNS chỉ giải quyết địa chỉ mạng. Nó không thay thế danh mục mô tả ý nghĩa nghiệp vụ. Khóa ghi chung cũng giới hạn tính tự chủ.

*§4, §9, đối chiếu Thomas Erl, chương 8* [ScheduleCompositionService.cs](../src/Gateway/TutorMatching.Gateway/Schedule/Application/ScheduleCompositionService.cs), [replicas.cfg](../deploy/haproxy/replicas.cfg)

### 9. Vì sao Tutor quản lý cả việc đăng ký khóa?

Dịch vụ quản lý sức chứa của lớp cũng cần kiểm tra lịch của từng buổi trong khóa.

Đây là cách phân tích ranh giới từ mã hiện có. Nếu một học sinh đăng ký khóa, Tutor kiểm tra số chỗ và mọi buổi trong khóa. Student trả giờ bận. Scheduling cung cấp booking riêng. Tách Course ra sẽ tạo thêm một hợp đồng đồng bộ lịch.

*§4.1, §6.4, §9.1* [EnrollInCourse.cs](../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/EnrollInCourse.cs), [QueryBusySlots.cs](../src/Services/Student/TutorMatching.Student.Api/BusyTimes/Application/QueryBusySlots.cs)

### 10. Năm dịch vụ và quyền sở hữu dữ liệu

Mỗi dịch vụ chịu trách nhiệm ghi vào một cơ sở dữ liệu PostgreSQL riêng.

Gateway là điểm vào và tổng hợp dữ liệu. Năm dịch vụ phía sau mới sở hữu dữ liệu nghiệp vụ. Messaging và thông báo cùng nằm trong Notification theo cấu trúc hiện tại.

*§5.1, §5.5–5.8, hình 8* [compose.yaml](../compose.yaml), [ConversationEndpoints.cs](../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Api/ConversationEndpoints.cs)

## Kiến trúc và hợp đồng

### 11. Kiến trúc tổng thể của TutorMatching

Web React gọi Gateway ASP.NET Core. YARP chuyển tiếp yêu cầu đến dịch vụ đích.

Theo một yêu cầu từ Web đến Gateway rồi Scheduling. Tìm vị trí Redis bảo vệ giữ chỗ và RabbitMQ vận chuyển sự kiện. Khi trình bày, phân biệt sơ đồ logic này với cấu hình nhân bản ở phần triển khai.

*§5.1, hình 6* [compose.yaml](../compose.yaml)

### 12. Gateway chuyển tiếp hoặc tổng hợp dữ liệu

Tìm kiếm và lịch cá nhân cần thông tin từ nhiều nguồn trong cùng một phản hồi.

Giải thích API Composition. Gateway chịu chi phí gọi nhiều nơi để Web chỉ gửi một yêu cầu. Dữ liệu tìm kiếm chỉ phản ánh thời điểm đọc. Dịch vụ nhận lệnh ghi phải kiểm tra lại.

*§4.2, §5.8, hình 11* [SearchCompositionService.cs](../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs), [ScheduleCompositionService.cs](../src/Gateway/TutorMatching.Gateway/Schedule/Application/ScheduleCompositionService.cs)

### 13. Scheduling kiểm tra gì trước khi ghi lịch?

Lớp API kiểm tra quyền. Lớp ứng dụng điều phối quy tắc và gọi các thành phần hạ tầng.

Lần theo BookingEndpoints, ConfirmAsync, Booking và SchedulingDbContext. Redis giữ trạng thái tạm thời. PostgreSQL lưu booking và outbox. Kiểm thử ranh giới mã nằm trong dự án Architecture.

*§5.2, §5.8, hình 15* [BookingEndpoints.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs), [ConfirmAsync.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ConfirmAsync.cs), [FeatureBoundaryTests.cs](../tests/Architecture/TutorMatching.Architecture.Tests/FeatureBoundaryTests.cs)

### 14. Khóa học và buổi riêng nằm ở hai kho dữ liệu

Mã định danh giúp các dịch vụ đối chiếu đúng người và đúng khoảng thời gian.

Quan hệ giữa các bảng trong một kho có thể dùng khóa ngoại. Với hai kho riêng, dịch vụ kiểm tra lịch qua hợp đồng HTTP. Không giả định một ràng buộc SQL có thể kiểm tra cả hai kho.

*§2.3, §5.5, hình 9* [EnrollInCourse.cs](../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/EnrollInCourse.cs), [ConfirmAsync.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ConfirmAsync.cs)

### 15. Hợp đồng API cho lượt giữ chỗ 5 phút

POST /api/v1/bookings/holds

Giữ chỗ thành công chưa tạo booking. Web dùng holdId và holdToken để gọi POST /api/v1/bookings. Không đưa giá trị token thật lên màn chiếu. Cặp thời hạn trả về gồm cancellationNoticeHours và cancellationDeadlineUtc.

*§5.4, §6.2* [CreateHoldAsync.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/CreateHoldAsync.cs), [BookingEndpoints.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs)

### 16. Khi nào cần HTTP, khi nào cần sự kiện?

Tính hợp lệ của lịch cần câu trả lời ngay. Thư nhắc có thể đến sau.

Gateway điều phối các lần đọc. Notification phản ứng khi nhận sự kiện mà không yêu cầu Scheduling chờ gửi thư. MessageId xác định sự kiện, CorrelationId nối các bước và event-version cho biết phiên bản.

*§3.2, §4.3, §9.3* [OutboxMessage.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxMessage.cs), [OutboxPublisher.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxPublisher.cs), [ScheduleCompositionEndpoints.cs](../src/Gateway/TutorMatching.Gateway/Schedule/Api/ScheduleCompositionEndpoints.cs)

## Đặt lịch và xử lý xung đột

### 17. Gateway lọc giờ trước khi phân trang

GET /api/v1/search/available-tutors

Gateway lấy giờ bận học sinh, sau đó đọc từng lô gia sư. Hai lời gọi lấy booking và buổi theo khóa chạy song song. Lọc sau phân trang có thể làm trang đầu trống dù trang sau còn người phù hợp.

*§6.1, §11.2* [SearchCompositionService.cs](../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs)

### 18. Từ ba giờ bắt đầu, chỉ một buổi còn trống

Gia sư rảnh 09:00–11:00. Học sinh bận 09:30–10:00.

SlotComposer gộp khoảng bận, làm tròn giờ bắt đầu lên mốc 00 hoặc 30 rồi quét ứng viên. Khoảng bận kết thúc đúng 10:00 nên buổi bắt đầu lúc 10:00 vẫn hợp lệ. Đây là ví dụ minh họa thuật toán.

*§6.1.1–6.1.3, hình 17–19* [SlotComposer.cs](../src/Gateway/TutorMatching.Gateway/Search/Domain/SlotComposer.cs), [SlotComposerTests.cs](../tests/Gateway/TutorMatching.Gateway.Tests/SlotComposerTests.cs)

### 19. Bốn khóa Redis bảo vệ một lượt giữ

A giữ gia sư T từ 09:00 đến 10:00. Mỗi người chiếm hai mốc nửa giờ.

Lua kiểm tra và đặt các khóa trong một thao tác nguyên tử. B chọn T lúc 09:30 sẽ đụng mốc thứ hai của T. Nếu A chọn gia sư khác cùng giờ thì mốc của A cũng chặn. Trống chỉ có nghĩa là lượt giữ này không chiếm mốc đó.

*§6.2.1, hình 21* [RedisBookingHoldStore.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs), [RedisBookingHoldStoreIntegrationTests.cs](../tests/Scheduling/TutorMatching.Scheduling.Tests/RedisBookingHoldStoreIntegrationTests.cs)

### 20. Ba lớp kiểm soát khi có người đặt cùng giờ

Mỗi lớp bảo vệ một phạm vi khác nhau khi các yêu cầu đến gần nhau.

Khóa ghi có TTL 120 giây và thời hạn yêu cầu là 45 giây. Khóa được nhả sớm khi thao tác kết thúc. Cơ chế này khác hold 5 phút. SQL không bảo vệ các bảng ở cơ sở dữ liệu khác.

*§8.1–8.2, §9.2* [ScheduleWriteLock.cs](../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ScheduleWriteLock.cs), [RedisBookingHoldStore.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs), [20261114041557_InitialScheduling.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114041557_InitialScheduling.cs)

### 21. Scheduling kiểm tra lại trước khi xác nhận

Thông tin giờ rảnh có thể thay đổi kể từ lúc tìm kiếm.

Dịch vụ từ chối nếu buổi đã bắt đầu hoặc có xung đột mới. Khi PostgreSQL phát hiện giao nhau, Scheduling hoàn tác giao dịch. Việc phát sự kiện diễn ra sau đó.

*§6.2, hình 20* [ConfirmAsync.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ConfirmAsync.cs)

### 22. Mất phản hồi có tạo thêm một booking?

Ứng dụng gửi lại cùng mã giữ chỗ và token sau khi lần xác nhận đầu đã thành công.

Nhấn mạnh tính lũy đẳng. Token gốc được đối chiếu qua giá trị băm. Người khác không thể dùng mã giữ để đọc booking. Yêu cầu tranh khóa vẫn có thể nhận 503 trước khi vào hàm xác nhận.

*§4.5, §6.2.2, hình 22* [ConfirmAsync.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ConfirmAsync.cs)

### 23. Một buổi trùng giờ chặn cả lượt đăng ký

Tutor kiểm tra mọi buổi trong khóa trước khi nhận học sinh.

Tutor xử lý đăng ký trong giao dịch Serializable cục bộ. Một buổi xung đột làm cả lượt đăng ký thất bại. Học sinh có thể rút trước buổi đầu theo điều kiện nghiệp vụ.

*§6.4–6.4.1, hình 25* [EnrollInCourse.cs](../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/EnrollInCourse.cs), [CourseLifecycleEndpoints.cs](../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Api/CourseLifecycleEndpoints.cs)

### 24. Lịch cá nhân sau khi hủy một buổi học

Gateway tổng hợp buổi riêng và buổi theo khóa cho từng vai trò.

Mở lịch cá nhân bằng GET /api/v1/schedule/me. Ảnh minh họa lịch học, không phải bằng chứng của một lần hủy. Giải thích vì sao thay đổi cấu hình về sau không sửa điều kiện đã chốt.

*§6.3, §6.5, §6.9, hình 23 và 26* [ScheduleCompositionService.cs](../src/Gateway/TutorMatching.Gateway/Schedule/Application/ScheduleCompositionService.cs), [CancelAsync.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/CancelAsync.cs), [student-dashboard.png](../docs/images/student-dashboard.png)

## Độ tin cậy và triển khai

### 25. Sự kiện đã lưu vẫn còn khi RabbitMQ tạm dừng

Transactional Outbox ghi sự kiện và booking trong cùng giao dịch PostgreSQL.

Publisher có thể phát lại nếu dừng trước khi lưu kết quả. Notification kiểm tra sự kiện đã xử lý, thử lại có giới hạn và chuyển sự kiện lỗi sang hàng đợi riêng. Không hứa gửi email đúng một lần.

*§4.3, §6.6, hình 27* [OutboxPublisher.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxPublisher.cs), [BookingEventConsumer.cs](../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Infrastructure/Messaging/BookingEventConsumer.cs), [BookingEventProjector.cs](../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Application/BookingEventProjector.cs)

### 26. Khi nào thư nhắc và tin nhắn có thể trùng?

Notification dùng mã định danh phù hợp với từng loại công việc.

Email có thể đến muộn do quét định kỳ. Nếu SMTP đã nhận thư mà tiến trình dừng trước khi lưu kết quả, vẫn có khả năng gửi lặp. Hội thoại còn kiểm tra tư cách thành viên trước khi đọc và gửi.

*§6.6–6.7, §11.3* [ProcessDueReminders.cs](../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Application/ProcessDueReminders.cs), [ConversationHandlers.cs](../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Application/ConversationHandlers.cs)

### 27. Ai được thực hiện từng thao tác?

JWT cho biết danh tính. Dịch vụ còn kiểm tra vai trò và quyền trên từng tài nguyên.

Phân biệt token định danh trong Authorization với holdToken của một lượt giữ. Luồng khôi phục mật khẩu dùng email. Nội bộ vẫn có kiểm tra quyền riêng cho thao tác đọc dữ liệu nhắc lịch.

*§5.6, §6.8, §8.3* [AuthEndpoints.cs](../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Api/AuthEndpoints.cs), [EmailVerificationEndpoints.cs](../src/Services/Identity/TutorMatching.Identity.Api/Verification/Api/EmailVerificationEndpoints.cs), [BookingEndpoints.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs)

### 28. Docker Compose tách các nhóm thành phần

Cấu hình cơ sở tổ chức Web, Gateway, dịch vụ và các kho dữ liệu theo mạng.

Dùng cấu hình cơ sở để giải thích mạng và dữ liệu bền vững. Khi cần nhân bản, nhóm nạp thêm compose.ha.yaml. Các con số bản sao ở trang sau chỉ áp dụng cho cấu hình bổ sung.

*§7.1–7.3, hình 29* [compose.yaml](../compose.yaml)

### 29. Ba bản sao Scheduling sau HAProxy

HAProxy tra Docker DNS, kiểm tra /health/ready và chọn bản sao có ít kết nối.

Mô phỏng bản sao thứ nhất dừng sau khi ghi. Bản sao tiếp theo có thể tra kết quả cũ nhờ cùng PostgreSQL và Redis. Gateway, HAProxy và các kho dùng chung vẫn là điểm phụ thuộc. Đây là phân tích cơ chế, không phải kết quả đo thời gian phục hồi.

*§7.4–7.5, hình 30* [compose.ha.yaml](../compose.ha.yaml), [replicas.cfg](../deploy/haproxy/replicas.cfg)

### 30. Khi một thành phần gặp lỗi

Cách phục hồi phụ thuộc vào việc giao dịch đã hoàn tất hay chưa.

Chọn một lỗi trước commit và một lỗi sau commit để so sánh. Dùng CorrelationId lần theo sự kiện. Khóa Redis hết hạn giúp tránh giữ khóa mãi khi tiến trình chết nhưng vẫn cần tôn trọng thời hạn xử lý.

*§8.5–8.6, §11.1–11.3* [ScheduleWriteLock.cs](../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ScheduleWriteLock.cs), [ConfirmAsync.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ConfirmAsync.cs), [ProcessDueReminders.cs](../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Application/ProcessDueReminders.cs)

## Kiểm chứng và kết luận

### 31. Số ca đạt tăng từ 23 lên 32 qua ba vòng

Nhóm kiểm thử 32 ca trên Docker Compose cục bộ với ba bản sao Scheduling.

Đọc theo thứ tự đạt, không đạt, chưa hoàn thành. Vòng 1 có 23, 6, 3. Vòng 2 có 29, 3, 0. Vòng 3 có 32, 0, 0. Đây là kết quả nhóm ghi trong báo cáo, chỉ áp dụng cho bộ ca đã chạy.

*§10.5, bảng 21*

### 32. 20 học sinh cùng yêu cầu giữ một giờ

Mỗi đợt chỉ có một yêu cầu giữ chỗ thành công trong kịch bản PERF-BOOK-01.

Các yêu cầu còn lại có thể gặp 409 hoặc 503 do khóa ghi. Kịch bản riêng PERF-BOOK-02 gửi 20 lần xác nhận cùng một hold trong mỗi vòng, với tiêu chí chỉ tạo một booking. Không đồng nhất số lần giữ với số lần xác nhận.

*§10.4.3, §10.5, bảng 22*

### 33. Thời gian phản hồi trong sáu kịch bản k6

Máy thử cục bộ ghi nhận 0% lỗi bất ngờ trong từng kịch bản.

p95 là mốc mà khoảng 95% quan sát không vượt quá. Các tình huống tranh chấp có cả phản hồi từ chối hợp lệ. Các mức tải khác nhau nên không dùng bảng để xếp hạng năng lực dịch vụ hoặc suy ra tải tối đa.

*§10.4.3, §10.5, bảng 22*

### 34. ZAP vẫn ghi nhận ba cảnh báo

Cả sáu ca bảo mật đạt tiêu chí của nhóm ở vòng cuối.

Báo cáo ZAP 2.17.1 ghi nhận 65 quy tắc đạt và 0 lỗi trên CLI baseline. Đó là phạm vi của lần quét. Vẫn cần rà soát các header và kiểm tra quyền trên từng tài nguyên.

*§10.4.4, §10.5, hình 34*

### 35. Demo với hai học sinh và một gia sư

Hai phiên học sinh cùng mở kết quả tìm kiếm trước khi A giữ chỗ.

Dành 3 phút. Chọn ngày tương lai, cùng múi giờ và hai tài khoản độc lập. Nếu giờ đã biến mất trên giao diện B, giải thích việc cập nhật danh sách và dùng kết quả kiểm thử đồng thời ở trang 32. Không chiếu token hoặc mật khẩu.

*§6.1–6.5, §7.2, hình 10* [tutor-dashboard.png](../docs/images/tutor-dashboard.png)

### 36. Gia sư không nhận hai lịch riêng trùng giờ

A giữ 09:00–10:00 trước. B không thể đặt cùng gia sư lúc 09:30.

Chốt ba trách nhiệm. Gateway tìm giờ, Scheduling quyết định ghi, Notification xử lý sau. Dù có ba bản sao, khóa toàn cục vẫn có thể chặn các lượt ghi độc lập. Ưu tiên kiểm thử chéo booking, khóa học và lịch bận trước mọi thay đổi.

*§9.1–9.5, §11.2–11.4, kết luận* [ConfirmAsync.cs](../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ConfirmAsync.cs), [ScheduleWriteLock.cs](../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ScheduleWriteLock.cs)
