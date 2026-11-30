# 02. Kiến thức nền để đọc dự án mà không bị ngợp

[Mục lục](../README.md)

<!-- project-walkthrough:start -->
## Nhìn một request thật thay vì bắt đầu bằng thuật ngữ

Chọn thao tác **Confirm booking** làm ví dụ xuyên suốt. UI không tự viết SQL. Nó gọi phương thức dưới đây trong GatewayClient:


**Code thật:** [GatewayClient.ts — dòng 325](<../../src/Web/TutorMatching.Web/src/api/GatewayClient.ts>)

```typescript
confirmBooking(input: { holdId: string; holdToken: string }) {
  return this.request<Booking>('/api/v1/bookings', {
    method: 'POST',
    body: JSON.stringify(input),
  });
}
```

`input` chỉ có Hold ID và proof; `JSON.stringify` biến object JavaScript thành JSON; `method: POST` chọn hành động ghi. Chuỗi `/api/v1/bookings` là địa chỉ chức năng, không phải tên bảng SQL.

Server nối địa chỉ đó tới handler bằng hai dòng ở BookingEndpoints:


**Code thật:** [BookingEndpoints.cs — dòng 17](<../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Endpoints/BookingEndpoints.cs>)

```csharp
var group = endpoints.MapGroup("/api/v1/bookings").WithTags("Bookings").RequireAuthorization();
group.MapPost("/holds", CreateHoldAsync).RequireAuthorization(policy => policy.RequireRole("Student"));
group.MapDelete("/holds/{holdId:guid}", ReleaseHoldAsync).RequireAuthorization(policy => policy.RequireRole("Student"));
group.MapPost("/", ConfirmAsync).RequireAuthorization(policy => policy.RequireRole("Student"));
group.MapGet("/", ListAsync);
```

`MapGroup` tạo tiền tố chung. `MapPost("/", ConfirmAsync)` có nghĩa POST đến tiền tố đó sẽ chạy ConfirmAsync. `RequireRole("Student")` chặn người không có vai trò Student trước khi handler đặt lịch làm việc. `MapGet` cùng đường dẫn lại chạy ListAsync: method khác thì hành động khác.

**Vì vậy các thuật ngữ gắn trực tiếp với code như sau:** API là khả năng xác nhận lịch mà backend cung cấp; endpoint là POST bookings; DTO là ConfirmBookingRequest; JSON là body được stringify; server handler là ConfirmAsync; database chỉ xuất hiện sau khi handler kiểm quyền và hold.

Phần lý thuyết dưới đây là lời giải nghĩa cho các thành phần vừa nhìn thấy, không phải một hệ thống khác ngoài dự án.
<!-- project-walkthrough:end -->

## Client và server

**Client** là bên yêu cầu công việc. Trong dự án, trình duyệt chạy React là client khi gọi API. **Server** là bên nhận yêu cầu và xử lý. Identity là server khi nhận đăng nhập, nhưng Notification lại là client khi gọi Identity để hỏi địa chỉ email. Hai từ này mô tả vai trò trong một lần giao tiếp, không phải nhãn cố định của một máy.

Frontend chạy ở trình duyệt chịu trách nhiệm hiển thị và tương tác. Backend chạy ở server quyết định nghiệp vụ, kiểm quyền, đọc/ghi dữ liệu. Một nút bị ẩn trên frontend giúp trải nghiệm hợp lý nhưng không ngăn người khác tự gửi request; vì vậy backend phải tự kiểm quyền.

## API, endpoint và HTTP

**API** là cách một chương trình cho chương trình khác sử dụng chức năng của mình. Có thể hình dung như thực đơn: tên món, dữ liệu cần đưa vào và kết quả nhận về đều có quy ước.

**Endpoint** là một chức năng cụ thể được nhận diện bằng HTTP method và đường dẫn. `GET /api/v1/bookings` và `POST /api/v1/bookings` cùng đường dẫn nhưng khác chức năng: một bên đọc danh sách, một bên xác nhận booking.

Một request minh họa:

```http
POST /api/v1/bookings
Authorization: Bearer <access-token-cua-nguoi-dung>
Content-Type: application/json

{
  "holdId": "11111111-1111-4111-8111-111111111111",
  "holdToken": "gia-tri-tra-ve-tu-buoc-tao-hold"
}
```

Đây là mẫu để giải thích cấu trúc, không phải dữ liệu chạy được. `Authorization` mang bằng chứng đăng nhập. `Content-Type` cho biết body dùng JSON. `holdId` nhận diện lần giữ chỗ, còn `holdToken` là bằng chứng bí mật của lần đó.

Response có status và có thể có body. `201` thường báo vừa tạo thành công; `409` nói thao tác xung đột với trạng thái hiện có. HTTP là cách giao tiếp, không tự làm các quy tắc nghiệp vụ đúng: việc kiểm hold thuộc mã Scheduling.

## JSON và DTO

JSON là văn bản biểu diễn object, array, string, number, boolean và null. `{ "status": "Confirmed" }` là object có một thuộc tính. `[{...}, {...}]` là danh sách.

**DTO — Data Transfer Object** là hình dạng dữ liệu dùng để truyền qua ranh giới. `ConfirmBookingRequest(Guid HoldId, string HoldToken)` là DTO đầu vào. DTO khác entity database: không cho client gửi toàn bộ Booking rồi tự chọn `StudentUserId`, `Status` hoặc `ConfirmedAtUtc`.

Frontend dùng TypeScript để mô tả kiểu dữ liệu, backend dùng C# record/class. Kiểu TypeScript giúp phát hiện lỗi lúc phát triển nhưng không chứng minh server thực sự trả đúng dữ liệu. Vì thế vẫn cần contract và kiểm thử.

## Database, bảng, hàng và khóa

Database là nơi lưu dữ liệu có cấu trúc. Bảng `bookings` chứa nhiều hàng, mỗi hàng là một booking. Cột `id` nhận diện booking. **Primary key** đảm bảo không có hai hàng cùng định danh. **Foreign key** liên kết một hàng với hàng hợp lệ khác trong cùng phạm vi dữ liệu.

`UserId` trong Identity và `StudentId` trong Student là hai định danh khác nhau. Một cái nói “tài khoản đăng nhập nào”, cái kia nói “hồ sơ học sinh nào”. Scheduling lưu cả hai để vừa kiểm lịch theo hồ sơ vừa kiểm quyền theo người đăng nhập.

**UUID/Guid** là định danh 128 bit thường hiển thị dạng `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`. Khó đoán không có nghĩa là được phép truy cập: biết UUID booking người khác vẫn phải bị từ chối.

## Tiến trình, instance và container

Tiến trình là một chương trình đang chạy. Một service có thể chạy ba tiến trình với cùng mã; mỗi bản đang chạy gọi là một **instance/replica**. Scheduling trong cấu hình HA có ba replica.

Container đóng gói môi trường chạy và cô lập tiến trình. Nó không phải database, cũng không đồng nghĩa với microservice. Một container PostgreSQL là hạ tầng; một container Scheduling là ứng dụng nghiệp vụ. Một service có nhiều container replica vẫn là một service về mặt trách nhiệm.

## Đồng bộ và bất đồng bộ

Gọi HTTP hỏi Tutor có rảnh không là giao tiếp **đồng bộ về nghiệp vụ**: Scheduling cần câu trả lời để ra quyết định tiếp theo. `await` giúp chương trình không chặn một thread vô ích trong thời gian chờ, nhưng caller vẫn cần kết quả.

Phát `BookingConfirmed` là **bất đồng bộ về nghiệp vụ**: booking commit trước, thông báo được xử lý sau. Người dùng không cần chờ SMTP gửi xong mới có lịch học.

Từ “async” trong C# và “event bất đồng bộ” thuộc hai cấp độ khác nhau. Viết `async Task` không tự tạo kiến trúc event-driven.

## Tính nguyên tử và idempotency

**Atomicity — tính nguyên tử** nghĩa là một nhóm thao tác thành công trọn bộ hoặc không có tác động dang dở. Booking và hàng outbox phải cùng commit. Nếu chỉ có booking mà không có ý định phát thông báo, hệ thống có thể bỏ sót sự kiện mãi mãi.

**Idempotency — tính lặp an toàn** nghĩa là gửi lại cùng một ý định không gây thêm tác động ngoài ý định đầu. Sau khi booking commit nhưng mạng mất response, gửi lại cùng hold/proof phải trả booking đã có. Không nên tạo booking thứ hai chỉ vì người dùng chưa thấy phản hồi.

Atomicity giải quyết một lần thực hiện bị dang dở; idempotency giải quyết một ý định bị thực hiện nhiều lần. Dự án cần cả hai.

## Thời gian và múi giờ

`2026-12-05T12:00:00Z` là 12:00 UTC, tương ứng 19:00 ở Việt Nam. `Z` biểu diễn offset UTC bằng 0. **Múi giờ** như `Asia/Ho_Chi_Minh` chứa quy tắc chuyển đổi địa phương; không nên coi mọi ngày trên thế giới luôn dài đúng 24 giờ vì có nơi đổi giờ mùa hè.

Dự án lưu timestamp bằng `DateTimeOffset`/PostgreSQL `timestamptz`. PostgreSQL `timestamptz` lưu thời điểm, không giữ nguyên tên múi giờ người dùng nhập. UI quyết định cách trình bày thời điểm đó.

Một request “ngày 05/12 ở Việt Nam” cần chuyển hai mốc đầu/cuối ngày sang UTC trước khi tìm slot. Không thể lấy chuỗi ngày rồi gắn `Z` tùy ý, vì sẽ tìm lệch khoảng thời gian.
