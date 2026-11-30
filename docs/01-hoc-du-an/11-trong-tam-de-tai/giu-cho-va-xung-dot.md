# Hai học viên cùng chọn một giờ: hệ thống xử lý ra sao?

[Đối chiếu đề tài](README.md) · [Trước: tìm giờ trống](tim-gio-trong-va-composition.md) · [Tiếp: nhắc lịch](nhac-lich-va-tac-vu-nen.md)

## Phân biệt các từ trước khi theo dõi request

Một **booking** là buổi học được đặt. Một **hold** là giữ tạm trước khi xác nhận booking. Một **khóa** là cơ chế ngăn các thao tác giành cùng tài nguyên không được phép cùng thành công. Khóa không phải mật khẩu đăng nhập.

Ví dụ quán có một bàn: hỏi thấy bàn trống giống tìm kiếm; giữ bàn trong năm phút giống hold; ghi nhận đặt bàn chính thức giống confirm. Ví dụ chỉ giúp phân biệt ba giai đoạn. Trong code thật, tài nguyên là thời gian của cả gia sư lẫn học viên, nên không thể chỉ kiểm một “chiếc bàn”.

Khi đọc thấy 409, hiểu rằng server đang báo xung đột với trạng thái hiện tại. Khi đọc thấy 503, hiểu rằng lần này server chưa thể phục vụ thao tác, chẳng hạn dependency hoặc khóa phối hợp chưa sẵn sàng. Các mã ấy là HTTP status, không phải mã số của booking.

## 1. Tìm thấy giờ trống khác với sở hữu giờ đó

An và Bình cùng mở danh sách gia sư lúc 10:00. Cả hai đều thấy gia sư Lan rảnh 14:00–15:00. Kết quả tìm kiếm của cả hai có thể đều đúng tại thời điểm đọc. Vấn đề chỉ xuất hiện khi cả hai cùng muốn đặt.

Đây là **race condition**: kết quả phụ thuộc vào thứ tự các thao tác chạy đồng thời. Nếu server chỉ làm “đọc thấy chưa có booking → thêm booking”, hai request có thể cùng đọc trạng thái trống trước khi một bên kịp ghi. Kiểm tra ở giao diện không giải quyết được việc này vì hai trình duyệt không chia sẻ trạng thái tức thời.

TutorMatching chia thao tác thành hai giai đoạn. **Hold** giữ chỗ tạm trong Redis để người dùng có thời gian xác nhận. **Confirm** tạo booking bền vững trong PostgreSQL. Việc tách này tránh biến mọi lần bấm xem giờ thành booking chính thức, nhưng cần thêm quy tắc hết hạn và xác thực chủ sở hữu hold.

## 2. Request giữ chỗ đi qua những kiểm tra nào?

Trong [BookingEndpoints.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs>), `POST /api/v1/bookings/holds` yêu cầu role Student. Handler kiểm mốc UTC, lưới phút 00/30, không có giây lẻ; một slot kéo dài đúng một giờ và phải nằm trong phạm vi đặt trước được hỗ trợ.

Sau đó, các dependency lấy lịch bận cá nhân, hồ sơ học viên và xác minh availability gia sư. Server kiểm booking đã xác nhận và trạng thái tài khoản gia sư trước khi yêu cầu hold store tạo hold. Thấy một ô giờ trên frontend không cho phép bỏ qua những bước này: dữ liệu có thể đã thay đổi hoặc client có thể gửi request tự tạo.

Ở phía trước handler còn có khóa ghi lịch dùng Redis. [ScheduleWriteLock.cs](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ScheduleWriteLock.cs>) áp dụng cho các thao tác không phải GET trên những đường dẫn booking, course và lịch bận được liệt kê trong middleware. Nó dùng khóa chung `tutormatching:schedule-write:v1`, TTL hai phút, và đặt cancellation timeout 45 giây cho xử lý bên trong.

Nếu không lấy được khóa, request có thể nhận 503 kèm hướng dẫn thử lại, trước cả khi đến bước kiểm hold. Vì vậy không nên mô tả rằng mọi cuộc tranh chấp trong dự án đều trả 409. Khóa ghi chung giảm khoảng hở giữa các thao tác đổi lịch ở nhiều service, nhưng cũng tuần tự hóa nhiều request vốn không liên quan; đây là giới hạn về thông lượng của cách triển khai hiện tại.

TTL là **thời gian sống tối đa của khóa nếu không được giải phóng**, không phải chứng minh mọi tác vụ luôn dừng ngay khi cancellation được yêu cầu. Cancellation có tính phối hợp: code/I/O bên trong phải quan sát token. Không nên coi khóa có hạn dùng là một transaction xuyên tất cả service.

## 3. Redis giữ một giờ bằng các ô nửa giờ

[RedisBookingHoldStore.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs>) hiện tạo khóa theo hai mốc bắt đầu:

```csharp
var starts = new[] { start, start.AddMinutes(30) };
```

Với hold 14:00–15:00, nó giữ hai ô 14:00 và 14:30 cho gia sư, cùng hai ô cho học viên. Tổng cộng **bốn khóa chiếm thời gian**, ngoài bản ghi metadata của hold. Metadata lưu thông tin của lần giữ chỗ, chẳng hạn chủ sở hữu, giờ học và thời điểm hết hạn.

| Hold đang có | Yêu cầu mới cùng gia sư | Ô giao nhau | Kết quả ở lớp hold |
|---|---|---|---|
| 14:00–15:00 | 14:00–15:00 | 14:00, 14:30 | Không tạo hold mới |
| 14:00–15:00 | 14:30–15:30 | 14:30 | Không tạo hold mới |
| 14:00–15:00 | 15:00–16:00 | Không có | Không bị hold trước chặn |

Giữ khóa cho cả học viên ngăn cùng một học viên đồng thời giữ hai gia sư ở các giờ giao nhau. Việc chỉ kiểm tutorId sẽ bỏ sót ràng buộc của người học.

Kiểm khóa rồi tạo các khóa được thực hiện bằng Lua trong Redis. **Atomic** nghĩa là thao tác script ấy được thực hiện như một đơn vị đối với các lệnh Redis khác, tránh khoảng hở “hai bên cùng kiểm thấy chưa có rồi cùng tạo”. Nó không biến cả lời gọi HTTP tới Tutor và ghi PostgreSQL thành một giao dịch Redis.

Hold có TTL 300 giây. An đóng trình duyệt mà không xác nhận thì Redis tự hết hạn các khóa của hold; không cần tin rằng trình duyệt luôn gửi được request giải phóng. Thời hạn giữ chỗ này khác TTL của khóa ghi chung hai phút ở middleware.

## 4. Diễn biến khi An và Bình tranh cùng giờ

An gửi yêu cầu trước, vượt các kiểm tra và tạo hold. Khi Bình gửi, Bình có thể bị từ chối tạm ở khóa ghi chung; nếu đến handler sau đó, lớp hold phát hiện ô của gia sư đã bị chiếm và trả conflict. Bình cần làm mới/chọn giờ khác, hoặc thử lại sau khi hold hết hạn.

Đề tài gọi đây là **conflict resolution**. Trong triển khai hiện tại, “giải quyết” nghĩa là phát hiện, bảo vệ dữ liệu và trả kết quả từ chối phù hợp. Hệ thống không tự dời buổi của An, không tự thương lượng với gia sư và không tự tìm một phương án tối ưu cho tất cả học viên.

Điều này khác với thuật toán tìm giờ trống: tìm kiếm giúp giảm những lựa chọn sai trước khi người dùng chọn; hold xử lý cạnh tranh phát sinh sau lúc đọc kết quả.

## 5. Confirm vì sao vẫn phải kiểm lại?

Người dùng có thể xác nhận vài phút sau khi giữ chỗ. Trong khoảng đó, thời gian đã trôi qua, trạng thái availability hoặc lịch bận liên quan có thể thay đổi. Confirm phải kiểm hold/token, quyền người dùng, thời điểm buổi học và các lịch liên quan; không tin chỉ vì trước đó đã có hold.

Hold token là bằng chứng dùng để xác nhận lần giữ chỗ tương ứng. Code lưu hash token thay vì chỉ dựa vào một holdId có thể được truyền trên URL. Khi xử lý request lặp, server cần đối chiếu đúng người và thao tác gốc, không được trả booking của người khác chỉ vì đoán được ID.

**Idempotency** là xử lý việc gửi lại cùng thao tác mà không tạo thêm kết quả nghiệp vụ ngoài ý muốn. Ví dụ An bấm Confirm, server đã commit nhưng response bị mất. Khi client thử lại, nhánh replay trong handler kiểm booking gốc và token để có thể nhận lại kết quả phù hợp, thay vì tạo booking thứ hai. Nó không có nghĩa mọi POST bất kỳ đều an toàn để proxy tự động gửi lại.

## 6. PostgreSQL là lớp bảo vệ booking cuối cùng

Scheduling ghi booking và outbox message trong cùng transaction. **Transaction** là nhóm thay đổi được commit hoặc rollback cùng nhau trong database đó. Nếu ghi booking được nhưng không ghi được outbox, transaction không nên để lại booking mà mất dấu sự kiện cần gửi.

Database còn có exclusion constraints trong [migration ban đầu](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114041557_InitialScheduling.cs>):

```sql
EXCLUDE USING gist (tutor_id WITH =, slot_range WITH &&)
WHERE (status = 'Confirmed');
```

Hiểu từng phần: `tutor_id WITH =` xét cùng gia sư; `slot_range WITH &&` xét hai khoảng giao nhau; kết hợp chúng cấm hai booking Confirmed của cùng gia sư giao nhau. Một constraint tương tự áp dụng cho `student_id`. GiST là loại cấu trúc index PostgreSQL sử dụng để hỗ trợ phép kiểm này.

`slot_range` dùng khoảng `[start, end)`, nên booking kết thúc 15:00 không cấm booking bắt đầu 15:00. Nếu database báo vi phạm exclusion constraint, handler rollback và trả 409.

Ràng buộc này chỉ bảo vệ dữ liệu booking thuộc database Scheduling. Nó không trực tiếp nhìn thấy bảng khóa học ở Tutor hay busy times ở Student. Kiểm tra qua API và khóa phối hợp vẫn có vai trò; không được mô tả PostgreSQL constraint như một ràng buộc tự động xuyên mọi database.

Sau commit, server cố giải phóng hold. Nếu giải phóng Redis lỗi, booking đã commit vẫn tồn tại; cleanup có thể chờ TTL. Không nên báo rằng database tự rollback chỉ vì thao tác dọn Redis sau đó thất bại.

## 7. Ba lớp không thay thế nhau

| Lớp | Bảo vệ điều gì? | Không bảo đảm điều gì? |
|---|---|---|
| Lọc ở Gateway | Chỉ gợi ý giờ phù hợp theo dữ liệu đọc được | Không giữ giờ cho người đang xem |
| Hold và khóa Redis | Hạn chế cạnh tranh và phối hợp thao tác ghi lịch | Không thay thế dữ liệu booking bền vững hoặc transaction xuyên service |
| Constraint và transaction PostgreSQL | Ngăn booking đã xác nhận trùng trong Scheduling; ghi booking/outbox cùng nhau | Không tự kiểm tất cả lịch ở database khác |

Các test liên quan để đọc cùng bài: [RedisBookingHoldStoreIntegrationTests](<../../../tests/Scheduling/TutorMatching.Scheduling.Tests/RedisBookingHoldStoreIntegrationTests.cs>) và [TimeSlotTests](<../../../tests/Scheduling/TutorMatching.Scheduling.Tests/TimeSlotTests.cs>). Bài mô tả source hiện tại; lần biên soạn này không chạy lại các test đó.
