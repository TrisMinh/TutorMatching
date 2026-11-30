# DDD, cấu trúc backend và cách một request được xử lý

[Mục lục](../../README.md)

**Phần giải thích nền bổ sung:** [Cách đăng ký, khởi động và kết nối service](dang-ky-service-va-di.md). Bài này đi từ từng dòng cấu hình đến tác dụng trong dự án, nên đọc trước phần chuyên sâu bên dưới.

<!-- project-walkthrough:start -->
## DDD được dùng ở TimeSlot.Create như thế nào?

Khi nhận giờ Student chọn, Scheduling không tạo một object thời gian bất kỳ rồi hy vọng mọi caller nhập đúng. Nó đi qua `TimeSlot.Create`, nơi các quy tắc được viết thành code:


**Code thật:** [TimeSlot.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Domain/TimeSlot.cs>)

```csharp
if (startAtUtc.Second != 0 || startAtUtc.Millisecond != 0 || startAtUtc.Minute is not (0 or 30))
{
    throw new ArgumentException("Booking start must align to minute 00 or 30.", nameof(startAtUtc));
}

if (endAtUtc - startAtUtc != TimeSpan.FromMinutes(60))
{
    throw new ArgumentException("A booking slot must last exactly 60 minutes.", nameof(endAtUtc));
}

return new TimeSlot(startAtUtc, endAtUtc);
```

Điều kiện đầu từ chối 19:15 hoặc 19:00:30 vì lịch chỉ bắt đầu ở phút 00/30 và không có giây lẻ. Điều kiện sau từ chối 19:00–20:30 vì booking 1–1 hiện bắt buộc 60 phút. `return` chỉ chạy nếu đã vượt các kiểm tra. Quy tắc UTC nằm ngay trước đoạn được trích trong cùng factory.

Đây là chỗ cụ thể áp dụng **value object** và **invariant**: quy tắc của TimeSlot đi cùng kiểu dữ liệu, thay vì lặp một bản trong mỗi màn hình. Tuy vậy hold/token/ownership không thuộc TimeSlot; chúng được handler kiểm vì cần database và thông tin người gọi.

DI cũng có chỗ áp dụng rõ trong Scheduling Program:


**Code thật:** [Program.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Program.cs>)

```csharp
builder.Services.AddSingleton<IBookingHoldStore, RedisBookingHoldStore>();
```

Handler yêu cầu `IBookingHoldStore`; khi chạy thật container DI cung cấp RedisBookingHoldStore. Interface nói “tôi cần khả năng giữ chỗ”, class hiện thực nói “tôi làm việc đó bằng Redis”. Handler không phải tự mở kết nối Redis ở mỗi request. Giải thích các thuật ngữ backend phía dưới đều xuất phát từ những vai trò này.
<!-- project-walkthrough:end -->

## DDD bắt đầu từ ngôn ngữ nghiệp vụ

**Domain** là lĩnh vực vấn đề: ghép gia sư, quản lý lịch, khóa học và tài khoản. **Domain-Driven Design** là cách thiết kế phần mềm lấy mô hình và quy tắc của lĩnh vực làm trung tâm.

Một nhóm dùng lẫn “slot”, “booking” và “hold” như cùng một thứ sẽ dễ viết sai. Vì vậy cần **ubiquitous language**: bộ từ được dùng thống nhất giữa trao đổi, code và tài liệu. Dự án phân biệt `TimeSlot` là khoảng thời gian, `BookingHold` là giữ tạm, `Booking` là lịch đã xác nhận/hủy.

## Bounded context: một mô hình có nghĩa trong một ranh giới

Identity xem một người là `UserAccount`: email, hash mật khẩu, trạng thái tài khoản. Tutor xem người đó là `TutorProfile`: giới thiệu, kinh nghiệm, môn dạy. Cùng người thật nhưng hai mô hình khác nhau vì phục vụ câu hỏi khác nhau.

Ranh giới mà mô hình và từ ngữ có nghĩa nhất quán gọi là **bounded context**. Dự án dùng năm context tương ứng năm service chính. Đây không phải quy luật mọi hệ thống phải theo: một context có thể triển khai theo cách khác khi quy mô thay đổi.

## Entity, value object và aggregate

**Entity** có định danh và vòng đời. Booking vẫn là booking cũ sau khi đổi `Confirmed` thành `Cancelled`, vì `Id` không đổi.

**Value object** được hiểu qua giá trị. `TimeSlot` gồm bắt đầu/kết thúc; hai slot có cùng giá trị thời gian biểu diễn cùng khoảng. Trong mã nó là `readonly record struct`, có factory kiểm UTC, mốc phút và độ dài 60 phút.

**Aggregate** là nhóm dữ liệu/nghiệp vụ cần được quản lý như một đơn vị nhất quán. **Aggregate root** là điểm vào để thay đổi nhóm đó. `Booking.Cancel()` kiểm người tham gia và chuyển trạng thái thay vì để caller tùy ý gán trạng thái.

Tuy vậy, không phải mọi quy tắc đều nằm trong entity hiện tại. Kiểm hạn hủy nằm trong `Bookings/Application/CancelAsync.cs`; Course dùng nhiều property có setter công khai và các use case trong `Courses/Application` điều phối nghiệp vụ. Vì vậy mã có áp dụng ý tưởng DDD nhưng chưa phải một mô hình miền phong phú đồng đều trên mọi service.

## ASP.NET Core và Minimal API

ASP.NET Core nhận HTTP, chọn endpoint, liên kết input vào tham số C#, gọi handler và tạo response. Dự án dùng **Minimal API**, ví dụ `MapPost("/holds", ...)` nhận input/dependency rồi gọi `BookingHandlers.CreateHoldAsync(...)` thay vì bắt buộc tạo lớp Controller.

`MapGroup("/api/v1/bookings")` gom tiền tố và chính sách chung. Lambda của endpoint nhận `ClaimsPrincipal`, DbContext, HTTP client, `TimeProvider` và `CancellationToken` qua tham số. Nó truyền các giá trị cần thiết vào use case Application. `HttpContext` được đổi thành `CallerContext`; kết quả Application được đổi sang HTTP qua `ToHttpResult()`.

**Model binding** là bước framework đọc route/query/body để đưa vào tham số. Chẳng hạn `reasonCode` của hủy booking là query string; `ConfirmBookingRequest` được đọc từ JSON body. Đặt sai vị trí dữ liệu có thể khiến request bị từ chối trước khi nghiệp vụ chạy.

## Dependency Injection — truyền công cụ vào nơi cần dùng

Scheduling cần nơi giữ hold nhưng không nên tự tạo kết nối Redis ở từng handler. `Program.cs` đăng ký `IBookingHoldStore` với `RedisBookingHoldStore`. Framework truyền đối tượng đó vào lambda của endpoint. Lambda gọi phương thức Application và truyền tiếp object; các lớp `*Handlers` là static partial, không được DI tự tạo instance. Đây là **DI**.

Lợi ích là tách “cần khả năng giữ chỗ” khỏi “giữ chỗ bằng Redis”. Khi kiểm thử, có thể thay bằng một hiện thực khác ở đúng ranh giới; khi chạy thật vẫn dùng Redis.

Các lifetime thường thấy:

| Lifetime | Ý nghĩa | Liên hệ dự án |
|---|---|---|
| Singleton | Một instance dùng chung trong tiến trình | TimeProvider, Redis multiplexer |
| Scoped | Một instance trong một scope, thường là một HTTP request | DbContext, một số service điều phối |
| Transient | Tạo mới mỗi lần resolve | Các dependency phù hợp cần đời sống ngắn |

DbContext không nên dùng đồng thời như một singleton cho mọi request. Worker sống lâu nên tạo scope mỗi vòng xử lý để lấy DbContext có vòng đời đúng.

## Middleware: trạm kiểm soát trên đường request

Middleware là thành phần chạy trên pipeline HTTP. Nó có thể đọc request, đặt thông tin cho bước sau, gọi `next`, rồi xử lý response khi quay về.

`MapTutorMatchingDefaults` đặt exception handler, authentication, rate limiter và authorization. Tutor/Scheduling thêm `UseScheduleWriteLock` để các thao tác ghi phù hợp phải lấy khóa trước khi thực thi.

Authentication tạo thông tin người dùng từ token. Authorization quyết định endpoint có cho người đó thực hiện không. Thứ tự cần hợp lý: kiểm quyền theo role trước khi token được phân tích sẽ không có dữ liệu đáng tin để kiểm.

## EF Core và LINQ

**ORM** là công cụ ánh xạ object trong chương trình với dữ liệu quan hệ. EF Core là ORM đang dùng. `DbContext` đại diện phiên làm việc với database; `DbSet<Booking>` đại diện tập entity có thể truy vấn.

LINQ như `Where(b => b.StudentUserId == uid)` thường được EF dịch thành SQL. `ToListAsync` là thời điểm thực thi truy vấn và lấy kết quả. `AsNoTracking` nói rằng đây là dữ liệu chỉ đọc, không cần theo dõi thay đổi để cập nhật.

Khi code gọi `db.Bookings.Add(booking)`, hàng chưa nhất thiết được ghi ngay. `SaveChangesAsync` mới đẩy thay đổi xuống database. `CommitAsync` xác nhận transaction đã hoàn tất. Phân biệt ba mốc này rất quan trọng khi đọc outbox.

## Async, cancellation và thời gian kiểm thử

`await` cho phép chờ I/O mà không giữ thread theo kiểu chặn. `CancellationToken` truyền ý định hủy khi client ngắt hoặc deadline hết. Nó không phải nút hoàn tác thần kỳ: database đã commit thì hủy request không tự xóa dữ liệu.

`TimeProvider` là nguồn thời gian được truyền vào để test có thể dùng một mốc cố định. Mã hiện dùng cả `TimeProvider` và `DateTimeOffset.UtcNow`, nên chưa mọi chỗ đều kiểm soát thời gian theo cùng cách.

## BuildingBlocks nên hiểu thế nào?

BuildingBlocks chia sẻ cơ chế kỹ thuật: JWT options, HTTP defaults, SMTP settings, readiness và khóa phối hợp. Không có một shared DbContext chứa tất cả bảng của năm dịch vụ.

Tuy nhiên `ScheduleWriteLock` và `AccountDirectoryClient` mang hiểu biết cụ thể của hệ thống. Shared code vẫn tạo phụ thuộc: đổi cách khóa hoặc cấu hình JWT có thể ảnh hưởng nhiều service, nên không thể xem thư mục dùng chung là nơi vô hại để đặt mọi thứ.
