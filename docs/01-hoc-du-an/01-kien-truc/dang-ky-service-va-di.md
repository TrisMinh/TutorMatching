# Đăng ký service: bắt đầu từ một request đặt lịch

[Mục lục](../../README.md) · Tiếp theo: [Đọc Program.cs theo thứ tự khởi động](khoi-dong-program.md)

Đối chiếu mã nguồn đang làm việc ngày **29/11/2026**, gồm các thay đổi chưa commit trong worktree `main-integration`. Bài này giải thích cơ chế hiện có; các đoạn rút gọn đều được ghi rõ. Không cần làm bài tập hay tự chạy lệnh mới hiểu được kết quả.

## 1. Vì sao dự án cần “đăng ký”?

Học viên chọn một giờ rồi bấm tiếp tục. Scheduling phải biết học viên là ai, gia sư có dạy được giờ đó không và giờ ấy có đang được người khác giữ không. Một hàm xử lý HTTP không tự nhiên có sẵn kết nối Redis, database và công cụ gọi Tutor. Những thứ ấy phải được chuẩn bị và đưa đến nơi sử dụng.

Trong dự án, việc chuẩn bị đó chủ yếu nằm trong `Program.cs`. Ta nói với ứng dụng: “Khi có đoạn code cần công cụ giữ chỗ, hãy cung cấp `RedisBookingHoldStore`. Công cụ này cần kết nối Redis và đồng hồ; đây là cách lấy chúng.” Sau đó ASP.NET Core làm công việc tạo và cung cấp object theo các đăng ký ấy.

**Object** là một đối tượng đang tồn tại trong bộ nhớ. **Class** là phần code mô tả cách tạo và hành vi của loại object đó. Ví dụ `RedisBookingHoldStore` là class; một object tạo từ class này có thể thực hiện `TryCreateAsync` để giữ giờ trong Redis. Chỉ có file class trong thư mục chưa làm object xuất hiện ở nơi cần dùng.

## 2. Chữ service đang chỉ ba thứ khác nhau

Đây là điểm rất dễ khiến toàn bộ kiến trúc trở nên khó hiểu:

| Nơi nhìn thấy | “Service” nghĩa là gì? | Ví dụ trong TutorMatching |
|---|---|---|
| `builder.Services.AddSingleton(...)` | Thành phần trong bộ nhớ của **một ứng dụng .NET** | Công cụ giữ chỗ `IBookingHoldStore` |
| `services:` trong Compose | Một khai báo để Docker chạy container | `scheduling-service`, `redis`, `web` |
| URL trong `Services:Tutor` | Địa chỉ một ứng dụng khác để gọi qua mạng | `http://tutor-service:8080` |

Khai báo `AddSingleton<IBookingHoldStore, RedisBookingHoldStore>()` **không chạy một container Redis**. Nó cũng không thông báo cho Gateway rằng Scheduling đã xuất hiện. Ngược lại, Docker chạy thành công container Scheduling không tự đăng ký các class C# trong DI.

Ba việc phối hợp như sau: Docker cho ứng dụng một nơi chạy; cấu hình mạng cho nó địa chỉ cần liên hệ; DI chuẩn bị các object để code sử dụng các địa chỉ và kết nối ấy. Phần mạng được giải thích riêng ở [Docker, Gateway và địa chỉ service](ket-noi-service-docker-gateway.md).

## 3. Đọc một đăng ký thật, từng phần một

Trong [Scheduling/Program.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Program.cs>) có dòng:

```csharp
builder.Services.AddSingleton<IBookingHoldStore, RedisBookingHoldStore>();
```

`builder` là đối tượng đang chuẩn bị ứng dụng. `Services` là danh sách những thành phần ứng dụng có thể cung cấp. `AddSingleton` thêm một đăng ký với quy tắc dùng chung một instance trong DI container. Hai tên trong dấu `<...>` diễn đạt: nếu nơi sử dụng yêu cầu `IBookingHoldStore`, hãy cung cấp implementation `RedisBookingHoldStore`.

**Interface** `IBookingHoldStore` là một hợp đồng C#: công cụ giữ chỗ phải có các thao tác `TryCreateAsync`, `GetAsync`, `ReleaseAsync`. **Implementation** là class thực sự thực hiện các thao tác đó. Trong dự án này implementation dùng Redis. Interface không phải API HTTP; gọi phương thức interface ở đây vẫn là lời gọi trong tiến trình Scheduling.

Lợi ích cụ thể: handler giữ chỗ gọi `holdStore.TryCreateAsync(...)` mà không cần biết câu lệnh Lua được viết thế nào. Khi kiểm thử, có thể thay công cụ giữ chỗ bằng implementation kiểm thử mà không viết lại handler. Điều này không có nghĩa mọi thay thế đều giữ đúng nghiệp vụ: implementation thay thế vẫn phải đáp ứng cùng quy tắc chống trùng.

## 4. Làm sao tạo được RedisBookingHoldStore?

Trong [RedisBookingHoldStore.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs>), đầu class là:

```csharp
public sealed class RedisBookingHoldStore(
    IConnectionMultiplexer connection,
    TimeProvider timeProvider) : IBookingHoldStore
```

Đây là cú pháp constructor viết ngay ở đầu class. **Constructor** là nơi khai báo những thứ cần có để tạo object. Dấu `: IBookingHoldStore` cho biết class thực hiện hợp đồng đó.

Muốn tạo `RedisBookingHoldStore`, DI phải có hai thứ:

- `IConnectionMultiplexer`: đầu mối dùng kết nối Redis. Khi code lấy database Redis và chạy lệnh giữ chỗ, nó đi qua đầu mối này.
- `TimeProvider`: nguồn cung cấp thời gian để tính lúc hết hạn. Giữ chỗ hiện có thời hạn 300 giây; nếu không có đồng hồ thì không tính được hạn đó một cách rõ ràng.

Scheduling đã đăng ký cả hai trong `Program.cs`:

```csharp
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
    StackExchange.Redis.ConnectionMultiplexer.Connect(
        builder.Configuration.GetConnectionString("Redis")
        ?? "redis:6379,abortConnect=false"));
```

Dòng đầu đưa một instance có sẵn vào DI: đồng hồ hệ thống. Dòng thứ hai đưa vào một **factory**, tức hàm biết cách tạo object. Ký hiệu `_ => ...` là một lambda; tham số `_` không được dùng trong đoạn này. Khi DI cần tạo kết nối, factory đọc cấu hình Redis rồi gọi `Connect`.

`??` nghĩa là dùng giá trị bên phải nếu giá trị bên trái là `null`. Nó không có nghĩa “kết nối tới địa chỉ bên trái thất bại thì thử bên phải”. Cấu hình sai nhưng có giá trị vẫn được sử dụng; fallback không cứu được lỗi ấy.

Có thể hình dung việc giải quyết phụ thuộc như sau:

```text
Handler cần IBookingHoldStore
  → DI chọn RedisBookingHoldStore
    → constructor cần IConnectionMultiplexer → lấy kết nối đã đăng ký
    → constructor cần TimeProvider          → lấy TimeProvider.System
  → trả object giữ chỗ cho handler
```

Đó là **Dependency Injection (DI)**: thay vì handler tự tạo mọi thứ bằng `new`, những thứ handler cần được cung cấp từ bên ngoài. **Dependency** đơn giản là “thứ đoạn code này cần để làm việc”. DI container là bộ phận ghi nhớ đăng ký và dựng chuỗi object ấy.

## 5. DI truyền object tới endpoint, rồi endpoint gọi Application

Trong [BookingEndpoints.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs), lambda của `MapPost("/holds", ...)` nhận ba nhóm tham số:

| Nhóm | Ví dụ | Nguồn |
|---|---|---|
| Dữ liệu người dùng | `CreateHoldRequest request` | JSON body |
| Ngữ cảnh request | `ClaimsPrincipal principal`, `HttpContext`, `CancellationToken` | ASP.NET Core |
| Công cụ đã đăng ký | `SchedulingDbContext`, `IBookingHoldStore`, `ITutorClient` | DI container |

Sau đó lambda gọi `BookingHandlers.CreateHoldAsync(...)` trong [CreateHoldAsync.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/CreateHoldAsync.cs). Đây là lời gọi hàm C# thông thường: endpoint truyền dependency sang Application; DI không tự đi vào phương thức static đó để điền tham số.

```text
Program đăng ký IBookingHoldStore → RedisBookingHoldStore
  → ASP.NET lấy holdStore từ DI khi xử lý request
  → lambda endpoint nhận holdStore
  → lambda truyền holdStore vào BookingHandlers.CreateHoldAsync
  → use case gọi holdStore.TryCreateAsync
```

Trước khi gọi, endpoint đổi `HttpContext` thành `CallerContext` chỉ chứa authorization/correlation ID. Khi use case trả `ApplicationResult`, endpoint gọi `ToHttpResult()` để dựng mã HTTP và body. Nhờ vậy nơi xử lý nghiệp vụ không nhận cả đối tượng request của ASP.NET và không trả trực tiếp `IResult`.

`BookingHandlers` là lớp `static partial`: nhiều file cùng đóng góp phương thức vào một lớp. `partial` không có nghĩa là nhiều service/container, và không cần đăng ký `AddScoped<BookingHandlers>()`. Các dependency như DbContext vẫn phải đăng ký đúng lifetime trong Program.

Nếu thiếu đăng ký DI, ứng dụng có thể không dựng được endpoint hoặc không resolve được dependency. Đó là lỗi cấu hình phía server, không phải lý do để thêm DbContext/Redis connection vào JSON của trình duyệt.

## 6. Singleton, Scoped, Transient: object được dùng trong bao lâu?

**Lifetime** là quy tắc giữ và tái sử dụng instance của DI. Nó không phải thời hạn của dữ liệu nghiệp vụ.

| Lifetime | Cách hiểu | Chỗ áp dụng đã thấy trong dự án |
|---|---|---|
| Singleton | Một instance cho một DI container, thường sống cùng tiến trình | Đồng hồ, Redis multiplexer, booking hold store |
| Scoped | Một instance trong một scope; request HTTP thông thường có scope riêng | `SchedulingDbContext`, `SearchCompositionService`, `TokenService` |
| Transient | Resolve lần nào thì tạo instance lần ấy | Typed client được đăng ký bằng `AddHttpClient<ITutorClient, TutorClient>` |

Giả sử hai học viên gửi request cùng lúc tới cùng một Scheduling replica. Họ có hai `SchedulingDbContext` theo hai request scope, nhưng dùng chung instance `RedisBookingHoldStore` và Redis multiplexer của replica đó. Không phải vì dùng chung hold store mà dữ liệu hai người bị trộn: store thực hiện thao tác với các khóa Redis có thông tin của từng lịch/người dùng.

Tại sao `DbContext` cần scope riêng? Nó theo dõi các entity đang được xử lý và không phù hợp để nhiều request đồng thời dùng chung một instance. `AddDbContext<SchedulingDbContext>(...)` ở đây mặc định đăng ký scoped. Scoped không tự tạo transaction cho toàn bộ request; nơi cần transaction vẫn phải mở và commit theo code nghiệp vụ.

Tại sao Redis multiplexer dùng singleton? Đây là thành phần được thiết kế để tái sử dụng và quản lý kết nối. Tạo một kết nối mới cho từng thao tác giữ chỗ sẽ gây thêm chi phí không cần thiết.

**Singleton không có nghĩa một instance cho cả hệ thống.** Cấu hình HA hiện chạy ba Scheduling replica; mỗi tiến trình có DI container, multiplexer và hold store riêng. Chúng phối hợp được vì cùng thao tác lên Redis chung. Một biến C# trong singleton của replica A không tự xuất hiện trong replica B.

Cũng đừng nhầm singleton với TTL của hold: object giữ chỗ có thể sống nhiều giờ, nhưng một bản ghi giữ chỗ trong Redis hết hạn sau 300 giây.

## 7. AddHttpClient đăng ký cái gì?

Scheduling đăng ký:

```csharp
builder.Services.AddHttpClient<ITutorClient, TutorClient>(client =>
    client.BaseAddress = new Uri(
        builder.Configuration["Services:Tutor"] ?? "http://localhost:8082"));
```

Nó chuẩn bị một `HttpClient` có địa chỉ gốc rồi đưa client vào `TutorClient`. Trong [TutorClient.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Http/TutorClient.cs>), constructor `TutorClient(HttpClient httpClient)` nhận chính client đó. Hàm `ValidateAvailabilityAsync` mới thực sự gửi HTTP tới `/internal/v1/tutors/{tutorId}/availability?...`.

Vì thế có hai thời điểm khác nhau: **đăng ký cách gọi** lúc khởi động và **thực hiện cuộc gọi** khi handler cần kiểm lịch. Chỉ có `AddHttpClient` không chứng minh Tutor đang chạy hay trả lời được.

Dạng trên gọi là **typed client**: caller yêu cầu một kiểu C# cụ thể như `ITutorClient`. Gateway còn có **named client**, ví dụ `AddHttpClient("tutor", ...)`: caller dùng `IHttpClientFactory.CreateClient("tutor")` để lấy client theo tên. Tên `"tutor"` là tên đăng ký nội bộ của factory, không phải cơ chế Docker DNS.

Lifetime transient của typed client không có nghĩa mỗi lần phải thiết lập toàn bộ kết nối mạng từ đầu: HTTP client factory quản lý và tái sử dụng handler bên dưới. Không nên suy từ “object client mới” ra “một socket hoàn toàn mới”.

Địa chỉ đúng cũng chưa đủ để được phép truy cập. `TutorClient` chuyển tiếp Authorization; `StudentClient` hiện tạo token nội bộ có scope `student.profile`. Cấu hình client giải quyết “gọi tới đâu”, token giải quyết “bên nhận có cho phép không”.

## 8. Worker chạy nền lấy DbContext như thế nào?

Scheduling có `AddHostedService<OutboxPublisher>()`. Hosted service là thành phần được host quản lý vòng đời và cho chạy cùng ứng dụng, không phải một endpoint người dùng phải gọi. `OutboxPublisher` đọc sự kiện chờ gửi rồi đẩy tới RabbitMQ.

Worker sống lâu, trong khi `DbContext` chỉ nên sống trong một scope làm việc. Vì thế constructor worker nhận `IServiceScopeFactory`, rồi trong [OutboxPublisher.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxPublisher.cs>) có:

```csharp
await using var scope = scopeFactory.CreateAsyncScope();
var dbContext = scope.ServiceProvider.GetRequiredService<SchedulingDbContext>();
```

Nó tạo một phạm vi tạm cho lượt xử lý, lấy DbContext trong phạm vi đó, và giải phóng khi xong. `await using` bảo đảm giải phóng tài nguyên theo cơ chế bất đồng bộ. Đây là lý do không đưa thẳng một DbContext sống suốt tiến trình vào worker.

Ba Scheduling replica cũng có ba worker. DI không ngăn chúng gửi trùng sự kiện. Việc phối hợp đọc outbox và xử lý sự kiện lặp thuộc cơ chế database/message ở [chương outbox](../05-su-kien-thong-bao/rabbitmq-outbox-inbox.md).

## 9. Ghép lại với lần bấm giữ chỗ

Khi ứng dụng khởi động, các đăng ký trên tạo ra “bản hướng dẫn chuẩn bị dependency”. Khi request giữ chỗ tới, middleware xác thực và kiểm quyền; khóa ghi lịch có thể từ chối sớm nếu không lấy được khóa. Khi request tới handler, ASP.NET cung cấp DbContext, các HTTP client, store và đồng hồ theo đăng ký.

Handler kiểm thời gian, lịch bận và hồ sơ bằng các dependency ấy; store thực hiện giữ chỗ trong Redis. Request kết thúc thì scope của request được dọn. Redis multiplexer và hold store singleton vẫn còn cho request tiếp theo. Bản ghi hold trong Redis cũng không bị xóa chỉ vì scope kết thúc: vòng đời của nó do nghiệp vụ release/confirm và TTL quyết định.

Như vậy, DI trả lời câu hỏi **ai tạo và đưa công cụ cho handler**. Thuật toán trong handler trả lời **được phép giữ giờ nào**. Redis và PostgreSQL trả lời **các request đồng thời được phối hợp và lưu lại ra sao**. Ba phần liên quan với nhau nhưng không thay thế trách nhiệm của nhau.

## 10. Ví dụ mới: ReminderWorker và ProcessDueReminders

Notification đăng ký `AddSingleton<ProcessDueReminders>()`, `AddScoped<IEmailSender, SmtpEmailSender>()` và `AddHostedService<ReminderWorker>()`. Worker được host chạy nền, nhận processor qua constructor và gọi processor mỗi chu kỳ. Processor tạo scope riêng cho từng công việc để lấy NotificationDbContext và sender scoped; nó không giữ DbContext trong singleton.

Vì vậy nhìn vào thư mục có thể phân biệt: `Reminders/Infrastructure/Workers` quyết định nhịp chạy; `Reminders/Application` điều phối lấy/gửi/cập nhật reminder; `Reminders/Infrastructure/Email` giao tiếp SMTP. Xem [Program Notification](../../../src/Services/Notification/TutorMatching.Notification.Api/Program.cs) và [ProcessDueReminders](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Application/ProcessDueReminders.cs).
