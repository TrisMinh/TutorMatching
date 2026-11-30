# Từ Program.cs đến một ứng dụng nhận được request

[Mục lục](../../README.md) · Trước: [Đăng ký service và DI](dang-ky-service-va-di.md) · Tiếp: [Nối service qua Docker và Gateway](ket-noi-service-docker-gateway.md)

Đối chiếu source đang làm việc ngày 29/11/2026 tại worktree `main-integration`. Ta dùng Scheduling làm ví dụ chính vì ở đây có database, Redis, gọi service khác và worker chạy nền. Các service còn lại được đối chiếu ở cuối bài.

## 1. Program.cs là nơi lắp ứng dụng lại

Trong thư mục Scheduling có code nghiệp vụ booking, code giữ chỗ Redis và code gọi Tutor. Chỉ đặt các file cạnh nhau chưa cho biết ứng dụng sẽ dùng implementation nào, đọc cấu hình nào hoặc mở URL nào. [Program.cs của Scheduling](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Program.cs>) làm công việc nối các phần đó.

Dưới đây là **khung rút gọn** của file, không phải đoạn thay thế toàn bộ Program.cs:

```csharp
var builder = WebApplication.CreateBuilder(args)
    .AddTutorMatchingApi("scheduling");

// Đăng ký DbContext, Redis, clock, HTTP clients, worker, health checks.
var app = builder.Build();

app.MapTutorMatchingDefaults();
app.UseScheduleWriteLock();
app.MapBookingEndpoints();

// Tạo scope tạm, lấy DbContext và chạy migration.
app.Run();
```

Đọc từ trên xuống: chuẩn bị cấu hình → khai báo dependency → dựng ứng dụng → cấu hình đường xử lý HTTP → chuẩn bị schema → chạy host. Các dòng đăng ký không phải những request tự chạy nối tiếp nhau; chúng chuẩn bị hành vi sẽ dùng về sau.

## 2. CreateBuilder lấy cấu hình từ đâu?

`WebApplication.CreateBuilder(args)` chuẩn bị web host cùng cấu hình, logging và danh sách DI. Trong dự án, ta gặp khóa trong `appsettings.json` và các biến môi trường Docker. Ví dụ Scheduling đọc:

```csharp
builder.Configuration.GetConnectionString("SchedulingDb")
```

Tên này tương ứng khóa `ConnectionStrings:SchedulingDb`. Compose đặt biến `ConnectionStrings__SchedulingDb`; hai gạch dưới biểu diễn dấu phân cấp `:`. Nhờ vậy cùng code có thể kết nối database khác nhau tùy môi trường chạy.

Ở cấu hình mặc định của builder, biến môi trường ghi đè giá trị cùng khóa từ appsettings. Vì thế chỉ đọc `appsettings.json` chưa đủ biết địa chỉ cuối cùng trong Docker HA. Cần xem cả `compose.yaml` và `compose.ha.yaml`. Giá trị fallback viết sau `??` trong code chỉ dùng khi khóa không có giá trị, không phải lựa chọn ưu tiên trước Compose.

`Services:Student` và `ConnectionStrings:SchedulingDb` phục vụ hai giao tiếp khác nhau: khóa đầu chứa URL HTTP tới Student, khóa sau chứa thông tin kết nối PostgreSQL. Chúng không thể hoán đổi dù đều là chuỗi cấu hình.

## 3. AddTutorMatchingApi không phải phép tự động bí ẩn

Đây là hàm do chính dự án viết trong [ServiceDefaultsExtensions.cs](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ServiceDefaultsExtensions.cs>), không phải tên hàm có sẵn của .NET. Nó là **extension method**: cách viết cho phép gọi một hàm bổ sung bằng dấu chấm trên `builder`.

Khi Scheduling gọi `.AddTutorMatchingApi("scheduling")`, hàm làm những việc sau:

| Việc đăng ký | Nó giúp gì khi ứng dụng chạy? |
|---|---|
| `AddProblemDetails` | Chuẩn bị định dạng lỗi có thêm tên service và traceId để truy nguyên request |
| `AddExceptionHandler<DependencyExceptionHandler>` | Đăng ký thành phần xử lý nhóm lỗi phụ thuộc mà dự án hỗ trợ |
| `AddHealthChecks` | Chuẩn bị hạ tầng để kiểm tra tình trạng ứng dụng/phụ thuộc |
| `AddSingleton(new ServiceInstance(...))` | Giữ tên service và tên máy/container dùng cho header chẩn đoán |
| `AddRateLimiter` với policy `auth` | Khai báo giới hạn 120 lượt/phút theo IP cho policy này; không tự áp dụng cho mọi route |
| `AddOpenApi` | Chuẩn bị sinh mô tả API |
| `AddAuthentication().AddJwtBearer(...)` | Cấu hình cách đọc và xác thực bearer token |
| `AddAuthorization` | Chuẩn bị cơ chế kiểm quyền của endpoint |

Tên `"scheduling"` được dùng trong metadata chẩn đoán. Nó không tự tạo Docker hostname `scheduling-service`, không đăng ký URL trong Gateway và không tạo database.

Đoạn JWT đọc cấu hình, gọi `Validate()`, rồi đặt các kiểm tra issuer, audience, chữ ký, thuật toán và thời hạn. **Issuer** là bên phát hành token được chấp nhận; **audience** là bên token được phát hành để sử dụng. Có chữ ký đúng nhưng issuer/audience không phù hợp vẫn bị từ chối theo cấu hình này.

Hàm chỉ **đăng ký** cơ chế. Để xử lý HTTP còn cần phần `UseAuthentication`, `UseAuthorization` phía sau. Đây là khác biệt giữa chuẩn bị công cụ và đưa công cụ vào đường xử lý.

## 4. Build là ranh giới giữa chuẩn bị và cấu hình ứng dụng

`var app = builder.Build()` dựng ứng dụng từ các cấu hình và đăng ký đã khai báo. `app.Services` là nơi có thể resolve dependency. Tuy nhiên không nên hiểu Build là “đã kết nối thành công mọi thứ”. Nhiều object chỉ được tạo khi có nơi cần; một URL sai có thể chỉ lộ lỗi lúc cuộc gọi thực sự diễn ra.

Cũng không phải cứ Build xong là người dùng truy cập được. Trong Program hiện tại, còn bước migration trước `app.Run()`. Nếu migration thất bại, code không đi đến Run và ứng dụng chưa bắt đầu phục vụ bình thường.

## 5. Add, Use và Map khác nhau thế nào?

Ba tiền tố xuất hiện dày đặc nên dễ bị coi như cùng một loại đăng ký. Trong code hiện tại, nên đọc theo tác dụng:

| Lệnh thật | Tác dụng cụ thể |
|---|---|
| `AddAuthentication(...)` | Chuẩn bị các thành phần/cấu hình xác thực trong DI |
| `UseAuthentication()` | Cho middleware xác thực tham gia xử lý request |
| `MapBookingEndpoints()` | Khai báo đường dẫn, HTTP method và handler của booking |
| `.RequireAuthorization(...)` | Gắn yêu cầu quyền cho endpoint/group |

**Middleware** là đoạn code có thể chạy trước và sau phần xử lý tiếp theo. Nó có thể gọi `next` để đi tiếp hoặc trả response ngay. Ví dụ khóa ghi lịch có thể trả 503 trước khi handler tạo hold chạy.

**Endpoint** là nơi xử lý một cặp method/path cụ thể. Trong Scheduling, `MapGroup("/api/v1/bookings")` cộng với `MapPost("/holds", ...)` với lambda gọi `BookingHandlers.CreateHoldAsync(...)` tạo endpoint `POST /api/v1/bookings/holds`. Gắn role `Student` ở endpoint buộc người gọi đáp ứng quyền ấy; có một class tên CreateHoldRequest không tự tạo route.

Đừng suy tác dụng chỉ từ tên hàm. `MapTutorMatchingDefaults()` là hàm của dự án, bên trong **vừa gọi Use vừa gọi Map**. Muốn biết chính xác cần mở phần định nghĩa, không coi mọi hàm bắt đầu bằng Map chỉ có routing.

## 6. MapTutorMatchingDefaults bật những gì?

Hàm này gọi `UseExceptionHandler()` rồi, nếu cấu hình cho phép, gắn header nhận diện instance. Sau đó gọi `UseAuthentication()`, `UseRateLimiter()`, `UseAuthorization()`, và map OpenAPI cùng health endpoints.

Xác thực trả lời “request có danh tính hợp lệ nào?”. Phân quyền trả lời “danh tính đó được làm việc này không?”. Một Student đăng nhập hợp lệ vẫn không được thực hiện endpoint chỉ dành cho Tutor. Ở handler, còn cần kiểm tra sở hữu bản ghi: đúng role Student không cho phép hủy booking của Student khác.

Hai health URL có ý nghĩa khác nhau. `/health/live` được map với predicate không chạy các dependency checks; nó chủ yếu cho biết tiến trình đang phục vụ được health endpoint. `/health/ready` chạy các health check đã đăng ký. Scheduling đăng ký kiểm tra database và Redis, nên readiness phụ thuộc hai thành phần đó.

Readiness ở đây không kiểm hết mọi nghiệp vụ: Scheduling chưa đăng ký probe RabbitMQ trong Program. Vì vậy ready trả 200 không chứng minh email, outbox hoặc toàn bộ luồng đặt lịch đều thành công.

## 7. Vì sao migration phải tạo scope riêng?

Trước Run, Scheduling có đoạn:

```csharp
await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SchedulingDbContext>();
    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.MigrateAsync();
    }
}
```

Lúc này chưa có request HTTP nào để cung cấp request scope. Nhưng DbContext là scoped dependency. Program tạo scope tạm, lấy DbContext, áp dụng migration còn thiếu rồi giải phóng scope.

**Migration** là thay đổi schema database đã được ghi thành code: chẳng hạn thêm bảng hoặc cột. Nó khác việc seed tài khoản demo. `IsRelational()` kiểm tra provider thuộc loại database quan hệ; điều này cũng giúp phân biệt với provider không quan hệ dùng trong một số môi trường kiểm thử.

Nếu thiếu quyền sửa schema, database chưa sẵn sàng hoặc migration lỗi, chương trình có thể dừng ở đây. Đổi một nút trên frontend không sửa được lỗi khởi động ấy; phải nhìn log service và migration tương ứng.

Tutor còn có bước bổ sung catalog môn học sau migration. Vì vậy không thể kết luận mọi service đều chỉ chạy cùng một đoạn schema rồi Run; Tutor có bước dữ liệu riêng.

## 8. Run bắt đầu vòng đời phục vụ

`app.Run()` khởi động host và chờ cho đến khi ứng dụng dừng. Host quản lý web server và các hosted service đã đăng ký. Scheduling có OutboxPublisher; Notification có ba worker. Chúng không cần một người mở trang web mới bắt đầu làm việc.

Khi request đến, ASP.NET xác định endpoint, áp dụng pipeline/quyền tương ứng và cung cấp các dependency cần thiết. Việc Map endpoint trước Run là công bố cách xử lý; handler chỉ thực thi khi request phù hợp được nhận.

## 9. Bản đồ đăng ký của cả sáu ứng dụng

Bảng này tóm tắt phần riêng trong từng `Program.cs`; cả sáu còn dùng các đăng ký chung đã giải thích phía trên. Nó không phải danh sách mọi class có trong repository: nhiều class nghiệp vụ được tạo trực tiếp, không cần đăng ký vào DI.

| Ứng dụng | Thành phần riêng được chuẩn bị | Phần được đưa ra hoạt động |
|---|---|---|
| Identity | IdentityDbContext; đồng hồ; verification email sender và EmailVerificationService dạng scoped; password hasher singleton; TokenService scoped tạo qua factory | Auth, email verification, account endpoints; kiểm SMTP settings; migration; database readiness |
| Tutor | TutorDbContext; đồng hồ; AccountDirectoryClient; StudentBusyClient; HTTP clients có tên student/scheduling; Redis singleton | Tutor/subject/course endpoints; khóa ghi lịch; chuyển một số xung đột DB thành 409; migration và catalog; database/Redis readiness |
| Student | StudentDbContext; đồng hồ; Redis; HTTP factory; AccountDirectoryClient; StudentProfileBootstrap scoped | Hồ sơ và busy schedule endpoints; khóa ghi lịch tùy cấu hình; migration; database readiness |
| Scheduling | SchedulingDbContext; đồng hồ; Redis; IBookingHoldStore; AccountDirectoryClient; ITutorClient/IStudentClient; StudentBusyClient; OutboxPublisher | Booking endpoints; khóa ghi lịch; migration; database/Redis readiness |
| Notification | NotificationDbContext; đồng hồ; AccountDirectoryClient; IEmailSender scoped; ProcessDueReminders singleton; các named HTTP clients; BookingEventConsumer, ReminderWorker, CourseReminderSync | Notification/chat endpoints; policy messaging 60 lượt/phút; kiểm SMTP settings; migration; database readiness |
| Gateway | YARP reverse proxy; HTTP clients tutor/scheduling/student; đồng hồ; SearchCompositionService scoped | Endpoint tìm kiếm tổng hợp và các route reverse proxy; không đăng ký DbContext nghiệp vụ trong Program |

Để mở đúng nguồn, xem [Identity](<../../../src/Services/Identity/TutorMatching.Identity.Api/Program.cs>), [Tutor](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Program.cs>), [Student](<../../../src/Services/Student/TutorMatching.Student.Api/Program.cs>), [Scheduling](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Program.cs>), [Notification](<../../../src/Services/Notification/TutorMatching.Notification.Api/Program.cs>) và [Gateway](<../../../src/Gateway/TutorMatching.Gateway/Program.cs>).

Có hai chi tiết đáng chú ý từ bảng. Student dùng Redis nhưng Program chỉ đăng ký database readiness, nên không được diễn giải readiness của Student giống Scheduling. Gateway không có DbContext riêng trong Program nhưng vẫn có thể hỏng chức năng tìm kiếm khi service phía sau lỗi: không sở hữu database không có nghĩa không có dependency.

## 10. Những lỗi “đăng ký rồi mà vẫn không chạy”

| Hiện tượng | Phân biệt nguyên nhân thế nào trong dự án này? |
|---|---|
| Có class nhưng DI không tạo được | Kiểm kiểu constructor yêu cầu có đăng ký không; implementation có dependency thiếu không |
| Có `AddHttpClient` nhưng gọi Tutor thất bại | Kiểm URL sau khi áp dụng environment, container mạng, health và token; đăng ký client không bảo đảm kết nối |
| Có file endpoint nhưng URL 404 | Kiểm Program đã gọi hàm Map và Gateway đã có route phù hợp chưa |
| Chạy một service được, chạy HA lại tranh chấp | Mỗi replica có DI riêng; phải kiểm cơ chế khóa Redis/database thay vì trông chờ singleton |
| API chưa mở cổng | Kiểm lỗi cấu hình, migration và startup trước Run |
| Ready trả 200 nhưng thông báo không đến | Kiểm worker, broker và outbox; ready chỉ bao phủ những probe được đăng ký |

Các trường hợp trên là cách giải thích vị trí lỗi có thể nằm, không phải khẳng định tất cả đang xảy ra trong bản chạy hiện tại.
