# Scheduling: giải thích toàn bộ một lần đặt lịch

[Mục lục](../../README.md)

**Đối chiếu đề tài, cập nhật 29/11/2026:** [Giải thích bằng tình huống và mã nguồn hiện tại](../11-trong-tam-de-tai/giu-cho-va-xung-dot.md). Phần này làm rõ thuật toán và giới hạn; các trích đoạn cũ bên dưới có thể phản ánh phiên bản trước khi sửa lỗi.

<!-- project-walkthrough:start -->
## Bấm xác nhận: lúc nào hold trở thành booking?

Với hold 19:00–20:00, Review screen gửi ID và token. Scheduling tìm booking theo `SourceHoldId` trước; nếu có, kiểm tra owner và token rồi trả bản cũ. Nhờ đó server đã lưu nhưng trình duyệt mất response không dẫn tới tạo thêm booking khi gửi lại.

Nếu chưa có, server đọc hold còn hạn trong Redis, kiểm tra lại điều kiện với Tutor rồi ghi:

**Code thật:** [ConfirmAsync.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ConfirmAsync.cs>)

```csharp
await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
dbContext.Bookings.Add(booking);
dbContext.OutboxMessages.Add(OutboxMessage.BookingConfirmed(
    booking,
    correlationId,
    Activity.Current?.Id,
    now));

try
{
    await dbContext.SaveChangesAsync(cancellationToken);
    await transaction.CommitAsync(cancellationToken);
}
catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ExclusionViolation })
{
    await transaction.RollbackAsync(cancellationToken);
    return ApplicationResult.Conflict(new { error = "Slot conflicts with a confirmed booking." });
}
```

`Bookings.Add` chuẩn bị booking, `OutboxMessages.Add` chuẩn bị sự kiện đã xác nhận. Cùng transaction nên commit thì cùng có, rollback thì cùng không có. `SaveChangesAsync` gửi thay đổi xuống PostgreSQL; `CommitAsync` chốt giao dịch. Đây là mốc xác nhận bền vững, không phải lúc đồng hồ giữ chỗ hiện trên giao diện.

Sau commit mới giải phóng hold Redis. Nếu dọn hold lỗi thì booking vẫn tồn tại; hold tự hết hạn theo TTL. Lần confirm lại được nhận ra bằng `SourceHoldId`.

[BookingFlow.tsx — dòng 111](<../../../src/Web/TutorMatching.Web/src/features/student/BookingFlow.tsx>) xóa hold ở trình duyệt và chuyển tới trang xác nhận. sessionStorage giữ trạng thái điều hướng, PostgreSQL giữ booking chính thức. Sửa JSON trong trình duyệt không đổi giờ server đã gắn với hold.

Khi hủy, use case `Bookings/Application/CancelAsync.cs` kiểm tra người tham gia, lý do, thời điểm bắt đầu và hạn hủy của học viên. Chính sách được chụp vào booking khi đặt: gia sư đổi hạn hủy từ 12 sang 24 giờ không tự sửa chính sách của booking cũ. Đây là tác dụng cụ thể của policy snapshot.
<!-- project-walkthrough:end -->

## Ba nơi giữ trạng thái khác nhau

Redis giữ `BookingHold` có thời hạn. PostgreSQL `bookings` giữ lịch chính thức. PostgreSQL `outbox_messages` giữ công việc phát sự kiện sau khi dữ liệu đã được commit.

Không có row Booking với status Held. `BookingStatus` chỉ gồm Confirmed và Cancelled. Nếu hết 5 phút mà chưa confirm, Redis tự hết hạn; không cần một worker đổi Booking từ Held sang Expired.

## Bước 1 — Tạo hold

Student gửi Tutor ID, Subject ID và StartAtUtc. Không gửi Student ID để server tin trực tiếp; server lấy User ID từ `sub`, gọi Student để lấy hồ sơ đúng người đó.

`TimeSlot.Create` kiểm UTC, mốc phút 00/30 và 60 phút. Endpoint kiểm giờ trong tương lai, tối đa 90 ngày. Tutor API kiểm môn, availability và course conflict của gia sư/học sinh. Scheduling còn kiểm confirmed booking overlap theo Tutor hoặc Student trong database của mình.

Sau đó directory Identity cung cấp trạng thái Tutor và cancellation notice. Redis tạo hold bằng Lua. Thành công trả:

```json
{
  "holdId": "11111111-1111-4111-8111-111111111111",
  "holdToken": "opaque-random-token",
  "expiresAtUtc": "2026-12-05T11:05:00Z",
  "cancellationNoticeHours": 12,
  "cancellationDeadlineUtc": "2026-12-05T00:00:00Z"
}
```

Ví dụ này giả định buổi học bắt đầu `2026-12-05T12:00:00Z` và hold được tạo lúc 11:00 UTC; các giá trị minh họa không phải dữ liệu thật. `holdToken` là chuỗi ngẫu nhiên khó đoán, không phải JWT. Server lưu hash token trong hold, client giữ raw token để xác nhận.

## Bước 2 — Xác nhận bằng cùng hold và proof

Student gửi `{holdId, holdToken}`. Handler trước hết tìm booking có `SourceHoldId` đó. Nếu đã có, kiểm người sở hữu và hash proof; đúng thì trả booking cũ. Điều này cho phép khôi phục khi lần trước commit rồi nhưng response mất.

Nếu chưa có booking, server đọc hold Redis và kiểm User ID của Student cùng proof. Hold hết TTL hoặc sai proof thì không được dùng. Sau đó gọi lại Tutor validation, vì giữa lúc hold và confirm có thể xuất hiện thay đổi course/availability.

Mã đọc hold không có nghĩa Redis khóa record đến khi transaction PostgreSQL commit. Quy tắc về đúng thời điểm expiry/future sau khi chờ dependency cần được xem là giới hạn cần kiểm chứng thêm, không thể suy từ chữ “hold hợp lệ”.

## Bước 3 — Ghi booking và outbox cùng nhau

```text
BEGIN transaction
  thêm Booking Confirmed
  thêm OutboxMessage BookingConfirmed
  SaveChanges
COMMIT
```

Nếu PostgreSQL từ chối do exclusion constraint, transaction rollback và API trả 409. Hai hàng không được tồn tại kiểu nửa có nửa không. Đây là ranh giới commit của nghiệp vụ booking.

Sau commit, handler mới giải phóng hold. Nếu Redis cleanup lỗi, code log cảnh báo và để TTL xử lý. Không biến một booking đã commit thành lỗi “đặt lịch thất bại” chỉ vì xóa hold tạm chưa xong.

## Sơ đồ của đường thành công

```mermaid
sequenceDiagram
    participant U as Student
    participant S as Scheduling
    participant T as Tutor
    participant R as Redis
    participant D as Scheduling DB
    U->>S: POST holds
    S->>T: Kiểm môn, availability, course conflict
    T-->>S: Kết quả hợp lệ
    S->>R: Lua tạo hold + TTL
    R-->>S: Tạo thành công
    S-->>U: holdId + holdToken
    U->>S: POST bookings với cùng proof
    S->>R: Đọc và kiểm hold
    S->>T: Kiểm lại availability
    S->>D: Transaction Booking + Outbox
    D-->>S: Commit
    S->>R: Giải phóng hold
    S-->>U: 201 Booking Confirmed
```

Sơ đồ lược bớt Student/Identity lookup và khóa ghi chung; chúng vẫn có trong mã. RabbitMQ không nằm trong transaction HTTP này.

## Khi mạng mất response

Giả sử server đã tạo booking B, nhưng Wi-Fi mất trước khi Lan nhận 201. Lan không biết thành công hay thất bại. Đây là **kết quả không xác định từ phía client**, không phải bằng chứng transaction đã rollback.

Client gửi lại cùng hold/proof. Server thấy SourceHoldId đã tồn tại, kiểm owner/proof và trả B với 200. Redis có thể đã xóa hold, nhưng hash proof đã được giữ trong Booking để vẫn xác minh được. Booking cũ không có hash proof bị từ chối replay theo code hiện tại.

Unique index SourceHoldId bảo vệ một hold không tạo nhiều booking. Tuy nhiên handler confirm bắt riêng exclusion violation; không phải mọi unique/concurrency exception đều đã có nhánh response thân thiện. Khóa ghi chung giảm khả năng gặp race này, không thay thế nhu cầu ánh xạ lỗi đầy đủ.

## Danh sách và chi tiết booking

Danh sách lọc theo `StudentUserId == sub || TutorUserId == sub`. Chi tiết cũng lọc người tham gia trước khi trả. Một số dữ liệu tên/avatar được lấy thêm qua Student/Tutor; khi bổ sung hiển thị lỗi, booking vẫn có thể được đọc mà thiếu tên/avatar.

Đó là graceful degradation: giữ dữ liệu lõi đọc được khi phần trang trí không sẵn sàng. Không áp dụng cùng cách cho kiểm conflict, vì thiếu dữ liệu conflict có thể gây quyết định sai.

## Hủy booking

Người hủy phải là Student hoặc Tutor của booking. Lý do phải có 1–300 ký tự trong use case CancelAsync. Booking đã bắt đầu không được hủy khi còn Confirmed. Student còn phải đáp ứng cancellation deadline đã chụp trong booking.

`Booking.Cancel` trả false nếu đã Cancelled, nên lần hủy lặp không tạo thêm event. Khi thực sự đổi trạng thái, use case CancelAsync thêm BookingCancelled outbox và gọi SaveChanges; EF xử lý các thay đổi cùng lần lưu theo transaction mặc định của database provider.

Schema ban đầu giới hạn `cancellation_reason` 50 ký tự; migration `AddCancellationPolicySnapshot` đã nâng lên 300, phù hợp validation Application và DbContext hiện tại. Đây là ví dụ vì sao phải đọc chuỗi migration đến cuối, không lấy migration đầu tiên làm schema hiện hành.

## Các kết quả lỗi có nghĩa gì?

| Tình huống | Ý nghĩa |
|---|---|
| 409 khi hold | Booking đã chiếm hoặc khóa hold xung đột |
| 409 khi confirm | Hold không hợp lệ/hết hạn, hoặc lịch vừa thay đổi |
| 422 | Hồ sơ/availability không thỏa điều kiện nghiệp vụ theo nhánh |
| 503 schedule-busy | Một thao tác ghi khác đang giữ khóa chung, có Retry-After |
| 503 dependency | Dịch vụ cần thiết không trả kết quả sử dụng được |

409 không nên retry tự động như lỗi mạng. 503 khóa bận có thể thử lại hữu hạn, nhưng tạo hold không nằm trong whitelist tự retry của frontend vì chưa có khóa idempotency riêng cho thao tác đó.

Nguồn: `Bookings/Api/BookingEndpoints.cs`, `Bookings/Application/CreateHoldAsync.cs`, `ConfirmAsync.cs`, `CancelAsync.cs`, `Booking.cs`, `RedisBookingHoldStore.cs`, `SchedulingDbContext.cs`, `OutboxMessage.cs`.
