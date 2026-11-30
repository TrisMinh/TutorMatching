# Danh mục API thực tế và cách hiểu dữ liệu

[Mục lục](../../README.md)

Danh mục đối chiếu các `MapGet/MapPost/MapPut/MapDelete` trong endpoint source theo cấu trúc feature tại commit `f5f92e1` ngày 30/11/2026. Các route ghi không có dấu `/` cuối được trình bày theo đường dẫn client đang dùng; một số MapGroup child khai báo `/` trong mã. Ký hiệu `{id}` là tham số, không phải chuỗi cần gửi nguyên.

“Auth” nghĩa cần token hợp lệ; role và owner checks bổ sung được ghi riêng. Các response thành công phổ biến được mô tả, còn lỗi phụ thuộc/validation chi tiết nằm trong chương từng service. `Location` không được xem như một endpoint GET nếu source không map nó.

## Identity — tiền tố `/api/v1`

| Method và route | Quyền | Input chính và kết quả |
|---|---|---|
| POST `/auth/register` | Anonymous, auth limiter | Body email/password/role/fullName; 201 account PendingVerification |
| POST `/auth/verify-email` | Anonymous, auth limiter | Body email/code; 200 message và role nếu đúng |
| POST `/auth/resend-verification` | Anonymous, auth limiter | Body email; 202 hoặc 429 cooldown |
| POST `/auth/login` | Anonymous, auth limiter | Body email/password; 200 token pair; chưa verify 403 |
| POST `/auth/refresh` | Anonymous, auth limiter | Body refreshToken; 200 token pair mới, rotation |
| POST `/auth/revoke` | Anonymous, auth limiter | Body refreshToken; 204, raw token chính là proof của session cần revoke |
| POST `/auth/forgot-password` | Anonymous, auth limiter | Body email; 202 thông điệp chung, có thể 503 mail |
| POST `/auth/reset-password` | Anonymous, auth limiter | Body token/password; 204, thu hồi refresh sessions |
| GET `/users/me` | Auth | Account hiện tại; có kiểm account active |
| GET `/users/me/settings` | Auth | Preferences và version |
| PUT `/users/me/settings` | Auth, field theo role | Body preferences/version; 200 mới hoặc 409 stale |

Register role chỉ Student/Tutor; password 12–128 ký tự. Refresh/revoke không cần access còn hạn vì chính refresh token là thông tin xác thực của thao tác. “AllowAnonymous” ở đây không có nghĩa không cần kiểm raw token.

## Tutor và Subject — tiền tố `/api/v1`

| Method và route | Quyền | Input chính và kết quả |
|---|---|---|
| GET `/subjects` | Anonymous | Danh sách môn active: id/code/name |
| GET `/tutors` | Anonymous | Query subjectId tùy chọn, page/pageSize; items/total |
| GET `/tutors/{id:guid}` | Anonymous | Chi tiết Tutor active; direct lookup chưa áp visibility như search |
| GET `/tutors/me` | Tutor | Hồ sơ của account hiện tại hoặc 404 |
| PUT `/tutors/me` | Tutor | displayName/bio/experienceYears/avatarUrl; upsert |
| PUT `/tutors/me/subjects` | Tutor | Array subjectId/proficiencyLevel; thay toàn bộ, 204 |
| PUT `/tutors/me/availability` | Tutor | Array startAtUtc/endAtUtc; thay toàn bộ, 204 |

`proficiencyLevel` phía client khi lưu dùng số: Beginner 0, Intermediate 1, Advanced 2, Expert 3 theo enum. ID Tutor trả về là profile ID, không dùng thay User ID khi kiểm token.

## Student — tiền tố `/api/v1/students`

| Method và route con | Quyền | Input chính và kết quả |
|---|---|---|
| GET `/me` | Student | Hồ sơ hiện tại, có thể bootstrap từ account |
| PUT `/me` | Student | displayName/educationLevel/learningGoal/timezone/avatarUrl; upsert |
| PUT `/me/interests` | Student | Array subjectId/priority từ 1–5; thay danh sách, 204 |
| GET `/me/saved-tutors` | Student | Array Tutor ID đã lưu |
| PUT `/me/saved-tutors/{tutorId:guid}` | Student | Lưu gia sư sau kiểm tồn tại; 204 |
| DELETE `/me/saved-tutors/{tutorId:guid}` | Student | Bỏ lưu; 204 |

Các route giờ bận thuộc module **BusyTimes**, đều yêu cầu Student và chỉ thao tác dữ liệu của người gọi:

| Route con | Input / kết quả |
|---|---|
| GET `/me/busy-times` | Danh sách lịch bận đã lưu |
| POST `/me/busy-times` | label, startAtUtc, endAtUtc, repeatWeeks; trả 201 |
| PUT `/me/busy-times/{id:guid}` | Cập nhật các trường trên; trả 200 hoặc 404 |
| DELETE `/me/busy-times/{id:guid}` | Xóa lịch thuộc người gọi |
| GET `/me/busy-slots` | fromUtc/toUtc; mở rộng lịch lặp thành các khoảng bận |

EducationLevel hiện có Unspecified −1, Primary 0, LowerSecondary 1, UpperSecondary 2, University 3, Adult 4. Giá trị tên trong DB và giá trị serialize JSON là hai quyết định khác nhau.

## Search ở Gateway

`GET /api/v1/search/available-tutors` yêu cầu **Student**. Query gồm date dạng ngày, timezone, page/pageSize và các bộ lọc subjectId, tutorId, query, sort tùy chọn.

Response có items, page, pageSize, total, generatedAtUtc, partial. Item gồm hồ sơ Tutor và availableSlots. `total` là số Tutor còn slot sau lọc; `partial` hiện false trên đường thành công. Không xem search result là reservation.

## Lịch tổng hợp ở Gateway

`GET /api/v1/schedule/me` yêu cầu Student hoặc Tutor. Có thể bỏ cả fromUtc/toUtc để lấy lịch, hoặc truyền cả hai mốc UTC với khoảng dương tối đa 366 ngày. Gateway lấy khóa học/booking của người gọi, bổ sung tên Tutor và trả các mục có sessions. Xem [hợp đồng chi tiết](../../02-tra-cuu-ky-thuat/nen-tang/personal-schedule-api.md).

## Booking — tiền tố `/api/v1/bookings`

| Method và route con | Quyền | Input chính và kết quả |
|---|---|---|
| POST `/holds` | Student | tutorId/subjectId/startAtUtc; 201 holdId/holdToken/expires/policy |
| DELETE `/holds/{holdId:guid}` | Student + owner/proof | Query holdToken; 204 hoặc 404 |
| POST `/` | Student + owner/proof | holdId/holdToken; 201 mới, 200 replay đúng proof |
| GET `/` | Auth + participant filter | Array booking liên quan account |
| GET `/{bookingId:guid}` | Auth + participant | Booking và metadata Student; 404 nếu không thuộc |
| GET `/{bookingId:guid}/student-profile` | Tutor sở hữu booking | Hồ sơ Student tối thiểu; 404/503 theo nhánh |
| DELETE `/{bookingId:guid}` | Auth + participant/policy | Query reasonCode; 204 nếu hủy hoặc đã hủy hợp lệ |

Booking response có id, studentId, tutorId, subjectId, start/end UTC, status string, confirmed/cancelled timestamps, cancellationNoticeHours và deadline. Không chứa mọi field entity hoặc password/token.

## Course — tiền tố `/api/v1/courses`

| Method và route con | Quyền | Input chính và kết quả |
|---|---|---|
| GET `/` | Anonymous | Danh mục course còn session tương lai, loại Cancelled/hidden |
| GET `/mine` | Student/Tutor | Khóa đang đăng ký hoặc khóa mình dạy |
| GET `/{id}` | Anonymous | Chi tiết course; không áp mọi filter của danh sách |
| PUT `/{id}` | Tutor + owner | title/image/category/description/capacity/sessions; upsert |
| POST `/{id}/enrollments` | Student | Đăng ký account hiện tại; 200 enrolled hoặc 409 |
| DELETE `/{id}/enrollments/me` | Student | Rút trước session đầu; 204 hoặc 409 |
| PUT `/{id}/status` | Tutor + owner/version | status/reason/version; đổi Open/Closed/Cancelled |
| GET `/enrollment-notifications` | Tutor | Notice đăng ký của mình, xét preferences |
| PUT `/enrollment-notifications/{noticeId:guid}/read` | Tutor + recipient | 204 |
| GET `/lifecycle-notifications` | Auth + recipient | Notice hủy/rút course của mình |
| PUT `/lifecycle-notifications/{id:guid}/read` | Auth + recipient | 204 |

Course ID dạng string, cần URL encode khi đưa vào path. Session input có startAtUtc/endAtUtc; không cố định 60 phút như Booking. Cập nhật course có transaction Serializable; đường ghi còn đi qua schedule lock.

## Notification — tiền tố `/api/v1/notifications`

| Method và route con | Quyền | Input chính và kết quả |
|---|---|---|
| GET `/` | Auth + recipient | Query status/type/page/pageSize; paged result, xét InAppNotifications |
| PUT `/{id:guid}/read` | Auth + recipient | 204, sai owner 403 |

PageSize được clamp 1–100. Query status parse Unread/Read; output Status được serialize thành Unread/Read qua JsonStringEnumConverter của ReadStatus.

## Messaging — tiền tố `/api/v1/conversations`

| Method và route con | Quyền | Input chính và kết quả |
|---|---|---|
| POST `/` | Student, messaging limiter | tutorId; tạo hoặc trả conversation cũ |
| GET `/` | Student/Tutor + membership | page/pageSize; danh sách conversations của mình |
| GET `/unread` | Student/Tutor | Tổng unread count của mình |
| GET `/{id:guid}` | Student/Tutor + membership | ConversationRow hoặc 404 |
| GET `/{id:guid}/messages` | Student/Tutor + membership | before hoặc after, tối đa 50 items, hasMore/nextBefore |
| POST `/{id:guid}/messages` | Student/Tutor + membership, limiter | body/clientMessageId; 201 mới, 200 replay, 409 key khác text |
| POST `/{id:guid}/read` | Student/Tutor + membership | messageId đã hiển thị; 204, cursor chỉ tiến |

Message body là text 1–2000 ký tự sau trim, không NUL. MessageRow trả id, conversationId, clientMessageId, body, createdAtUtc, isMine. Không cần client tự gửi SenderUserId.

## API internal — không proxy public qua Gateway

| Method và route đầy đủ | Service | Policy hiện có |
|---|---|---|
| GET `/internal/v1/users/hidden-tutors` | Identity | Service + scope identity.directory |
| GET `/internal/v1/users/{id:guid}/delivery` | Identity | Service + scope identity.directory |
| GET `/internal/v1/tutors/{id:guid}/contact` | Tutor | Service + scope identity.directory |
| GET `/internal/v1/tutors/{id:guid}/availability` | Tutor | Auth; query subjectId/startAtUtc, dùng sub để kiểm course Student |
| GET `/internal/v1/students/by-user/{userId:guid}` | Student | Service + scope student.profile |
| POST `/internal/v1/slots/query` | Scheduling | Auth; body tutorIds/fromUtc/toUtc, tối đa 100 tutor và khoảng tối đa 7 ngày theo nhánh kiểm |
| GET `/internal/v1/reminders/{id:guid}` | Scheduling | Service + scope reminders.read |
| GET `/internal/v1/course-reminders/` | Tutor | Service + scope reminders.read; query from/to, cửa sổ tối đa 2 giờ |
| GET `/internal/v1/course-reminders/{id:guid}` | Tutor | Service + scope reminders.read; query recipient |

“Internal” là tên đường dẫn và cách triển khai, không phải policy bảo mật tự động. Phải đọc policy và kiểm tra chủ sở hữu của từng route; không suy từ tên /internal rằng route đã được bảo vệ đủ.

## Endpoint hạ tầng

Các API có `/`, `/health/live`, `/health/ready` và mapping OpenAPI qua defaults. Gateway public `/health/ready` không đại diện tất cả readiness từng service. OpenAPI được map không có nghĩa có Swagger UI.

## Ví dụ body liên kết đúng ID

```json
{
  "tutorId": "22222222-2222-4222-8222-222222222222",
  "subjectId": "33333333-3333-4333-8333-333333333333",
  "startAtUtc": "2026-12-05T12:00:00Z"
}
```

Đây là cấu trúc POST hold minh họa. Tutor ID phải lấy từ Tutor API, Subject ID từ subject catalog, thời gian phải thuộc availability và chưa xung đột. UUID minh họa không tạo ra dữ liệu hợp lệ nếu gửi nguyên. Server tự lấy Student từ token, không có field studentId trong body này.

Sau 201 hold, bước confirm giữ nguyên `holdId` và raw `holdToken` được trả về. Nếu retry confirm, giữ nguyên hai giá trị đó; tạo một UUID mới sẽ tạo một ý định khác và không còn là replay của operation trước.
