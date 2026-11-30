# Redis, Lua, TTL và chống trùng khi nhiều request chạy cùng lúc

[Mục lục](../../README.md)

**Đối chiếu đề tài, cập nhật 29/11/2026:** [Giải thích bằng tình huống và mã nguồn hiện tại](../11-trong-tam-de-tai/giu-cho-va-xung-dot.md). Phần này làm rõ thuật toán và giới hạn; các trích đoạn cũ bên dưới có thể phản ánh phiên bản trước khi sửa lỗi.

<!-- project-walkthrough:start -->
## Hai học viên cùng bấm Continue: Redis quyết định bằng những khóa nào?

Giả sử Lan chọn gia sư T lúc 19:00, Minh chọn cùng gia sư lúc 19:30. Cả hai có thể đã thấy giờ trống khi tìm kiếm. Đến bước giữ chỗ, `TryCreateAsync` dựng các khóa như sau:

**Code thật:** [RedisBookingHoldStore.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs>)

```csharp
private static string[] BuildLockKeys(Guid tutorId, Guid studentId, DateTimeOffset start)
{
    var starts = new[] { start, start.AddMinutes(30) };
    return starts.Select(value => $"booking:lock:tutor:{tutorId:N}:{value.ToUnixTimeSeconds()}")
        .Concat(starts.Select(value => $"booking:lock:student:{studentId:N}:{value.ToUnixTimeSeconds()}"))
        .ToArray();
}
```

Với Lan, hai mốc là 19:00 và 19:30; mỗi mốc có khóa gia sư và khóa học viên, tổng bốn khóa. Giờ trong key được đổi thành Unix seconds. Với Minh bắt đầu lúc 19:30, hai mốc là 19:30 và 20:00. Hai yêu cầu dùng chung khóa gia sư ở 19:30 nên chỉ một hold được tạo. Khóa học viên còn ngăn một người giữ hai gia sư trong cùng khoảng.

**Ai được trước?** Redis chạy đoạn Lua này thành một thao tác nguyên tử:

**Code thật:** [RedisBookingHoldStore.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs>)

```csharp
private const int HoldSeconds = 300;
private const string CreateScript =
    "for i=1,6 do if redis.call('exists',KEYS[i])==1 then return 0 end end "
    + "for i=1,6 do redis.call('set',KEYS[i],ARGV[1],'PX',ARGV[3]) end "
    + "redis.call('set',KEYS[7],ARGV[2],'PX',ARGV[3]); return 1";
```

Vòng đầu kiểm tra cả bốn khóa: thấy bất kỳ khóa nào tồn tại thì trả 0. Chỉ khi tất cả trống, vòng sau mới ghi bốn khóa và metadata thứ năm, rồi trả 1. Nguyên tử ở đây có nghĩa request khác không chen vào giữa phần kiểm tra và ghi của script. Nếu tách thành nhiều lệnh riêng, cả Lan và Minh có thể cùng đọc “chưa có” trước khi ghi.

`HoldSeconds = 300` là 5 phút. `PX` nhận thời gian sống theo mili giây; lời gọi script truyền `HoldSeconds * 1000`. Hết hạn thì chỗ tạm tự được thả dù người dùng đóng tab. Đồng hồ trên giao diện chỉ diễn đạt hạn này; đồng hồ không phải cơ chế bảo vệ ở server.

**Biên liền kề:** hold 19:00–20:00 chiếm mốc 19:00 và 19:30; hold 20:00–21:00 chiếm 20:00 và 20:30. Hai tập không giao nhau, nên ca sau được phép giữ. Không chiếm mốc trước giờ bắt đầu như phiên bản cũ.

Còn [ScheduleWriteLock.cs](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ScheduleWriteLock.cs>) là khóa chung cho thao tác ghi booking/course, khác bốn khóa giữ chỗ trên. Khóa chung sắp thứ tự các lần ghi giữa service; khóa hold giữ quyền tạm cho người dùng; constraint PostgreSQL bảo vệ booking đã xác nhận. Ba cơ chế phục vụ ba thời điểm, không thể thay tên lẫn nhau.
<!-- project-walkthrough:end -->

## Race condition bằng ví dụ đơn giản

Hai người cùng đọc “chỗ đang trống” trước khi ai ghi “đã giữ”. Nếu đọc và ghi là hai thao tác tách rời, cả hai có thể nhận thành công. Lỗi chỉ xuất hiện khi thời điểm xen kẽ phù hợp nên test tuần tự dễ bỏ sót.

Race condition là khi kết quả phụ thuộc vào sự xen kẽ thực thi. Thêm `await` không ngăn race giữa hai request hoặc hai replica; mỗi request vẫn có thể xen kẽ với request khác.

## Redis key và TTL

Redis lưu giá trị theo key. Metadata của hold có dạng `booking:hold:{holdId}`. Những key khóa dùng Tutor/Student và thời điểm Unix để các request liên quan cùng nhìn vào một vị trí.

**TTL — Time To Live** là thời gian còn hiệu lực. Hold dùng 300 giây. Redis tự làm key hết hạn, giúp trường hợp người dùng đóng tab không giữ chỗ mãi.

TTL không phải timer React. Giao diện có thể đếm ngược để người dùng biết, nhưng thời hạn có tác dụng ở server/Redis. Sửa đồng hồ trình duyệt không được biến hold cũ thành hợp lệ.

## Vì sao dùng Lua?

Lua script tạo hold kiểm tất cả key khóa có tồn tại không; nếu có một key thì trả thất bại. Nếu không có, nó đặt sáu key khóa và một key metadata cùng TTL.

Redis thực thi script như một thao tác nguyên tử trên instance: không có request khác chèn vào giữa đoạn “kiểm các key” và “ghi các key”. Cách này giải quyết race mà chuỗi lệnh GET rồi SET riêng biệt không giải quyết.

Atomic trong Redis không có nghĩa atomic cùng PostgreSQL. Sau script vẫn còn request HTTP, database transaction và bước cleanup; chúng là các ranh giới khác nhau.

## Bốn khóa thời gian trong code hiện tại

Mỗi buổi 60 phút chiếm hai ô 30 phút. Với start là 19:00, kho giữ chỗ tạo hai khóa Tutor ở 19:00/19:30 và hai khóa Student ở cùng mốc. Lua kiểm tra cả bốn khóa trước khi ghi. Ngoài bốn khóa thời gian còn có key chứa metadata hold; đừng nhầm số khóa tranh chỗ với tổng số key được truyền vào script.

19:30–20:30 trùng một ô với 19:00–20:00 nên bị chặn. 20:00–21:00 không trùng ô nào nên được phép. Cách chia ô này phù hợp quy tắc khoảng nửa mở `[start,end)` dùng ở PostgreSQL.

## Release và token của chủ khóa

Khi release, script chỉ xóa các key khóa nếu giá trị còn đúng Hold ID. Điều này tránh trường hợp khóa cũ hết TTL, người mới tạo khóa, rồi request cũ đến trễ xóa nhầm khóa của người mới.

Khóa toàn cục cũng dùng token ngẫu nhiên và Lua compare-and-delete để giải phóng. Nguyên tắc “chỉ chủ khóa xóa khóa của mình” được giải thích trong [tài liệu Redis về distributed locks](https://redis.io/docs/latest/develop/clients/patterns/distributed-locks/).

## Khóa ghi toàn cục là một cơ chế khác với hold

`ScheduleWriteLock` dùng key `tutormatching:schedule-write:v1`. Nó áp dụng cho request không phải GET ở `/api/v1/courses` và `/api/v1/bookings` trong Tutor/Scheduling.

| Hold | Schedule write lock |
|---|---|
| Gắn một lựa chọn của Student | Điều phối nhóm thao tác ghi xuyên Tutor/Scheduling |
| TTL 5 phút | TTL 2 phút |
| Metadata có tutor/student/time/proof | Giá trị là token của chủ khóa |
| Phục vụ luồng UX giữ chỗ | Giảm race giữa course/enrollment và booking |

Khóa chung không chia theo Tutor. Lan đặt lịch với A có thể làm Huy đang sửa khóa của B nhận 503 busy dù hai nghiệp vụ không đụng lịch nhau. Nó đơn giản hóa tính đồng thời nhưng giới hạn thông lượng.

## Timeout 45 giây và TTL 2 phút

Middleware đặt cancellation token 45 giây, trong khi TTL khóa 2 phút. Ý định là request có thời gian bị hủy trước khi lease hết để giảm nguy cơ hai chủ hoạt động cùng lúc.

Nhưng cancellation là hợp tác: thư viện hoặc đoạn code không quan sát token có thể vẫn chạy. Code chưa có fencing token hoặc tự gia hạn lease. **Fencing token** là số thứ tự tăng dần để nơi ghi cuối từ chối chủ khóa cũ; chưa có nó thì không nên tuyên bố khóa Redis bảo đảm tuyệt đối mọi race khi process treo/network partition.

## Ba lớp bảo vệ và phạm vi từng lớp

1. Kiểm nghiệp vụ trước: trả lý do dễ hiểu, kiểm Tutor/Student/course.
2. Redis: giữ tạm và điều phối request ở nhiều tiến trình.
3. PostgreSQL: cưỡng chế booking–booking không overlap trong dữ liệu bền vững.

Constraint bookings không cưỡng chế trực tiếp booking–course vì course nằm ở database khác. Phần xuyên service phụ thuộc API checks và khóa chung. Nếu một đường ghi bỏ qua khóa hoặc lease mất an toàn, database constraint một phía không đủ chứng minh toàn bộ lịch luôn đúng.

## Redis hỏng thì sao?

Các thao tác ghi đi qua middleware fail closed: trả 503 thay vì cứ ghi khi không có khóa. **Fail closed** nghĩa là thiếu điều kiện an toàn thì từ chối thao tác. Booking đã commit vẫn nằm trong PostgreSQL.

Compose bật Redis AOF, tức ghi log thao tác xuống storage để hỗ trợ phục hồi. AOF không nâng Redis thành nguồn chân lý của booking và không tạo Redis cluster/failover. Stack hiện chỉ có một Redis.

## Availability không được khóa như course

Thay availability đi qua `/api/v1/tutors/me/availability`, nên không nằm trong tiền tố khóa chung. Confirm có đọc lại availability, nhưng vẫn có khoảng thời gian giữa đọc và commit. Vì vậy tài liệu tách rõ “có bước kiểm lại” với “đã loại bỏ mọi race của availability”.
