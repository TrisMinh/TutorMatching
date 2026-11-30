# API Gateway, reverse proxy và tìm gia sư khả dụng

[Mục lục](../../README.md)

**Đối chiếu đề tài, cập nhật 29/11/2026:** [Giải thích bằng tình huống và mã nguồn hiện tại](../11-trong-tam-de-tai/tim-gio-trong-va-composition.md). Phần này làm rõ thuật toán và giới hạn; các trích đoạn cũ bên dưới có thể phản ánh phiên bản trước khi sửa lỗi.

**Phần giải thích nền bổ sung:** [Cách đăng ký, khởi động và kết nối service](../01-kien-truc/ket-noi-service-docker-gateway.md). Bài này đi từ từng dòng cấu hình đến tác dụng trong dự án, nên đọc trước phần chuyên sâu bên dưới.

<!-- project-walkthrough:start -->
## Từ ô chọn ngày đến danh sách giờ trống

Màn hình chọn lịch trong [BookingFlow.tsx](<../../../src/Web/TutorMatching.Web/src/features/student/BookingFlow.tsx>) gọi `searchAvailableTutors` rồi lấy `availableSlots` của gia sư đang xem. Gateway ghép hai nguồn: Tutor biết gia sư khai báo rảnh lúc nào; Scheduling biết những khoảng đã được đặt.

**Bước 1 — lấy hồ sơ đúng môn:**

**Code thật:** [SearchCompositionService.cs](<../../../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs>)

```csharp
var tutorClient = httpClientFactory.CreateClient("tutor");
using var tutorRequest = new HttpRequestMessage(
    HttpMethod.Get,
    $"/api/v1/tutors?subjectId={subjectId:D}&page={page}&pageSize={pageSize}");
CopyAuthorization(tutorRequest, authorization);
using var tutorResponse = await tutorClient.SendAsync(tutorRequest, cancellationToken);
tutorResponse.EnsureSuccessStatusCode();
var tutors = await tutorResponse.Content.ReadFromJsonAsync<TutorSearchResponse>(cancellationToken)
    ?? throw new HttpRequestException("Tutor service returned an empty response.");
```

`CreateClient("tutor")` lấy client có địa chỉ Tutor service. `subjectId` là môn; `page/pageSize` giới hạn hồ sơ. `CopyAuthorization` chuyển tiếp thông tin đăng nhập. JSON trả về được chuyển thành đối tượng C# để tiếp tục xử lý.

**Bước 2 — lấy lịch đã đặt của các hồ sơ đó:**

**Code thật:** [SearchCompositionService.cs](<../../../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs>)

```csharp
var schedulingClient = httpClientFactory.CreateClient("scheduling");
using var slotRequest = new HttpRequestMessage(HttpMethod.Post, "/internal/v1/slots/query")
{
    Content = JsonContent.Create(new
    {
        tutorIds = tutors.Items.Select(item => item.Id).Distinct().ToArray(),
        fromUtc,
        toUtc,
    }),
};
CopyAuthorization(slotRequest, authorization);
using var slotResponse = await schedulingClient.SendAsync(slotRequest, cancellationToken);
slotResponse.EnsureSuccessStatusCode();
var booked = await slotResponse.Content.ReadFromJsonAsync<BookedSlotResponse>(cancellationToken)
    ?? throw new HttpRequestException("Scheduling service returned an empty response.");
```

Một yêu cầu mang nhiều `tutorIds`, tránh gọi riêng từng gia sư. `fromUtc/toUtc` là hai mốc UTC bao quanh ngày địa phương học viên chọn. Gateway không đọc trực tiếp hai database.

**Bước 3 — loại những giờ bị trùng:**

**Code thật:** [SlotComposer.cs](<../../../src/Gateway/TutorMatching.Gateway/Search/Domain/SlotComposer.cs>)

```csharp
var booked = bookedSlots.ToArray();
return windows
    .SelectMany(window => Starts(window, fromUtc, toUtc))
    .Distinct()
    .OrderBy(start => start)
    .Where(start => !booked.Any(slot => start < slot.EndAtUtc && slot.StartAtUtc < start.AddHours(1)))
    .Select(start => new AvailableSlot(start, start.AddHours(1)))
    .ToArray();
```

Ví dụ gia sư rảnh 19:00–21:00 thì sinh giờ bắt đầu 19:00, 19:30, 20:00, mỗi buổi 60 phút. Nếu booking 19:30–20:30 đã tồn tại, cả ba ứng viên đều bị loại. Hai dấu `<` kiểm tra khoảng thời gian giao nhau, không chỉ so giờ bắt đầu.

Danh sách này chưa giữ chỗ và chưa loại hết hold Redis hay xung đột khóa học. Vì vậy thấy giờ trống rồi bấm Continue vẫn có thể nhận xung đột. `Total` lấy trước khi lọc giờ trống nên có thể lớn hơn số người đặt được. Màn hình chọn lịch lấy tối đa 100 hồ sơ rồi tìm gia sư trong trang đó; gia sư ngoài trang cũng có thể không xuất hiện ở bước này.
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

1. Chuẩn hóa page tối thiểu 1 và pageSize từ 1 đến 100.
2. Chuyển ngày theo timezone thành hai mốc UTC.
3. Gọi Tutor để lấy **một trang** gia sư có môn phù hợp.
4. Nếu trang không có người, trả rỗng ngay.
5. Lấy các Tutor ID rồi gọi một batch `POST /internal/v1/slots/query` tới Scheduling.
6. Với từng Tutor, sinh slot từ availability, bỏ slot trùng booking.
7. Bỏ Tutor không còn slot, trả kết quả.

Hai request chính đi **tuần tự** vì request thứ hai cần ID từ request thứ nhất. Batch tránh gọi Scheduling một lần cho mỗi gia sư, nhưng không có nghĩa hai dependency được gọi song song.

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

## Độ phức tạp không phải một thuật ngữ trang trí

Nếu có C candidate và B booking, mỗi candidate kiểm với các booking, nên bước lọc khoảng **O(C × B)**. Chẳng hạn 20 candidate và 10 booking có thể cần khoảng 200 lần so sánh. Mã chưa dùng interval tree hay thuật toán tìm khoảng tối ưu phức tạp.

Giới hạn trang và batch giúp bài toán nhỏ hơn. Nếu dữ liệu lớn, có thể chuyển sang thuật toán trên các khoảng đã sắp xếp hoặc read model phù hợp; đó là hướng cải tiến, không phải cơ chế hiện tại.

## Vì sao search có thể có total lớn nhưng items ít?

`total` lấy từ kết quả Tutor **trước khi** bỏ người không còn slot. Ví dụ Tutor trả total 50, một trang 10 người; chỉ 3 người có slot thì response có 3 items nhưng total vẫn 50. Đây không phải tổng 50 người chắc chắn còn giờ trống.

Lọc sau phân trang có thể tạo trang rỗng dù trang sau vẫn có người phù hợp. Tài liệu API cần diễn đạt đúng nghĩa `total`, hoặc thiết kế lại cách phân trang nếu UX muốn “tổng số gia sư còn trống”.

## Search là gợi ý, confirm mới là quyết định

Composition hiện loại confirmed booking; không trừ đầy đủ Redis hold, lịch course và lịch cá nhân Student trong kết quả này. Luồng tạo hold/confirm còn kiểm availability và conflict ở service. Vì thế bấm một slot vừa hiện trên màn hình vẫn có thể bị từ chối hợp lệ.

Không nên để UI biến lỗi 409 thành “hệ thống hỏng”. Thông điệp đúng là lịch đã thay đổi, cần chọn thời gian khác.

## Lỗi phụ thuộc và bảo mật

Timezone không hợp lệ được trả validation error. Lỗi HTTP dependency được ánh xạ 503. Response search có trường `partial`, nhưng mã thành công hiện trả `false`; không có cơ chế trả một nửa dữ liệu khi Scheduling hỏng.

Endpoint search yêu cầu role Student. Request chuyển Authorization đến dependency. `/internal/...` không được proxy ra public qua route Gateway, nhưng một số API internal chỉ yêu cầu có token, chưa có scope/ownership chặt; chi tiết ở chương bảo mật.

Gateway readiness không tự chạy search thử. Health xanh không chứng minh composition thành công, và test route không thay thế test tìm kiếm xuyên hệ thống.
