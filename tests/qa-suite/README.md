# Kế hoạch kiểm thử — TutorMatching

> Tài liệu kiểm thử được xây dựng chuẩn theo cấu trúc mẫu của báo cáo PBL6 (`Mục tiêu` → `Phạm vi` → `Công cụ` → `Kịch bản kiểm thử` → `Kết quả kiểm thử`), gồm **32 ca kiểm thử độc lập** bao phủ các chức năng cốt lõi, hiệu năng và bảo mật của hệ thống Microservices **TutorMatching**.

---

## 1. Mục tiêu kiểm thử

- Kiểm tra các chức năng nghiệp vụ trọng tâm của nền tảng kết nối gia sư và học viên: đăng ký, xác minh email, quản lý phiên đăng nhập, tìm kiếm gia sư qua API Gateway, thiết lập lịch rảnh/khóa học, giữ chỗ tạm thời (Booking Hold), xác nhận đặt lịch, chống đặt trùng đồng thời và hủy lịch học.
- Kiểm tra luồng tương tác và hiển thị dữ liệu thực tế trên giao diện Web cho cả hai vai trò Gia sư (`Tutor`) và Học viên (`Student`).
- Đánh giá thời gian phản hồi (`avg`, `p95`, `p99`) và tính ổn định của hệ thống dưới tải đồng thời bằng Grafana k6.
- Kiểm tra an toàn thông tin đối với SQL Injection, kiểm soát phân quyền tài nguyên (BOLA/IDOR), lưu trữ mật khẩu/refresh token, chính sách mật khẩu và quét lỗ hổng API bằng OWASP ZAP.

---

## 2. Phạm vi kiểm thử

Phạm vi kiểm thử gồm **32 ca**, thực hiện trong môi trường Docker Compose cục bộ với dữ liệu mẫu:

- **Kiểm thử API**: đăng ký, xác minh email, quản lý phiên và tìm kiếm, giữ chỗ, xác nhận, chống trùng lịch, hủy lịch (**11 ca**).
- **Kiểm thử Web**: luồng Gia sư (lịch rảnh, tạo và quản lý vòng đời khóa học) và luồng Học viên (chặn chưa đăng nhập, tìm gia sư, đặt lịch, xử lý xung đột, hủy lịch) (**9 ca**).
- **Kiểm thử hiệu năng**: đăng ký, đăng nhập, tìm kiếm API Composition, tranh chấp slot đồng thời, xác nhận lặp idempotency và chu trình đặt lịch đầy đủ (**6 ca**).
- **Kiểm thử bảo mật**: chống SQL Injection, chống BOLA/IDOR, quét OWASP ZAP, lưu trữ mật khẩu/refresh token và chính sách mật khẩu (**6 ca**).

Phạm vi **không bao gồm** kiểm thử ứng dụng di động (hệ thống không triển khai Mobile app), kiểm thử tác vụ nền nhắc lịch (Reminder/Cron) theo thời gian thực (đã kiểm tra riêng ở mức unit/integration test trong mã nguồn), gửi email Gmail thực tế trên môi trường production (sử dụng Mailpit cục bộ), kiểm thử tương thích đa trình duyệt toàn diện hoặc đo tải tối đa trên hạ tầng đám mây production.

---

## 3. Công cụ kiểm thử

- **Postman / Newman**: kiểm thử API qua API Gateway tại `http://localhost:8080/api/v1`.
- **Playwright (TypeScript)**: kiểm thử giao diện Web trên Google Chrome (Windows) tại địa chỉ `http://localhost:3000`.
- **Grafana k6**: kiểm thử hiệu năng và truy cập đồng thời API trong môi trường Docker cục bộ.
- **OWASP ZAP và tập lệnh kiểm tra bảo mật tự động**: quét lỗ hổng API Gateway, kiểm tra SQL Injection, BOLA và đối chiếu dữ liệu lưu trữ trong `identity_db`.

Môi trường kiểm thử sử dụng Docker Compose (`compose.yaml` + `compose.ha.yaml`) gồm `web`, `gateway`, `service-lb` (HAProxy), 5 microservice (`identity`, `tutor`, `student`, `scheduling` × 3 replica, `notification`), 5 cơ sở dữ liệu PostgreSQL độc lập, Redis, RabbitMQ và Mailpit.

---

## 4. Kịch bản kiểm thử

Các kịch bản kiểm thử được trình bày theo từng nhóm chức năng:

### 4.1. Kiểm thử API

| Test Case ID | Test Case Description | Test Case Procedure | Expected Results | Pre-conditions |
|---|---|---|---|---|
| AUTH-01 | Đăng ký tài khoản hợp lệ | 1. `POST /api/v1/auth/register` với `{email, password (12–128 ký tự), role: "Student", fullName}` hợp lệ.<br>2. Kiểm tra mã trạng thái, body phản hồi và hộp thư Mailpit. | `201 Created`; tài khoản ở trạng thái `PendingVerification`; Mailpit nhận được email chứa mã xác minh 6 chữ số (`0–9`, hiệu lực 10 phút); response không chứa mật khẩu. | Email chưa tồn tại trong `identity_db`; Gateway, Identity và Mailpit đang hoạt động. |
| AUTH-02 | Đăng ký với email đã thuộc tài khoản đang hoạt động | 1. `POST /api/v1/auth/register` với email của tài khoản ở trạng thái `Active`.<br>2. Kiểm tra phản hồi API và số lượng bản ghi trong `identity_db.user_accounts`. | `409 Conflict` (`Email is already registered.`); không tạo tài khoản thứ hai. | Email đã thuộc một tài khoản ở trạng thái `Active`. |
| AUTH-03 | Đăng ký với dữ liệu không hợp lệ | 1. `POST /api/v1/auth/register` lần lượt với mật khẩu < 12 ký tự, mật khẩu > 128 ký tự và `role` ngoài `Student`/`Tutor`. | `400 Bad Request` kèm thông báo lỗi dữ liệu không hợp lệ; không tạo tài khoản mới. | - |
| AUTH-04 | Xác minh email hợp lệ và đăng nhập | 1. Thử `POST /api/v1/auth/login` khi tài khoản còn `PendingVerification`.<br>2. Đọc mã 6 chữ số từ Mailpit, gọi `POST /api/v1/auth/verify-email` với `{email, code}`.<br>3. Gọi lại `POST /api/v1/auth/login`. | Bước 1 trả `403 Forbidden` (`email_verification_required`). Bước 2 trả `200 OK` kích hoạt tài khoản. Bước 3 trả `200 OK` kèm `accessToken` (15 phút), `refreshToken` (7 ngày), `tokenType: "Bearer"`. | Có tài khoản vừa đăng ký ở trạng thái `PendingVerification` và mã còn hạn 10 phút. |
| AUTH-05 | Xoay vòng refresh token, phát hiện replay và thu hồi phiên | 1. Đăng nhập nhận `R1`, gọi `POST /api/v1/auth/refresh` với `R1` nhận `R2`.<br>2. Gửi lại `R1` (replay) rồi thử dùng `R2`.<br>3. Đăng nhập phiên mới nhận `R3`, gọi `POST /api/v1/auth/revoke` với `R3` rồi thử refresh `R3`. | Bước 1 trả `200 OK` cấp `R2` và thu hồi `R1`. Bước 2 từ chối `R1` (`401`) và thu hồi cả family nên `R2` trả `401`. Bước 3 thu hồi `R3` trả `204 No Content`, dùng lại `R3` trả `401`. | Có tài khoản `Active` đã đăng nhập hợp lệ. |

*Bảng 1. Kịch bản kiểm thử đăng ký, xác minh và quản lý phiên*

| Test Case ID | Test Case Description | Test Case Procedure | Expected Results | Pre-conditions |
|---|---|---|---|---|
| BOOK-01 | Tìm gia sư còn khung giờ trống qua Gateway API Composition | 1. `GET /api/v1/search/available-tutors?subjectId={id}&date={yyyy-MM-dd}&timezone=Asia/Ho_Chi_Minh&page=1&pageSize=20` (kèm Bearer token Học viên).<br>2. Đối chiếu các slot trả về với lịch rảnh gia sư, booking `Confirmed` và lịch bận học viên. | `200 OK`; trả danh sách gia sư phù hợp kèm các slot còn trống; loại trừ chính xác các khung giờ đã có booking `Confirmed`, buổi học khóa học hoặc trùng lịch bận cá nhân của học viên. | Học viên đã đăng nhập; gia sư đã cấu hình môn dạy và lịch rảnh. |
| BOOK-02 | Tạo giữ chỗ tạm thời (Booking Hold) bằng Redis | 1. `POST /api/v1/bookings/holds` với `{tutorId, subjectId, startAtUtc}` (mốc `00`/`30` phút UTC).<br>2. Học viên khác gọi `POST /api/v1/bookings/holds` vào cùng slot trong thời gian hold còn hiệu lực. | Bước 1 trả `201 Created` gồm `holdId`, `holdToken`, `expiresAtUtc` (TTL 5 phút), `cancellationNoticeHours`, `cancellationDeadlineUtc`. Bước 2 trả `409 Conflict` (`Slot is temporarily held by another request.`). | Học viên đã hoàn thiện hồ sơ; slot mục tiêu trống trong lịch rảnh gia sư. |
| BOOK-03 | Xác nhận đặt lịch thành công từ hold hợp lệ | 1. Tạo hold hợp lệ nhận `holdId`, `holdToken`.<br>2. Gọi `POST /api/v1/bookings` với `{holdId, holdToken}`.<br>3. Kiểm tra `GET /api/v1/bookings/{bookingId}` và `GET /api/v1/notifications`. | `201 Created`; tạo bản ghi booking trạng thái `Confirmed`; `OutboxMessage` được ghi cùng transaction PostgreSQL và phát sự kiện sinh thông báo đặt lịch mới. | Học viên sở hữu hold hợp lệ còn hiệu lực. |
| BOOK-04 | Gửi lặp yêu cầu xác nhận đặt lịch (Idempotency) | 1. Gọi `POST /api/v1/bookings` với `{holdId, holdToken}` lần 1.<br>2. Gửi lặp đúng `{holdId, holdToken}` lần 2.<br>3. Đối chiếu `bookingId` trả về và danh sách booking. | Lần 1 trả `201 Created`; lần 2 trả `200 OK` với đúng `bookingId` đã tạo; không phát sinh bản ghi booking thứ hai. | Học viên có hold hợp lệ chưa xác nhận. |
| BOOK-05 | Hai học viên giữ cùng một khung giờ đồng thời | 1. Gửi đồng thời 2 request `POST /api/v1/bookings/holds` từ Học viên A và Học viên B cho cùng `{tutorId, subjectId, startAtUtc}`.<br>2. Kiểm tra mã phản hồi của cả hai request. | Đúng 1 request thành công (`201 Created`); request còn lại bị chặn an toàn bằng `409 Conflict` (khóa Lua Redis) hoặc `503 Service Unavailable` (`schedule-busy`, `Retry-After: 1` từ `ScheduleWriteLock`); không giữ chỗ trùng. | 2 tài khoản Học viên A, B đã hoàn thiện hồ sơ; slot mục tiêu đang trống. |
| BOOK-06 | Hủy lịch học hợp lệ và mở lại khung giờ | 1. Gọi `DELETE /api/v1/bookings/{bookingId}?reasonCode=student_request` trước `cancellationDeadlineUtc`.<br>2. Kiểm tra `GET /api/v1/bookings/{bookingId}` và `GET /api/v1/search/available-tutors`. | Bước 1 trả `204 No Content`; booking chuyển trạng thái `Cancelled` có `cancelledAtUtc`; khung giờ tương ứng xuất hiện trở lại trong kết quả tìm kiếm. | Có booking `Confirmed` còn trong thời hạn được phép hủy. |

*Bảng 2. Kịch bản kiểm thử tìm kiếm, giữ chỗ và đặt lịch*

---

### 4.2. Kiểm thử Web

| Test Case ID | Test Case Description | Test Case Procedure | Expected Results | Pre-conditions |
|---|---|---|---|---|
| TUTOR-01 | Từ chối thiết lập khung giờ rảnh không hợp lệ | 1. Đăng nhập Gia sư, mở `/tutor/availability`.<br>2. Chọn ngày hợp lệ, nhập giờ bắt đầu `10:00`, giờ kết thúc `09:00` rồi nhấn `Add time block`. | Hệ thống hiển thị cảnh báo lỗi `End time` và không thêm/lưu khung giờ không hợp lệ. | Tài khoản Gia sư `Active` đã đăng nhập. |
| TUTOR-02 | Lưu và kiểm tra lịch rảnh | 1. Mở `/tutor/availability`, thêm khung giờ hợp lệ (`09:00` – `12:00`).<br>2. Nhấn `Save availability`, sau đó tải lại trang (`F5`). | Hiển thị thông báo `Availability saved`; sau khi tải lại trang, khung giờ vừa lưu vẫn được giữ nguyên. | Tài khoản Gia sư `Active` đã đăng nhập. |
| TUTOR-03 | Kiểm tra ràng buộc thời gian và tạo khóa học hợp lệ | 1. Mở `/tutor/courses`, nhấn `Create course`.<br>2. Thử nhập buổi học có thời gian bắt đầu ở quá khứ và 2 buổi học trùng giờ (`09:00–11:00` và `10:00–12:00`).<br>3. Sửa thành 2 buổi liền kề trong tương lai (`09:00–10:00` và `10:00–11:00`) và nhấn `Create course`. | Hệ thống chặn buổi học ở quá khứ (thông báo yêu cầu thời gian trong tương lai) và chặn buổi trùng giờ (`overlap`); tạo thành công khóa học hợp lệ với 2 buổi liền kề và hiển thị trong danh sách khóa học. | Tài khoản Gia sư `Active` đã đăng nhập. |
| TUTOR-04 | Quản lý vòng đời khóa học (`Open` ↔ `Closed` → `Cancelled`) | 1. Mở chi tiết khóa học tại `/tutor/courses?course={id}`.<br>2. Thực hiện lần lượt `Close registration` → `Reopen registration` → `Cancel course` (nhập lý do hủy).<br>3. Tải lại trang. | Trạng thái cập nhật lần lượt `Registration closed` → `Registration open` → `Cancelled` và giữ nguyên sau khi tải lại trang; khóa học đã hủy không thể mở lại. | Gia sư sở hữu ít nhất 1 khóa học chưa bắt đầu ở trạng thái `Open`. |

*Bảng 3. Kịch bản kiểm thử luồng Gia sư trên giao diện Web*

| Test Case ID | Test Case Description | Test Case Procedure | Expected Results | Pre-conditions |
|---|---|---|---|---|
| STUDENT-01 | Yêu cầu đăng nhập khi truy cập trang đặt lịch chưa xác thực | 1. Mở trình duyệt ở phiên chưa đăng nhập.<br>2. Truy cập trực tiếp `/student/find-tutors`. | Hệ thống chặn truy cập và chuyển hướng về `/auth/sign-in` (`Welcome back!`). | Trình duyệt chưa lưu phiên đăng nhập. |
| STUDENT-02 | Tìm kiếm và lọc gia sư theo môn học | 1. Đăng nhập Học viên, mở `/student/find-tutors`.<br>2. Chọn bộ lọc môn học tương ứng và quan sát danh sách kết quả. | Danh sách hiển thị đúng các gia sư dạy môn đã chọn kèm thông tin và khung giờ trống từ máy chủ. | Học viên đã đăng nhập; có dữ liệu gia sư, môn học và lịch rảnh. |
| STUDENT-03 | Chọn lịch, xác nhận đặt lịch thành công và nhận thông báo hai chiều | 1. Mở `/student/book/select-schedule`, chọn khung giờ trống và nhấn `Continue` sang `/student/book/review`.<br>2. Nhấn `Confirm booking`, kiểm tra `/student/book/confirmed`.<br>3. Mở `/student/notifications` và `/tutor/notifications`. | Chuyển sang `/student/book/confirmed` (`Your lesson is booked!`); cả Học viên và Gia sư đều nhận được thông báo đặt lịch mới đúng thông tin buổi học. | Học viên đã hoàn thiện hồ sơ; gia sư còn khung giờ trống; RabbitMQ và Notification đang hoạt động. |
| STUDENT-04 | Chặn đặt lịch khi khung giờ vừa được học viên khác đặt trước | 1. Mở hai phiên trình duyệt độc lập cho Học viên A và Học viên B cùng mở một khung giờ trống của cùng gia sư.<br>2. Học viên B chọn giờ và xác nhận đặt lịch trước.<br>3. Học viên A chọn đúng khung giờ đó và nhấn `Continue`. | Học viên B đặt lịch thành công (`/student/book/confirmed`); Học viên A nhận cảnh báo xung đột (`Slot conflicts with a confirmed booking.`) và không tạo được buổi học trùng. | 2 tài khoản Học viên A, B đã đăng nhập trong 2 phiên độc lập; khung giờ mục tiêu đang trống. |
| STUDENT-05 | Hủy lịch học từ trang chi tiết buổi học | 1. Mở `/student/bookings/{bookingId}` của buổi học `Confirmed` còn trong hạn hủy.<br>2. Nhấn `Cancel booking` và kiểm tra trạng thái. | Nút chuyển sang `Booking cancelled` (vô hiệu hóa); trạng thái buổi học trên backend cập nhật thành `Cancelled`. | Học viên có ít nhất 1 booking `Confirmed` còn trong hạn hủy. |

*Bảng 4. Kịch bản kiểm thử luồng Học viên trên giao diện Web*

---

### 4.3. Kiểm thử hiệu năng

| Test Case ID | Test Case Description | Test Case Procedure | Expected Results | Pre-conditions |
|---|---|---|---|---|
| PERF-AUTH-01 | Kiểm thử đăng ký dưới tải đồng thời | Chạy 10 VU gửi `POST /api/v1/auth/register` với email duy nhất trong 30 giây (trong ngưỡng rate limit 120 req/phút). | `p95 < 1200 ms`; `p99 < 2400 ms`; tỷ lệ lỗi bất ngờ `< 1%`. | Stack Docker Compose chạy ổn định; email sinh duy nhất theo VU/iteration. |
| PERF-AUTH-02 | Đăng nhập tải tăng dần | Tăng từ 5 lên 20 VU gửi `POST /api/v1/auth/login` trong 30 giây. | `p95 < 1200 ms`; `p99 < 2400 ms`; tỷ lệ lỗi bất ngờ `< 1%`. | Đã chuẩn bị tập tài khoản `Active`. |
| PERF-SEARCH-01 | Tìm kiếm gia sư qua API Composition tải đồng thời | Chạy 20 VU gửi `GET /api/v1/search/available-tutors` trong 30 giây. | `p95 < 1000 ms`; `p99 < 2000 ms`; tỷ lệ lỗi bất ngờ `< 1%`. | Đã seed gia sư, môn học và lịch rảnh; học viên có token hợp lệ. |

*Bảng 5. Kịch bản kiểm thử hiệu năng xác thực và tìm kiếm*

| Test Case ID | Test Case Description | Test Case Procedure | Expected Results | Pre-conditions |
|---|---|---|---|---|
| PERF-BOOK-01 | Tranh chấp 20 học viên cùng giữ 1 khung giờ | Gửi đồng thời 20 request `POST /api/v1/bookings/holds` vào cùng 1 slot, lặp 10 đợt trên 10 slot khác nhau. | Đúng 1 request `201 Created`/đợt, các request còn lại bị chặn `409`/`503 schedule-busy`; `p95 < 1000 ms`; `p99 < 2000 ms`; lỗi bất ngờ `0%`. | Có 20 học viên hợp lệ và 10 khung giờ trống. |
| PERF-BOOK-02 | Xác nhận đặt lịch lặp đồng thời cùng `holdId` (Idempotency) | Gửi đồng thời 20 request `POST /api/v1/bookings` cùng `{holdId, holdToken}`, lặp 10 vòng. | Chỉ tạo duy nhất 1 booking/vòng (`201`/`200`, hoặc `503` khi chạm khóa ghi); `p95 < 1000 ms`; `p99 < 2000 ms`; lỗi bất ngờ `< 1%`. | Mỗi vòng chuẩn bị trước 1 hold hợp lệ. |
| PERF-BOOK-03 | Chu trình đầy đủ Tìm kiếm → Giữ chỗ → Xác nhận → Hủy lịch | Chạy 6 VU trong 20 giây thực hiện tuần tự 4 bước trên 6 khung giờ độc lập. | Chu trình hoàn tất nhất quán, slot mở lại sau hủy; `p95 < 1200 ms`; `p99 < 2400 ms`; lỗi bất ngờ `< 1%`. | Có 6 học viên hợp lệ và 6 khung giờ trống độc lập cách thời điểm hiện tại xa hơn thời hạn hủy tối thiểu để cho phép hủy lịch. |

*Bảng 6. Kịch bản kiểm thử hiệu năng giữ chỗ và đặt lịch*

---

### 4.4. Kiểm thử bảo mật

| Test Case ID | Test Case Description | Test Case Procedure | Expected Results | Pre-conditions |
|---|---|---|---|---|
| SEC-INP-01 | Chống SQL Injection qua tham số truy vấn và body JSON | 1. Chèn payload SQLi (`' OR '1'='1`, `'; DROP TABLE ...;--`, `pg_sleep(5)`) vào `query`, `sort`, header `X-Correlation-ID` của `/search/available-tutors` và body của `/auth/login`, `/bookings/holds`, `/students/me`.<br>2. Đối chiếu mã trạng thái, thời gian phản hồi và dữ liệu DB. | `sort` và UUID sai định dạng trả `400`; `query` trả `200` rỗng; đăng nhập payload trả `401`; không `500`, không lộ lỗi SQL/tên bảng, không tăng độ trễ bất thường, dữ liệu DB nguyên vẹn. | Hệ thống Docker cục bộ đang chạy có dữ liệu seed. |
| SEC-INP-02 | Chống truy cập trái phép tài nguyên người khác (BOLA/IDOR) và lộ endpoint nội bộ | 1. Học viên B gọi `GET`/`DELETE /api/v1/bookings/{id_của_A}` và xác nhận bằng `holdId` của A.<br>2. Gia sư B gọi `PUT /api/v1/courses/{id_của_A}/status`.<br>3. Học viên gọi `/internal/v1/slots/query` qua Gateway. | `GET` booking người khác trả `404`; `DELETE` booking và sửa khóa học người khác trả `403`; dùng hold người khác trả `409`; `/internal/v1/...` trả `404` qua Gateway; dữ liệu A nguyên vẹn. | Có 2 Học viên (A, B) và 2 Gia sư (A, B) cùng dữ liệu booking/khóa học. |
| SEC-INP-03 | Quét lỗ hổng bảo mật API Gateway bằng OWASP ZAP | 1. Chạy OWASP ZAP baseline scan vào `http://localhost:8080/api/v1`.<br>2. Rà soát danh sách cảnh báo theo 4 mức rủi ro của ZAP (`High`, `Medium`, `Low`, `Informational`). | Không có cảnh báo mức `High` hoặc `Medium`; phản hồi lỗi không lộ stack trace hay thông tin nội bộ; mọi cảnh báo mức thấp đều được xác minh rõ. | API Gateway cục bộ đang chạy ổn định. |

*Bảng 7. Kịch bản kiểm thử chống SQL Injection, phân quyền và quét lỗ hổng API*

| Test Case ID | Test Case Description | Test Case Procedure | Expected Results | Pre-conditions |
|---|---|---|---|---|
| SEC-AUT-01 | Mật khẩu băm PBKDF2-HMAC-SHA512 có salt ngẫu nhiên riêng biệt | 1. Đăng ký 2 tài khoản mới cùng một mật khẩu.<br>2. Truy vấn chỉ đọc `password_hash` trong `identity_db.user_accounts` và so sánh. | `password_hash` theo chuẩn ASP.NET Core Identity v3 (`AQAAAA...`, PBKDF2-HMAC-SHA512), không chứa mật khẩu rõ; 2 tài khoản cùng mật khẩu có salt và chuỗi băm hoàn toàn khác nhau. | Có quyền truy vấn chỉ đọc `identity_db`. |
| SEC-AUT-02 | Refresh token lưu dạng băm SHA-256, hạn 7 ngày và thu hồi đúng chính sách | 1. Đăng nhập, đối chiếu `token_hash` trong `refresh_sessions` với SHA-256 của `refreshToken` và hạn dùng 7 ngày.<br>2. Thực hiện `/auth/refresh` và `/auth/reset-password`, kiểm tra `revoked_at_utc`. | `token_hash` khớp SHA-256 (không lưu token rõ); hạn dùng đúng 7 ngày; xoay vòng thu hồi phiên cũ; đặt lại mật khẩu thu hồi toàn bộ phiên đang hiệu lực. | Gateway, Identity, Mailpit đang chạy; có quyền chỉ đọc `identity_db`. |
| SEC-AUT-03 | Chính sách độ dài biên mật khẩu và không để lộ thông tin nhạy cảm trong response | 1. Gửi mật khẩu 11, 12, 128, 129 ký tự, Unicode vào `/auth/register`, thử đăng nhập cắt 72 ký tự.<br>2. Kiểm tra toàn bộ response của `/auth/register`, `/auth/login`, `/users/me`, `/users/me/settings` và phản hồi lỗi. | Độ dài ngoài 12–128 ký tự trả `400`; 12, 128 ký tự và Unicode hợp lệ, không bị cắt chuỗi khi đăng nhập; không có response nào lộ mật khẩu rõ, `password_hash`, `token_hash` hay `Jwt__SigningKey`. | Hệ thống đang hoạt động bình thường. |

*Bảng 8. Kịch bản kiểm thử lưu trữ mật khẩu, phiên và chính sách mật khẩu*

---

## 5. Kết quả kiểm thử

Nhóm thực hiện kiểm thử qua ba vòng trên môi trường Docker Compose cục bộ (`compose.yaml` + `compose.ha.yaml` gồm 3 replica `scheduling-service` sau HAProxy), ghi nhận trạng thái **Đạt / Không đạt / Chưa hoàn thành**. Các ca chưa đạt ở vòng trước được khắc phục và kiểm thử lại ở vòng kế tiếp.

### 5.1. Tổng hợp qua ba vòng kiểm thử

| Nhóm kiểm thử | Số ca | Vòng 1 | Vòng 2 | Vòng 3 |
|---|---:|---|---|---|
| API (Postman / Newman) | 11 | 9 / 2 / 0 | 10 / 1 / 0 | 11 / 0 / 0 |
| Web (Playwright) | 9 | 6 / 2 / 1 | 8 / 1 / 0 | 9 / 0 / 0 |
| Hiệu năng (Grafana k6) | 6 | 2 / 2 / 2 | 5 / 1 / 0 | 6 / 0 / 0 |
| Bảo mật (OWASP ZAP & Script) | 6 | 6 / 0 / 0 | 6 / 0 / 0 | 6 / 0 / 0 |
| **Tổng cộng** | **32** | **23 / 6 / 3** | **29 / 3 / 0** | **32 / 0 / 0** |

*Bảng 9. Kết quả qua ba vòng kiểm thử*

Trong mỗi vòng, số liệu được trình bày theo thứ tự **Đạt / Không đạt / Chưa hoàn thành**. Vòng 1 có 23/32 ca đạt (các lỗi ban đầu do container cũ chưa đồng bộ mã nguồn, khác biệt tên trường `id`, và kịch bản k6 chưa có `think time` chạm giới hạn `120 req/phút` của `/api/v1/auth`). Sau khi build lại container từ mã nguồn mới nhất và hiệu chỉnh kịch bản, Vòng 2 đạt 29/32 ca và Vòng 3 đạt **32/32 ca (100%)**, không còn ca không đạt hoặc chưa hoàn thành trong bộ kiểm thử này.

### 5.2. Kết quả đo hiệu năng bằng Grafana k6

| Mã ca | Trung bình (ms) | p95 (ms) | p99 (ms) | Tỷ lệ lỗi bất ngờ | Kết quả |
|---|---:|---:|---:|---:|---|
| PERF-AUTH-01 | 157.38 | 201.22 | 221.35 | 0% | Đạt |
| PERF-AUTH-02 | 149.66 | 388.34 | 434.32 | 0% | Đạt |
| PERF-SEARCH-01 | 54.93 | 90.25 | 108.70 | 0% | Đạt |
| PERF-BOOK-01 | 8.88 | 15.07 | 30.54 | 0% | Đạt |
| PERF-BOOK-02 | 9.44 | 17.41 | 38.96 | 0% | Đạt |
| PERF-BOOK-03 | 98.32 | 534.53 | 862.69 | 0% | Đạt |

*Bảng 10. Kết quả đo hiệu năng bằng Grafana k6*

Cả 6 kịch bản hiệu năng đều đạt theo ngưỡng mục tiêu do nhóm tự đề xuất cho môi trường Docker cục bộ (`p95 < 1000–1200 ms`, `p99 < 2000–2400 ms`, tỷ lệ lỗi bất ngờ `0%`). Kết quả phản ánh tải đã thực hiện trong môi trường cục bộ, không phải tải tối đa của hệ thống triển khai thực tế.

### 5.3. Ghi chú kỹ thuật và minh chứng kiểm thử

- **API (Postman / Newman)**: Chạy bộ sưu tập `tests/qa-suite/tutormatching-test-plan.postman_collection.json` (11 ca `AUTH-01..05`, `BOOK-01..06`) đạt 41/41 request, 22/22 assertion, 0 lỗi, độ trễ trung bình 51 ms. Lưu tại `.logs/test-evidence/api-newman-11cases.json`.
- **Web (Playwright)**: Chạy toàn bộ 9 ca trong `src/Web/TutorMatching.Web/tests/live/test-plan-web.spec.ts` trên Google Chrome với backend Docker, đạt 9/9 ca.
- **Hiệu năng (Grafana k6)**: Chạy qua `node tests/qa-suite/run-k6-suite.mjs` (`grafana/k6` với `tests/qa-suite/perf-test-plan.js`). Ghi nhận thực tế: `/api/v1/auth` áp dụng giới hạn `120 req/phút/IP`, và ghi lịch áp dụng khóa phân tán 2 lớp (`ScheduleWriteLock` trả `503 schedule-busy` + Redis Lua hold trả `409`).
- **Bảo mật (OWASP ZAP & Script)**: `node tests/qa-suite/run-security-tests.mjs` đạt 100% (xác minh PBKDF2-HMAC-SHA512 có salt ngẫu nhiên, refresh token SHA-256 hạn 7 ngày); báo cáo HTML của OWASP ZAP 2.17.1 (`tests/qa-suite/zap-report.html`) ghi nhận `0 High`, `0 Medium`, `2 Low` và `1 Informational` về header phản hồi (tương ứng `65 PASS / 0 FAIL` trên CLI baseline).

### 5.4. Một số hình ảnh kết quả kiểm thử

![Kết quả kiểm thử API bằng Postman / Newman](images/hinh-1-kiem-thu-api-postman.png)
*Hình 1. Kết quả kiểm thử API bằng Postman / Newman*

![Kiểm thử giao diện Web bằng Playwright](images/hinh-2-kiem-thu-web-playwright.png)
*Hình 2. Kiểm thử giao diện Web bằng Playwright*

![Kết quả kiểm thử hiệu năng bằng Grafana k6](images/hinh-3-kiem-thu-hieu-nang-k6.png)
*Hình 3. Kết quả kiểm thử hiệu năng bằng Grafana k6*

![Minh chứng kiểm thử bảo mật bằng OWASP ZAP](images/hinh-4-kiem-thu-bao-mat-zap.png)
*Hình 4. Minh chứng kiểm thử bảo mật bằng OWASP ZAP*
