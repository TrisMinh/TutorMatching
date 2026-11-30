# Kiến trúc tổng thể: chia trách nhiệm và nối các phần lại

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Kiến trúc lộ ra ngay trong handler tạo hold

Bạn thấy các ô Identity, Tutor, Student, Scheduling trên sơ đồ; dưới đây là chỗ các ô đó thực sự hợp tác khi Student bấm Continue. Scheduling lấy account ID từ token rồi gọi hai client:


**Code thật:** [CreateHoldAsync.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/CreateHoldAsync.cs>)

```csharp
var authorization = httpContext.Request.Headers.Authorization.ToString();
var student = await studentClient.GetByUserIdAsync(studentUserId, authorization, cancellationToken);
var tutor = await tutorClient.ValidateAvailabilityAsync(
    request.TutorId,
    request.SubjectId,
    request.StartAtUtc,
    authorization,
    cancellationToken);
```

`studentClient` hỏi Student Service để đổi account ID thành hồ sơ học sinh. `tutorClient` hỏi Tutor Service xem gia sư/môn/giờ có hợp lệ. Hai service được gọi vì Scheduling không sở hữu những dữ liệu đó. Nó không mở TutorDbContext hoặc JOIN Student DB.

Sau các bước kiểm, Scheduling đọc database của chính mình:


**Code thật:** [CreateHoldAsync.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/CreateHoldAsync.cs>)

```csharp
var confirmedOverlap = await dbContext.Bookings.AsNoTracking().AnyAsync(booking =>
    booking.Status == BookingStatus.Confirmed
    && (booking.TutorId == request.TutorId || booking.StudentId == student.Id)
    && booking.StartAtUtc < slot.EndAtUtc
    && slot.StartAtUtc < booking.EndAtUtc,
    cancellationToken);
```

Câu truy vấn này hỏi “đã có booking Confirmed của cùng Tutor **hoặc** Student, giao với khoảng đang chọn chưa?”. Đây là phần Scheduling tự biết vì Bookings thuộc Scheduling DB. Các lời gọi HTTP cung cấp sự thật bên ngoài context; câu EF query cung cấp sự thật trong context.

Nếu Student API lỗi, giữ chỗ có thể thất bại dù DB Scheduling vẫn khỏe. Khi đến bước thông báo, Scheduling lại không gọi SMTP trực tiếp mà lưu outbox. Đó chính là điểm dự án chọn chờ dependency để ra quyết định lịch, nhưng cho notification xử lý sau. Sơ đồ tổng thể dưới đây mô tả những đường gọi vừa nhìn thấy trong code.
<!-- project-walkthrough:end -->

## Microservice là gì trong chính dự án này?

Microservice là một đơn vị ứng dụng có trách nhiệm nghiệp vụ tương đối riêng, chạy như một tiến trình riêng và trao đổi với các đơn vị khác qua giao diện. “Micro” không bắt buộc mỗi service chỉ vài trăm dòng; điều quan trọng là ranh giới trách nhiệm và dữ liệu.

TutorMatching chia thành năm service:

| Service | Câu hỏi nó có quyền trả lời chính thức | Dữ liệu sở hữu |
|---|---|---|
| Identity | Ai đang đăng nhập? Tài khoản có hoạt động không? | Account, refresh session, verification, reset, settings |
| Tutor | Gia sư dạy gì, rảnh lúc nào, khóa nào đang mở? | Tutor profile, subject, availability, course, session, enrollment |
| Student | Học sinh có hồ sơ và nhu cầu gì? | Student profile, interests, saved tutors |
| Scheduling | Booking nào đã được xác nhận, có xung đột không? | Booking, outbox; hold tạm trong Redis |
| Notification | Cần thông báo/nhắc ai, ai thuộc hội thoại nào? | Inbox, notification, reminder, attempts, conversation, message |

Gateway là thành phần kỹ thuật bổ sung, không tính là service nghiệp vụ thứ sáu trong cách đếm này. PostgreSQL, Redis, RabbitMQ là hạ tầng, cũng không phải ba bounded context mới.

## Đường đi tổng quát

```mermaid
flowchart TD
    B[Trình duyệt React] --> N[Nginx hoặc Vite proxy]
    N --> G[YARP Gateway]
    G --> I[Identity]
    G --> T[Tutor]
    G --> S[Student]
    G --> K[Scheduling]
    G --> F[Notification]
    I --> ID[(Identity DB)]
    T --> TD[(Tutor DB)]
    S --> SD[(Student DB)]
    K --> KD[(Scheduling DB)]
    F --> FD[(Notification DB)]
    K --> R[(Redis)]
    T --> R
    K --> Q[RabbitMQ]
    Q --> F
    F --> M[SMTP / Mailpit]
```

Hình lược bớt các lời gọi HTTP nội bộ để không quá rối. Scheduling còn hỏi Student/Tutor/Identity; Notification hỏi Identity và dữ liệu buổi học; Tutor hỏi Scheduling khi cần kiểm booking. Ở cấu hình HA, HAProxy nằm trên các đường điều phối thích hợp; chi tiết ở chương Docker.

## Database per service

Mỗi service có PostgreSQL database, DbContext và migration riêng. Bản Compose còn chạy năm container PostgreSQL riêng. Tutor không đọc thẳng bảng `bookings` của Scheduling, mà gọi API để hỏi.

Lợi ích: Tutor có thể đổi cách lưu hồ sơ mà không buộc Scheduling hiểu bảng mới. Quyền truy cập có thể thu hẹp theo service. Nhóm phát triển có thể làm độc lập hơn.

Đổi lại: không thể dùng một câu SQL JOIN xuyên tất cả dữ liệu. Một màn hình cần tên gia sư và lịch booking phải **ghép dữ liệu qua API** hoặc giữ một bản sao phục vụ đọc. Một transaction trong Scheduling cũng không tự bao trùm Tutor DB.

“Có database riêng” là ranh giới kiến trúc. Cấu hình tài khoản database và mạng của demo chưa đồng nghĩa đã cô lập quyền tối thiểu ở mức production; chương bảo mật giải thích giới hạn đó.

## Đồng bộ khi cần quyết định ngay

Khi tạo hold, Scheduling phải biết Tutor có dạy môn này và rảnh không. Nếu lời gọi thất bại, không nên đoán rằng gia sư rảnh. Hệ thống trả lỗi phụ thuộc hoặc từ chối để tránh lưu quyết định không có căn cứ.

Đây là **coupling khi chạy**: Scheduling phụ thuộc Tutor ở thời điểm thực hiện. Chia microservice không làm biến mất phụ thuộc; nó chuyển phụ thuộc trong bộ nhớ thành giao tiếp qua mạng, kèm timeout và nguy cơ gián đoạn.

## Bất đồng bộ khi không cần chặn booking

Thông báo không cần hoàn tất trong request xác nhận. Scheduling lưu booking và ý định gửi event trong cùng database transaction; worker phát sau. Notification có thể tắt tạm thời, booking vẫn được lưu. Khi hệ thống nhận event hoạt động trở lại, công việc tiếp tục từ dữ liệu bền vững.

Lúc này dữ liệu có **eventual consistency — nhất quán sau một khoảng trễ**: booking xuất hiện trước, notification xuất hiện sau. Đây là hành vi có chủ đích, không nhất thiết là lỗi. Nếu notification không bao giờ xuất hiện thì cần điều tra outbox, queue, consumer hoặc preferences.

## Những gì Gateway nên làm và đang làm

Gateway đưa một cửa vào thống nhất cho frontend: client không phải biết năm hostname nội bộ. YARP chuyển request theo tiền tố route. Endpoint tìm tutor khả dụng ghép dữ liệu Tutor và Scheduling.

Gateway không ghi booking, không mở Tutor DB, không quyết định ràng buộc lịch. Nếu chuyển quy tắc booking lên Gateway, người gọi trực tiếp service nội bộ có thể đi đường khác; các consumer khác cũng phải tái hiện nghiệp vụ.

Gateway đăng ký JWT middleware, nhưng proxy route hiện không có `AuthorizationPolicy` chung trong cấu hình. Service đích vẫn thực thi quyền ở endpoint. Không được suy ra mọi route đã bị Gateway chặn chỉ vì thấy `UseAuthentication`.

## Ranh giới tin cậy

Trình duyệt là phía không đáng tin: input, role lưu trong storage và ID từ URL đều có thể bị sửa. Gateway là biên public. Các API/DB trong mạng Docker giảm bề mặt truy cập nhưng vẫn phải kiểm token và quyền phù hợp.

Token người dùng được truyền qua các lời gọi phục vụ người đó. Worker dùng token role `Service` với scope cụ thể cho một số API nội bộ. Đây là phân biệt “thay mặt người dùng” với “công việc hệ thống”, dù chúng hiện cùng dùng bí mật ký HS256.

## Vì sao không chọn một ứng dụng đơn khối?

Một monolith có thể giải bài toán này với ít vận hành hơn và transaction đơn giản hơn. Dự án dùng microservice để thể hiện phân rã nghiệp vụ, quyền sở hữu dữ liệu, gateway, event và xử lý lỗi phân tán. Cái giá là phải giải quyết network failure, duplicate message, cấu hình nhiều tiến trình và debugging xuyên service.

Không nên đánh giá chất lượng bằng số service. Ở đây khóa Redis chung giúp phối hợp lịch nhưng cũng làm nhiều thao tác ghi phải chờ nhau: đó là một đánh đổi thực tế cần hiểu, không phải điều mà sơ đồ kiến trúc tự giải quyết.

## CQRS, saga và cache: phân biệt với cơ chế hiện tại

**CQRS** là tách mô hình/đường xử lý ghi và đọc theo nhu cầu khác nhau. Có endpoint GET và POST riêng chưa đủ để kết luận dự án đã triển khai CQRS đầy đủ. Composition search là đường đọc tổng hợp; mã chưa có query database chuyên dụng cho toàn bộ tìm kiếm.

**Saga** phối hợp một chuỗi giao dịch ở nhiều service, thường bằng hành động bù khi bước sau thất bại. Ví dụ thanh toán thành công nhưng giữ chỗ thất bại thì hoàn tiền là hành động bù, không phải rollback SQL xuyên hai hệ thống. Dự án chưa có thanh toán hoặc saga orchestrator như vậy. Khóa Redis chung cũng không phải saga.

**Cache** là bản sao dữ liệu để đọc nhanh hơn; nó có thể cũ và cần cách hết hạn/làm mới. Redis ở đây chủ yếu giữ hold và khóa, không thấy tầng cache hồ sơ/search hoàn chỉnh. Hold là trạng thái tạm của nghiệp vụ, không đơn thuần là bản sao một row booking.

**Service discovery** là tìm địa chỉ service đang chạy. Docker DNS đảm nhiệm việc này bằng tên service. Không có Consul registry trong stack hiện tại. HAProxy sử dụng DNS và health check để chọn replica.
