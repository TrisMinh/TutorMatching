# API Gateway, reverse proxy và tìm gia sư khả dụng

[Mục lục](../../README.md)

**Đối chiếu đề tài, cập nhật 29/11/2026:** [Giải thích bằng tình huống và mã nguồn hiện tại](../11-trong-tam-de-tai/tim-gio-trong-va-composition.md). Phần này làm rõ thuật toán và giới hạn; các trích đoạn cũ bên dưới có thể phản ánh phiên bản trước khi sửa lỗi.

**Phần giải thích nền bổ sung:** [Cách đăng ký, khởi động và kết nối service](../01-kien-truc/ket-noi-service-docker-gateway.md). Bài này đi từ từng dòng cấu hình đến tác dụng trong dự án, nên đọc trước phần chuyên sâu bên dưới.

<!-- project-walkthrough:start -->
## Từ ô chọn ngày đến danh sách giờ trống

BookingFlow gửi ngày, múi giờ và Tutor ID đang xem tới API search. Endpoint ở `Search/Api` nhận request và gọi [SearchCompositionService.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs). Service này thu thập availability Tutor, booking, session khóa học và giờ bận Student; frontend không tự nối database của các service.

**Bước 1 — đọc giờ bận và tìm hồ sơ.** Gateway gọi Student lấy busy-slots, rồi duyệt từng trang 100 hồ sơ Tutor. `sourcePage` là trang nguồn dùng để thu thập ứng viên, khác `page` mà người dùng yêu cầu trên kết quả đã lọc. Khi truyền Tutor ID, bộ lọc được gửi ngay tới Tutor API.

**Bước 2 — lấy booking và course song song.** Trích từ Application:

```csharp
var payload = new { tutorIds = tutors.Items.Select(t => t.Id).ToArray(), fromUtc, toUtc };
var bookingsTask = ReadAsync<BookedSlotResponse>("scheduling",
    new(HttpMethod.Post, "/internal/v1/slots/query") { Content = JsonContent.Create(payload) }, authorization, cancellationToken);
var coursesTask = ReadAsync<BookedSlotResponse>("tutor",
    new(HttpMethod.Post, "/internal/v1/course-slots/query") { Content = JsonContent.Create(payload) }, authorization, cancellationToken);
await Task.WhenAll(bookingsTask, coursesTask);
```

Mỗi request mang nhiều Tutor ID nên không cần một request cho từng gia sư. Hai response còn phải cung cấp lịch của Student hiện tại; nếu thiếu dữ liệu cần thiết, code báo lỗi thay vì xem như học viên hoàn toàn rảnh.

**Bước 3 — thuật toán Domain loại giờ trùng.** [SlotComposer.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Domain/SlotComposer.cs) gộp các khoảng bận trước, rồi duyệt giờ bắt đầu theo thứ tự:

```csharp
foreach (var start in windows.SelectMany(w => Starts(w, fromUtc, toUtc)).Distinct().Order())
{
    while (index < merged.Count && merged[index].EndAtUtc <= start) index++;
    if (index == merged.Count || merged[index].StartAtUtc >= start.AddHours(1))
        result.Add(new(start, start.AddHours(1)));
}
```

`index` bỏ qua những khoảng bận đã kết thúc. Nếu khoảng bận kế tiếp bắt đầu từ lúc buổi 60 phút kết thúc trở đi, candidate không bị chặn. Ví dụ availability 19–21 giờ với lịch bận 19:30–20:30 thì các candidate 19:00, 19:30 và 20:00 đều bị loại.

**Bước 4 — trả trang kết quả.** Chỉ Tutor còn ít nhất một slot được đưa vào tập phù hợp. Sau khi duyệt các trang nguồn, Gateway sắp xếp, tính total và lấy trang kết quả. Danh sách này chưa giữ chỗ Redis; Continue/Confirm vẫn kiểm tra lại vì lịch có thể thay đổi.
<!-- project-walkthrough:end -->

## Gateway là cửa vào, không phải người quyết định mọi việc

Trình duyệt gọi `/api/v1/tutors`, `/api/v1/bookings`, `/api/v1/conversations` trên cùng một đầu vào. Gateway nhìn đường dẫn rồi chuyển đến Tutor, Scheduling hoặc Notification. Frontend không phải biết địa chỉ container.

**Reverse proxy** là máy chủ đứng trước các máy chủ đích và chuyển request thay cho chúng. YARP là thư viện reverse proxy dùng trong ứng dụng .NET Gateway. **Forward proxy** thường đứng phía client để giúp client truy cập bên ngoài; đó không phải vai trò YARP trong dự án.

## Route, cluster và destination

Trong `src/Gateway/TutorMatching.Gateway/appsettings.json`:

```json
{
  "ClusterId": "scheduling",
  "Match": { "Path": "/api/v1/bookings/{**catch-all}" }
}
```

**Route** mô tả request nào được chọn. `catch-all` nhận phần đuôi, nên cùng route bao phủ booking list, holds và một booking cụ thể. **Cluster** là nhóm backend đích. **Destination** là một địa chỉ trong nhóm, mặc định ở đây là `http://scheduling-service:8080`.

Không thấy cấu hình bỏ tiền tố `/api/v1`; service đích cũng khai báo `/api/v1/bookings`. Không nên tự thêm `PathRemovePrefix` vì sẽ khiến route không khớp.

| Tiền tố | Service đích |
|---|---|
| `/api/v1/auth`, `/api/v1/users` | Identity |
| `/api/v1/tutors`, `/api/v1/subjects`, `/api/v1/courses` | Tutor |
| `/api/v1/students` | Student |
| `/api/v1/bookings`, `/api/v1/slots` | Scheduling |
| `/api/v1/notifications`, `/api/v1/conversations` | Notification |

Route `/api/v1/slots` có cấu hình proxy nhưng không thấy public handler slots tương ứng trong Scheduling hiện tại. Có route ở Gateway chưa có nghĩa endpoint nghiệp vụ tồn tại.

## API composition: tổng hợp dữ liệu cho một câu hỏi

Student hỏi: “Ngày này, môn này, gia sư nào có giờ trống?”. Tutor biết hồ sơ/môn/availability; Scheduling biết booking. Một service riêng lẻ chưa đủ thông tin.

`GET /api/v1/search/available-tutors` nằm ngay trong Gateway. `SearchCompositionService` thực hiện:

1. Chuẩn hóa page/pageSize và đổi ngày theo múi giờ thành khoảng UTC; loại giờ quá khứ hoặc ngoài 90 ngày.
2. Đọc giờ bận người dùng khai báo từ Student.
3. Lấy từng trang 100 hồ sơ Tutor theo môn, ID hoặc từ khóa.
4. Với ID của trang đó, gọi batch booking ở Scheduling và batch course ở Tutor **song song**.
5. Ghép giờ bận Tutor với booking/course của Student và lịch bận khai báo.
6. Gọi `Search/Domain/SlotComposer.cs` để tìm các slot còn phù hợp; bỏ Tutor không còn slot.
7. Duyệt hết các trang ứng viên, sắp xếp tập phù hợp, tính total rồi lấy trang kết quả người dùng yêu cầu.

Lấy hồ sơ phải diễn ra trước vì batch cần Tutor ID. Sau đó hai truy vấn booking/course được chờ bằng `Task.WhenAll`. Vì vậy không mô tả cả quy trình là hoàn toàn tuần tự hoặc hoàn toàn song song.

## Ví dụ tính slot được giải trọn vẹn

Giả sử availability trong một ngày là 09:00–12:00. Một slot dài 60 phút, mỗi lần dịch điểm bắt đầu 30 phút. Các candidate là:

```text
09:00–10:00
09:30–10:30
10:00–11:00
10:30–11:30
11:00–12:00
```

Không có 11:30–12:30 vì vượt availability. Nếu booking đã có là 10:00–11:00, ba candidate 09:30, 10:00 và 10:30 đều bị loại. Còn lại 09:00–10:00 và 11:00–12:00 vì tiếp giáp không được tính là chồng lấn.

Điều kiện overlap là `candidateStart < bookedEnd && bookedStart < candidateEnd`. Hai dấu `<` làm cho ranh giới bằng nhau được phép. Dùng `<=` sẽ vô tình cấm hai buổi học sát nhau.

`SlotComposer` còn cắt availability theo ngày đang truy vấn, làm tròn start lên mốc 00/30, loại trùng bằng `Distinct`, rồi sắp xếp tăng dần.

## Thuật toán tránh so sánh lại mọi khoảng bận

`SlotComposer` sắp xếp B khoảng bận rồi gộp các khoảng giao nhau/tiếp giáp. Nó sinh, loại trùng và sắp xếp C giờ bắt đầu ứng viên, sau đó dùng một chỉ số tiến dần qua danh sách bận. Khi khoảng bận kết thúc trước một candidate, các candidate sau cũng không cần xét lại khoảng ấy.

Bước sắp xếp tốn khoảng O(B log B + C log C), bước gộp/quét tốn O(B + C). Đây là chi phí xử lý khoảng trong bộ nhớ; chưa tính HTTP, database hay số trang hồ sơ phải tải. Duyệt hết ứng viên cho kết quả total chính xác hơn nhưng có thể tốn thời gian khi dữ liệu tăng.

## Total là số Tutor còn slot sau lọc

Ví dụ tìm được 50 hồ sơ theo môn nhưng chỉ 13 người còn giờ phù hợp, response có `total = 13`. Với pageSize 10, trang đầu có tối đa 10 người, trang sau tối đa 3 người. `total` không còn lấy nguyên từ một trang Tutor trước lọc availability.

## Search là gợi ý, confirm mới là quyết định

Composition hiện xét confirmed booking, lịch course và lịch cá nhân Student đã khai báo; chưa trừ toàn bộ hold Redis đang tồn tại. Luồng tạo hold/confirm còn kiểm availability và conflict ở service. Vì thế bấm một slot vừa hiện trên màn hình vẫn có thể bị từ chối hợp lệ.

Không nên để UI biến lỗi 409 thành “hệ thống hỏng”. Thông điệp đúng là lịch đã thay đổi, cần chọn thời gian khác.

## Lỗi phụ thuộc và bảo mật

Timezone không hợp lệ được trả validation error. Lỗi HTTP dependency được ánh xạ 503. Response search có trường `partial`, nhưng mã thành công hiện trả `false`; không có cơ chế trả một nửa dữ liệu khi Scheduling hỏng.

Endpoint search yêu cầu role Student. Request chuyển Authorization đến dependency. `/internal/...` không được proxy ra public qua route Gateway, nhưng một số API internal chỉ yêu cầu có token, chưa có scope/ownership chặt; chi tiết ở chương bảo mật.

Gateway readiness không tự chạy search thử. Health xanh không chứng minh composition thành công, và test route không thay thế test tìm kiếm xuyên hệ thống.
