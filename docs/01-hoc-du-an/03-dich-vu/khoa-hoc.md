# Khóa học: course, session, enrollment và vòng đời

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Nút đăng ký khóa học thực sự thay đổi gì?

Màn hình chi tiết khóa học gọi:

**Code thật:** [StudentRoutes.tsx — dòng 386](<../../../src/Web/TutorMatching.Web/src/features/student/StudentRoutes.tsx>)

```tsx
async function enroll(){setMessage('');setSubmitting(true);try{await gatewayClient.enrollCourse(courseId!);setMessage('You are enrolled');await Promise.all([reload(),reloadMine()]);}catch(reason){setMessage(reason instanceof Error?reason.message:'Unable to enroll');}finally{setSubmitting(false);}}
```

Dòng dài này thực hiện: xóa thông báo cũ → bật trạng thái gửi → enroll → báo thành công → tải lại chi tiết và danh sách của tôi → luôn tắt trạng thái gửi. `Promise.all` chờ hai nguồn giao diện cập nhật. Client gọi route:

**Code thật:** [GatewayClient.ts — dòng 231](<../../../src/Web/TutorMatching.Web/src/api/GatewayClient.ts>)

```typescript
enrollCourse(id:string) { return this.request<{enrolled:boolean}>(`/api/v1/courses/${encodeURIComponent(id)}/enrollments`,{method:'POST'}); }
```

Endpoint ở Courses/Api gọi [EnrollInCourse.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/EnrollInCourse.cs) để thực hiện đăng ký. Đăng ký tạo enrollment giữa học viên và khóa có sẵn các session; không tạo Redis hold cho từng buổi.

Ví dụ khóa Toán còn 1 chỗ, học thứ Ba và thứ Năm: học viên nhận cả lịch khóa. Server kiểm tra Open, sức chứa, thời gian bắt đầu, xung đột với khóa khác và booking đã xác nhận. Kiểm tra buổi đầu mà bỏ buổi thứ hai là chưa đủ. Transaction Serializable giúp phát hiện thay đổi đồng thời không thể xem như xử lý tuần tự; không bảo đảm mọi yêu cầu cạnh tranh đều thành công.

Rút khỏi khóa đánh dấu enrollment đã rút và giữ lịch sử. Đổi lịch khóa đã có lịch sử đăng ký bị hạn chế để tránh âm thầm đổi lịch học viên. Thông báo enrollment được lưu ở database Tutor, khác luồng booking qua outbox/RabbitMQ. Cùng hiện trong hộp thông báo không có nghĩa cùng được tạo bởi một pipeline.
<!-- project-walkthrough:end -->

## Một khóa học là ba lớp dữ liệu

**Course** chứa tên khóa, Tutor, mô tả, hình ảnh, category, capacity, status và version. ID course là string. **CourseSession** là một buổi cụ thể có ID Guid, start/end và Course ID. **CourseEnrollment** là quan hệ một Student đã đăng ký course, gồm thời gian đăng ký và thời gian rút nếu có.

Ví dụ “Toán nền tảng” có capacity 10, ba session ở ba ngày khác nhau. Lan đăng ký một enrollment và chiếm chỗ trong cả ba session. Đây không phải tạo ba booking 1–1 trong Scheduling DB.

Các bảng này thuộc Tutor DB. Quy tắc xung đột giữa course với booking phải qua API và phối hợp khóa; exclusion constraint ở bảng bookings không tự biết các session ở database khác.

## Tạo hoặc sửa khóa

`PUT /api/v1/courses/{id}` yêu cầu Tutor. Endpoint gọi [SaveCourse.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/SaveCourse.cs). Use case kiểm input, mở transaction Serializable, lấy hồ sơ Tutor từ User ID và kiểm chủ sở hữu nếu course đã tồn tại.

Nó kiểm tên, capacity ít nhất 1, có session, mọi end lớn hơn start và các session đầu vào không chồng nhau. Khóa đã hủy hoặc đã có session bắt đầu không được sửa. Capacity mới không được thấp hơn số enrollment còn hiệu lực.

Sau đó kiểm session không trùng course khác đang dạy và không trùng confirmed booking của Tutor qua Scheduling. Nếu khóa từng có enrollment, code hạn chế đổi lịch session; điều kiện này dùng số enrollment trong collection, nên cả lịch sử enrollment đã rút có thể ảnh hưởng việc được reschedule.

## Đăng ký một khóa

`POST /courses/{id}/enrollments` yêu cầu Student. Nếu người đó đã có enrollment active thì trả thành công, không tạo thêm hàng. Nếu chưa có, hệ thống kiểm khóa chưa hủy, đang Open, chưa đầy, có session và chưa bắt đầu.

Tiếp theo, mọi session của khóa được so với các course active mà Student đã đăng ký và confirmed booking của Student. Chỉ cần một buổi xung đột là từ chối cả đăng ký. Không nhận nửa khóa rồi âm thầm bỏ buổi trùng.

Nếu trước đó Student đã rút, code có thể kích hoạt lại enrollment bằng cách xóa `WithdrawnAtUtc`, với điều kiện khóa vẫn hợp lệ. Enrollment notice cho Tutor được tạo/cập nhật trong cùng transaction Tutor DB.

## Capacity và cạnh tranh

Giả sử còn một chỗ, Lan và Huy cùng đăng ký. Chỉ kiểm `count < capacity` ở giao diện không đủ vì cả hai đều có thể thấy còn một chỗ.

Hiện tại ghi course/enrollment và booking được khóa Redis chung. Trong Tutor còn có transaction Serializable và code bắt một số lỗi serialization/unique thành 409. Các lớp này phối hợp giảm race. Serializable chỉ bảo vệ transaction trong Tutor DB, không tự mở rộng sang Scheduling DB.

## Trạng thái khóa

```mermaid
stateDiagram-v2
    Open --> Closed: Tutor đóng đăng ký
    Closed --> Open: Tutor mở lại trước khi bắt đầu
    Open --> Cancelled: Tutor hủy có lý do
    Closed --> Cancelled: Tutor hủy có lý do
```

`Cancelled` là trạng thái cuối trong code lifecycle, không được mở lại. Course đã kết thúc toàn bộ session không được đổi trạng thái. Khóa đã bắt đầu không được đóng/mở đăng ký theo nhánh thông thường; vẫn có nhánh hủy khóa còn buổi tương lai.

Đổi status nhận `version`. Nếu version không trùng hiện tại, server trả 409. Nếu gửi lại đúng status đã có, code trả trạng thái hiện tại sớm; đó là cách làm thao tác lặp không tạo hiệu ứng mới trong trường hợp đó.

## Đóng đăng ký khác hủy khóa

Closed không hủy enrollment, không giải phóng lịch của các buổi đã đăng ký và không có nghĩa “khóa đã xong”. Cancelled được loại khỏi nhiều truy vấn conflict và reminder active check, nên lịch hủy không tiếp tục chiếm thời gian như khóa đang dạy.

Khi hủy, code giữ course/session/enrollment và thêm `CourseLifecycleNotice` cho học sinh đang đăng ký. Việc giữ lịch sử giúp giải thích vì sao một khóa không còn trong danh mục public nhưng vẫn có dấu vết trong dữ liệu.

## Rút đăng ký

`DELETE /courses/{id}/enrollments/me` chỉ tác động người gọi. Trước session đầu, nó đặt `WithdrawnAtUtc`, tăng version course và tạo notice cho Tutor. Nếu đã rút, không có enrollment, hoặc khóa đã hủy thì trả 204 theo nhánh hiện tại.

Khi khóa đã bắt đầu, API trả conflict và yêu cầu liên hệ Tutor. Không có logic hoàn tiền vì dự án chưa triển khai thanh toán.

## Vì sao thông báo khóa nằm trong Tutor DB?

Enrollment notice và lifecycle notice được lưu cùng transaction với thay đổi course. Frontend gọi API Tutor lấy chúng rồi hợp nhất với notification booking từ Notification Service.

Do đó không chính xác nếu nói “mọi thông báo đều đi RabbitMQ và lưu Notification DB”. Booking dùng event/outbox; course notice hiện đi qua các bảng và API Tutor. Reminder course lại được Notification polling từ Tutor. Cùng xuất hiện ở chuông thông báo nhưng ba đường dữ liệu khác nhau.

## Dữ liệu tên/avatar trong notice

Lúc đăng ký, Tutor gọi Student để lấy tên/avatar. Nếu dependency hiển thị này lỗi, code có fallback tên chung, không nhất thiết hủy enrollment. Đây là phân biệt dependency **bắt buộc cho tính đúng lịch** với dependency **bổ sung hiển thị**.

Tên trong notice là ảnh chụp lúc tạo/cập nhật, không phải mọi lần đều JOIN trực tiếp dữ liệu mới nhất. Đây là denormalization có chủ đích để lưu được ngữ cảnh sự kiện.

Nguồn: `Course.cs`, `CourseEndpoints.cs`, `CourseLifecycleEndpoints.cs`, `TutorDbContext.cs`, `GatewayClient.listNotifications()`.
