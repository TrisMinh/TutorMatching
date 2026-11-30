# Hiểu hợp đồng API từ request đến response

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Đọc API mà nút xác nhận đang dùng

Review screen truyền `holdId` và `holdToken` cho API client. Đoạn này biến lời gọi TypeScript thành HTTP:

**Code thật:** [GatewayClient.ts — dòng 325](<../../../src/Web/TutorMatching.Web/src/api/GatewayClient.ts>)

```typescript
confirmBooking(input: { holdId: string; holdToken: string }) {
  return this.request<Booking>('/api/v1/bookings', {
    method: 'POST',
    body: JSON.stringify(input),
  });
}
```

`POST` yêu cầu xác nhận; `/api/v1/bookings` là địa chỉ tài nguyên; `JSON.stringify` biến dữ liệu thành chuỗi JSON trong body. `holdId` chọn bản giữ chỗ, `holdToken` chứng minh người gọi nắm bản đó. JWT vẫn cần để xác định tài khoản.

Đầu nhận là [BookingEndpoints.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs>). Lần đầu thành công trả 201 cùng booking; cùng hold đã được xác nhận có thể trả 200 cùng booking cũ sau khi kiểm tra owner và token. Cả hai đều thành công nhưng khác ý nghĩa.

Client còn xử lý trường hợp response không có body:

**Code thật:** [GatewayClient.ts — dòng 387](<../../../src/Web/TutorMatching.Web/src/api/GatewayClient.ts>)

```typescript
if (response.status === 204) return undefined as T;
return await response.json() as T;
```

204 xuất hiện ở thao tác như xóa hoặc đánh dấu đã đọc. Nếu luôn gọi `response.json()`, giao diện có thể báo lỗi đọc JSON dù server đã làm xong. Vì thế hợp đồng API phải bao gồm status và body. 409 thường chỉ xung đột trạng thái, ví dụ chỗ vừa bị người khác lấy; nó không đồng nghĩa người dùng nhập JSON sai. Các bảng API phía dưới cần được đọc gắn với các hành vi này.
<!-- project-walkthrough:end -->

## Hợp đồng API là thỏa thuận cụ thể

Một contract cần nói rõ method, đường dẫn, input, quyền, output, lỗi và tác động. Chỉ ghi “API đặt lịch” chưa đủ: frontend phải biết tạo hold trước, dùng token nào, nhận ID gì và retry ra sao.

`/api/v1` là tiền tố phiên bản public. Version cho phép thay đổi lớn mà không âm thầm phá client cũ. Có tiền tố `v1` chưa có nghĩa đã tồn tại quy trình quản lý breaking change tự động.

## Method và ý nghĩa trong repository

| Method | Ý nghĩa thông thường | Ví dụ thực tế |
|---|---|---|
| GET | Đọc dữ liệu | Lấy booking của mình |
| POST | Tạo hoặc thực hiện một hành động | Login, hold, confirm, gửi message |
| PUT | Ghi/thay thế tài nguyên theo contract | Hồ sơ, danh sách availability, settings |
| DELETE | Xóa hoặc chuyển tài nguyên sang trạng thái loại bỏ | Hủy booking, rút enrollment |

DELETE booking không xóa hàng database. PUT availability thay cả danh sách, không chỉ cộng thêm một khoảng. Gửi lại một PUT với danh sách thiếu phần cũ có thể làm mất các khoảng cũ trong cấu hình; phải hiểu contract trước khi suy từ tên method.

## Ba vị trí input

**Path parameter** nhận diện tài nguyên, như `{bookingId}`. **Query parameter** truyền điều kiện hoặc lựa chọn, như `page`, `timezone`, `reasonCode`. **Body** mang cấu trúc JSON, như `{holdId, holdToken}`.

Ví dụ hủy dùng `DELETE /api/v1/bookings/{bookingId}?reasonCode=...`. Mã release hold dùng query `holdToken`. Vì URL có thể xuất hiện trong access log, đặt bí mật trong query là một điểm cần cải thiện; không log nguyên URL tùy tiện.

## Status code là kết quả xử lý, không chỉ màu đỏ/xanh

| Status | Cách hiểu trong dự án |
|---|---|
| 200 | Đọc hoặc xử lý thành công; cũng dùng khi replay trả booking cũ |
| 201 | Vừa tạo dữ liệu, chẳng hạn hold/booking/message |
| 202 | Đã tiếp nhận yêu cầu, dùng ở một số luồng email |
| 204 | Thành công không có body JSON, như mark read |
| 400 | Input sai hoặc mã xác minh không hợp lệ |
| 401 | Không có bằng chứng xác thực hợp lệ |
| 403 | Có danh tính nhưng sai quyền; login chưa xác minh cũng có mã lỗi riêng |
| 404 | Không thấy hoặc không muốn tiết lộ tài nguyên không thuộc người gọi |
| 409 | Xung đột: lịch trùng, hold không hợp lệ, version đã cũ |
| 422 | Yêu cầu đúng hình dạng nhưng không thỏa điều kiện nghiệp vụ |
| 429 | Vượt giới hạn tần suất |
| 503 | Dependency không dùng được hoặc khóa lịch đang bận |

Không phải mọi trường hợp sai quyền đều trả 403. Hội thoại không thuộc người gọi trả 404 để giảm tiết lộ sự tồn tại. Endpoint hủy booking lại có nhánh trả 403. Đây là hiện trạng theo từng handler.

## Problem Details và lỗi thực tế

Problem Details là dạng object chuẩn hóa để diễn tả lỗi HTTP: `type`, `title`, `status`, `detail` và các phần mở rộng. `ServiceDefaultsExtensions` thêm `service` và `traceId` khi tạo Problem Details.

Tuy vậy code còn nhiều response `{error: ...}` hoặc `{code, error}`. Frontend `GatewayError` đọc theo thứ tự detail, error, title để dung hòa. Vì vậy không nên yêu cầu người đọc tin rằng mọi API đều trả cùng một schema lỗi hoàn hảo.

`traceId` ở defaults là `HttpContext.TraceIdentifier`. Nó giúp tìm request trong log nhưng chưa tự trở thành một distributed trace hoàn chỉnh với mọi span xuyên service.

## ID và enum không đồng nhất tuyệt đối

Phần lớn ID là Guid/UUID. Course ID là string; chat message ID là số tăng dần `long`. Đối với JavaScript, `long` cực lớn về lý thuyết có thể vượt giới hạn số nguyên chính xác; demo chưa xử lý chuyển toàn bộ loại ID đó sang chuỗi.

Một số DTO tự đổi trạng thái sang `.ToString()`; một số enum được serializer gửi dạng số. Ví dụ proficiency được frontend chấp nhận `string | number`, và khi lưu dùng số. Không có JsonStringEnumConverter toàn cục được thấy trong defaults. Quy tắc “mọi enum đều string” trong thiết kế cũ chưa phản ánh toàn bộ code.

## Idempotency có nhiều hình thức

Booking dùng `SourceHoldId` kèm proof hash và owner. Enrollment dùng cặp course/student. Chat dùng cặp conversation/sender/clientMessageId. Mark read chỉ tiến trạng thái về phía đã đọc.

Không thấy middleware `Idempotency-Key` tổng quát cho mọi API. Gắn header đó vào một request không tự tạo tác dụng nếu server không đọc và lưu nó.

Ví dụ confirm đã commit nhưng mất response: replay đúng hold và proof trả 200 với booking cũ. Nếu người khác biết hold ID nhưng thiếu proof, server không trả booking như một “retry hợp lệ”. Idempotency phải đi cùng authorization.

## OpenAPI và Postman

OpenAPI mô tả API dưới dạng máy có thể đọc: route, kiểu dữ liệu, schema. Mã gọi `AddOpenApi` và `MapOpenApi`; không có nghĩa đã cài Swagger UI. Endpoint mô tả và giao diện tương tác Swagger là hai thứ khác nhau.

Postman collection lưu các request, biến và assertion có thể chạy. Collection Smoke đi qua đăng ký/xác minh/login, hồ sơ, tìm kiếm, hold, booking, thông báo. Collection Messaging kiểm hội thoại, retry key, unread và người ngoài.

Collection phản ánh một số luồng có thể kiểm chứng; nó không thay thế toàn bộ contract, và việc đọc file collection không tương đương vừa chạy API thành công.

Danh mục route chi tiết nằm ở [phụ lục API](../10-tra-cuu/danh-muc-api.md).
