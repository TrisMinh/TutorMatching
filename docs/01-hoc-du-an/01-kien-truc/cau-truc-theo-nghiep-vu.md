# Đọc cấu trúc mới từ một lần đặt lịch

## 1. Bắt đầu từ việc bạn muốn tìm

Giả sử cần sửa quy định hủy buổi học. Trước đây bạn mở `Endpoints`, tìm `BookingEndpoints`, rồi đọc cả tìm lịch, giữ chỗ, xác nhận và hủy trong một file dài. Bây giờ mở **Scheduling → Bookings → Application → CancelAsync.cs**. Tên thư mục cho biết nghiệp vụ; tên file cho biết thao tác.

Đây là cách tổ chức **theo tính năng/nghiệp vụ** (feature-first). Bên trong một tính năng, code lại được chia theo trách nhiệm. Cấu trúc này vận dụng cách nhìn theo nghiệp vụ từ repo thư viện mà thầy giới thiệu; không sao chép nguyên kiến trúc hoặc công nghệ của repo đó.

## 2. Cấu trúc ngoài cùng vẫn là microservices

```text
src/
├── Gateway/TutorMatching.Gateway/
│   ├── Search/        # Tìm gia sư và ghép các khoảng giờ
│   └── Schedule/      # Tổng hợp lịch cá nhân từ nhiều service
├── Services/
│   ├── Identity/      # Tài khoản, đăng nhập, xác minh email
│   ├── Tutor/         # Hồ sơ gia sư, môn học, khóa học
│   ├── Student/       # Hồ sơ học viên, giờ bận, gia sư đã lưu
│   ├── Scheduling/    # Giữ chỗ, xác nhận và hủy booking
│   └── Notification/  # Thông báo, chat, nhắc lịch
├── BuildingBlocks/    # Phần dùng chung như JWT, cấu hình SMTP
└── Web/               # React, đã chia thành các feature giao diện
```

Một **service** ở đây là một ứng dụng chạy riêng trong Docker. Một **feature/module** là một nhóm code bên trong ứng dụng đó. Thêm thư mục `Bookings` không tạo thêm container, database hoặc một service chạy riêng. Compose vẫn khởi động những ứng dụng cũ; Gateway vẫn là cửa vào API.

## 3. Bốn trách nhiệm bên trong một tính năng

Lấy Scheduling làm ví dụ:

```text
TutorMatching.Scheduling.Api/
├── Program.cs
├── Bookings/
│   ├── Api/BookingEndpoints.cs
│   ├── Application/
│   │   ├── CreateHoldAsync.cs
│   │   ├── ConfirmAsync.cs
│   │   ├── CancelAsync.cs
│   │   ├── BookingHandlers.cs
│   │   └── Ports/IBookingHoldStore.cs
│   ├── Domain/Booking.cs
│   └── Infrastructure/
│       ├── Redis/RedisBookingHoldStore.cs
│       ├── Http/TutorClient.cs
│       └── Messaging/OutboxPublisher.cs
└── Infrastructure/Persistence/
    ├── SchedulingDbContext.cs
    └── Migrations/
```

**Api là cửa nhận yêu cầu.** [BookingEndpoints](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs) khai báo URL, phương thức POST/GET, quyền Student/Tutor, nhận dữ liệu đầu vào và gọi thao tác xử lý. Nó không tự truy vấn database hay quyết định giờ trùng.

**Application là người điều phối một công việc.** [CreateHoldAsync](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/CreateHoldAsync.cs) kiểm tra yêu cầu giữ chỗ, gọi dịch vụ hồ sơ, kiểm tra lịch và yêu cầu kho giữ chỗ tạo hold. Một công việc như thế gọi là **use case**: chức năng mà người dùng thực sự thực hiện, chẳng hạn “giữ giờ này cho tôi”. Các file `*Handlers.cs` chứa phần trợ giúp chung cho các thao tác của cùng tính năng; `partial` chỉ cho phép chia một lớp C# thành nhiều file, không tạo thêm object hay server.

**Domain là dữ liệu cùng quy tắc của nghiệp vụ.** [Booking](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Domain/Booking.cs) biểu diễn một lần đặt học. Các hành vi xác nhận/hủy của mô hình quyết định trạng thái nào hợp lệ. Domain không biết request HTTP, Redis hay EF Core là gì. Vì thế kiểm thử quy tắc trạng thái không cần mở một website.

**Infrastructure là cách kết nối công nghệ cụ thể.** [RedisBookingHoldStore](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs) dùng Redis và Lua để giữ chỗ nguyên tử. Nếu thay Redis, quy tắc “phải giữ được chỗ trước khi xác nhận” vẫn có ý nghĩa; phần triển khai kho giữ chỗ sẽ cần thay.

`Ports/IBookingHoldStore.cs` là **hợp đồng** giữa Application và kho giữ chỗ: bên gọi cần tạo, đọc và thả hold. `IBookingHoldStore` không tự kết nối Redis. `Program.cs` đăng ký `RedisBookingHoldStore` làm bên thực hiện hợp đồng. Đây chính là liên hệ giữa cấu trúc thư mục và bài [đăng ký service/DI](dang-ky-service-va-di.md).

## 4. Lần theo nút Confirm từ trình duyệt đến database

1. Frontend gửi POST `/api/v1/bookings` cùng mã hold, token giữ chỗ và JWT người dùng.
2. Gateway chuyển request tới Scheduling; URL công khai không đổi sau đợt chuyển cấu trúc này.
3. `Bookings/Api/BookingEndpoints.cs` kiểm tra quyền qua policy, nhận input và gọi `BookingHandlers.ConfirmAsync`.
4. [ConfirmAsync](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ConfirmAsync.cs) kiểm tra hold thuộc người dùng, còn hạn và token đúng; kiểm tra lại các điều kiện cần thiết trước khi ghi.
5. Booking được tạo cùng sự kiện Outbox trong transaction. **Transaction** là nhóm thao tác ghi được chấp nhận cùng nhau: tránh tình trạng có booking nhưng thiếu bản ghi sự kiện để phát thông báo.
6. `SchedulingDbContext` ánh xạ các object sang bảng PostgreSQL. Ràng buộc ở database vẫn bảo vệ khỏi hai yêu cầu đặt trùng chạy đồng thời.
7. Use case trả `ApplicationResult.Created`. Adapter ở BuildingBlocks ánh xạ sang HTTP 201 và JSON. Application không trả trực tiếp `IResult` của ASP.NET nữa.
8. OutboxPublisher phát sự kiện; Notification xử lý và lên lịch nhắc. Hai service vẫn trao đổi sự kiện, không gọi trực tiếp lớp Domain của nhau.

`CallerContext` chỉ mang chuỗi Authorization và correlation ID cần dùng tiếp. Nó thay cho việc truyền cả `HttpContext` vào xử lý nghiệp vụ. Danh tính/quyền người dùng vẫn được truyền bằng `ClaimsPrincipal`; việc tách thư mục không bỏ bước kiểm tra chủ sở hữu.

## 5. Bản đồ tìm code của toàn hệ thống

| Ứng dụng | Module | Mở khi muốn hiểu hoặc sửa |
|---|---|---|
| Identity | Authentication | Đăng ký, đăng nhập, refresh/revoke token; JWT nằm ở Infrastructure/Security |
| Identity | Accounts | Cài đặt, khôi phục mật khẩu, dữ liệu phục vụ gửi thông báo |
| Identity | Verification | Mã xác minh, thời hạn/số lần thử; gửi SMTP nằm ở Infrastructure/Email |
| Tutor | Profiles | Hồ sơ, môn gia sư dạy, giờ khả dụng |
| Tutor | Subjects | Danh sách môn học được sử dụng trong bộ lọc |
| Tutor | Courses | Lưu khóa học, đăng ký/rút học, trạng thái, truy vấn giờ khóa học |
| Student | Profiles | Hồ sơ, sở thích học, danh sách gia sư đã lưu |
| Student | BusyTimes | Thêm/sửa/xóa lịch bận và truy vấn các khoảng bận |
| Scheduling | Bookings | Hold, booking, hủy, lịch đã chiếm, hồ sơ phục vụ buổi học |
| Notification | Notifications | Nhận sự kiện booking, thông báo chuông, đánh dấu đã đọc |
| Notification | Messaging | Hội thoại, tin nhắn, trạng thái đã đọc |
| Notification | Reminders | Claim lịch đến hạn, gửi, retry và ghi kết quả |
| Gateway | Search | Gọi nhiều API, trừ các khoảng bận, phân trang kết quả phù hợp |
| Gateway | Schedule | Ghép khóa học và booking thành lịch cá nhân có tên gia sư |

Không ép mọi module phải có đủ bốn thư mục. Ví dụ Subjects chỉ cần API, truy vấn Application và model Domain; nó chưa cần adapter riêng. Thư mục được tạo vì có trách nhiệm thực tế, không để trang trí sơ đồ.

## 6. Worker nhắc lịch bây giờ đọc như thế nào?

[ReminderWorker](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Workers/ReminderWorker.cs) phụ trách vòng lặp chạy định kỳ và xử lý lỗi của một chu kỳ. Nó gọi [ProcessDueReminders](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Application/ProcessDueReminders.cs) để thực hiện công việc: lấy bản ghi đến hạn, khóa bản ghi, claim, gửi, cập nhật Sent/Cancelled/Failed và ghi lần gửi.

[ReminderSchedule](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Domain/ReminderSchedule.cs) chứa quy tắc chuyển trạng thái và retry. [SmtpEmailSender](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Email/SmtpEmailSender.cs) kiểm tra lại người nhận, tùy chọn email và trạng thái buổi học rồi giao tiếp SMTP. Kiểm tra này vẫn thực hiện sát lúc gửi, vì lịch có thể bị hủy sau lúc nhắc được tạo.

Tách các file giúp nhìn rõ “khi nào chạy”, “làm việc gì” và “gửi bằng cách nào”. Nó không biến việc gửi email thành exactly-once: lỗi sau SMTP nhưng trước commit vẫn là giới hạn của cơ chế hiện tại.

## 7. Vì sao DbContext và migration còn dùng chung trong service?

Courses và Profiles cùng thuộc Tutor service và có những truy vấn liên quan. `Infrastructure/Persistence/TutorDbContext.cs` quản lý mô hình database của ứng dụng Tutor. Giữ một bộ migration cho database đó tránh tạo hai nơi cùng tuyên bố sở hữu một bảng.

**Migration** là lịch sử thay đổi cấu trúc database. Đợt này chỉ chuyển vị trí và cập nhật tên namespace của mô hình; giữ nguyên tên bảng, cột và ID migration. Không xóa dữ liệu, không tạo database mới chỉ vì đổi thư mục. Snapshot EF được cập nhật để tên kiểu mới khớp mô hình hiện tại.

## 8. Đây có phải Clean Architecture/Hexagonal hoàn toàn không?

Đây là **feature-first với phân tầng thực dụng bên trong từng service**. Domain được giữ độc lập với công nghệ lưu trữ và HTTP; các use case tách khỏi endpoint; Redis/SMTP/JWT/HTTP có vị trí rõ ràng. Tuy nhiên Application vẫn dùng EF Core/DbContext để query và điều phối transaction; một số use case gọi HTTP qua các client dùng chung. Vì vậy không nên viết trong báo cáo rằng tất cả dependency đều hướng vào Domain hoặc đã đạt Hexagonal thuần.

Cũng không nên coi việc đổi thư mục là đã hoàn thành DDD. **DDD** là thiết kế phần mềm dựa trên cách lĩnh vực hoạt động: phân định trách nhiệm, đặt tên đúng nghiệp vụ và đặt quy tắc ở nơi phù hợp. Cấu trúc mới tạo điều kiện cho cách làm đó, còn chất lượng quy tắc và ranh giới vẫn phải kiểm chứng bằng code và test.

## 9. Các kiểm tra bảo vệ cấu trúc

[FeatureBoundaryTests](../../../tests/Architecture/TutorMatching.Architecture.Tests/FeatureBoundaryTests.cs) phát hiện Domain import công nghệ/framework hoặc tầng Application/Infrastructure; phát hiện service use case nhận HttpContext/trả IResult; phát hiện endpoint bắt đầu chứa truy vấn/transaction/vòng lặp xử lý; kiểm tra không còn file trong các nhóm Endpoints/Domain/Security cũ ở gốc service. Đây là kiểm tra nguồn để chặn các vi phạm thường gặp, không phải bằng chứng toán học rằng mọi dependency đều đúng.

Kiểm thử hợp đồng kết quả kiểm tra HTTP 201 + Location, mã 422 và ProblemDetails. Kiểm thử tích hợp chạy với Redis/PostgreSQL; acceptance chạy toàn bộ backend với SMTP thử riêng. Chỉ build thành công chưa đủ để kết luận luồng đặt lịch và nhắc lịch vẫn hoạt động.
