# Tìm giờ trống: từ lịch trên giấy đến API Composition

[Đối chiếu đề tài](README.md) · [Tiếp: giữ chỗ](giu-cho-va-xung-dot.md)

## Trước khi đọc thuật toán

Nếu chưa quen backend, đọc [câu chuyện đặt lịch](../00-nhap-mon/bat-dau-tu-mot-lan-dat-lich.md) trước. Ở bài này, đầu vào là các khung có thể dạy và các khoảng đã bận; đầu ra là những buổi đủ 60 phút không giao các khoảng bận ấy.

Ví dụ một đầu vào nhỏ: gia sư có thể dạy 09:00–11:00, học viên bận 09:00–10:00. Ta thử 09:00–10:00, 09:30–10:30, 10:00–11:00. Hai buổi đầu trùng việc riêng, nên đầu ra chỉ còn 10:00–11:00. Code phải thực hiện đúng việc vừa làm bằng mắt, sau đó mới cần quan tâm nó có chạy nhanh hay không.

Trong code, `StartAtUtc` là thời điểm bắt đầu, `EndAtUtc` là thời điểm kết thúc, còn hậu tố UTC nói cách biểu diễn múi giờ. `Availability` là các khoảng gia sư công bố có thể dạy; `busy` là các khoảng không được dùng. Các tên này không phải những thuật toán riêng.

## 1. “Rảnh” phải xét cả hai phía

Gia sư công bố có thể dạy từ 09:00 đến 12:00. Học viên có việc riêng từ 09:30 đến 10:30, và gia sư đã có một booking từ 11:00 đến 12:00. Nếu chỉ nhìn lịch rảnh gia sư rồi trả mọi giờ trong khoảng 09:00–12:00 thì kết quả sẽ sai.

Trong TutorMatching, một buổi 1–1 dài 60 phút; giờ bắt đầu nằm trên lưới 30 phút. “Lưới” nghĩa là các mốc 09:00, 09:30, 10:00… được phép làm điểm bắt đầu, không có nghĩa mỗi buổi chỉ dài 30 phút.

Các ứng viên và kết quả của ví dụ trên:

| Ứng viên | Điều kiểm tra | Kết quả |
|---|---|---|
| 09:00–10:00 | Giao lịch bận 09:30–10:30 | Loại |
| 09:30–10:30 | Giao lịch bận học viên | Loại |
| 10:00–11:00 | Vẫn giao lịch bận tới 10:30 | Loại |
| 10:30–11:30 | Giao booking gia sư từ 11:00 | Loại |
| 11:00–12:00 | Trùng booking gia sư | Loại |

Kết quả đúng là không có buổi 60 phút phù hợp, dù vẫn có những đoạn trống ngắn. Nếu bỏ booking 11:00–12:00 của gia sư, hai ứng viên 10:30–11:30 và 11:00–12:00 trở thành hợp lệ. Ví dụ này cho thấy “có khoảng trống” chưa đủ; khoảng đó phải chứa trọn một buổi học.

## 2. Biểu diễn thời gian để không chặn nhầm giờ liền kề

Ta dùng khoảng `[start, end)`: lấy thời điểm bắt đầu, không lấy thời điểm kết thúc. Nhờ đó buổi 12:00–13:00 và buổi 13:00–14:00 đứng sát nhau nhưng không trùng.

Hai khoảng A, B giao nhau khi:

```text
A.start < B.end và B.start < A.end
```

Dấu nhỏ hơn nghiêm ngặt là điểm quan trọng. Nếu A.end bằng B.start thì điều kiện thứ hai sai, nên không coi là giao. Đây là cùng cách hiểu với range `'[)'` trong PostgreSQL của Scheduling.

Ngày người dùng chọn được đổi sang khoảng ngày UTC theo múi giờ. Ví dụ 10/12/2026 ở Việt Nam là từ 17:00 UTC ngày 09/12 đến 17:00 UTC ngày 10/12. Đổi múi giờ phải giữ đúng thời điểm, không được chỉ bỏ chữ GMT+07 trên chuỗi giờ. API tìm kiếm dùng `TimeZoneInfo` để tính biên ngày; UI lịch bận hiện nhập theo giờ Việt Nam.

## 3. Tại sao phải gọi nhiều service?

Tutor biết hồ sơ, môn học, availability và lịch khóa học. Scheduling biết booking. Student biết lịch bận người dùng tự khai báo. Không service nào trong ba nguồn đó, riêng lẻ, có đủ dữ liệu để kết luận gia sư phù hợp toàn bộ lịch học viên.

**API Composition** là lấy dữ liệu từ các API nguồn, kết hợp chúng thành một câu trả lời có ý nghĩa cho màn hình. Trong dự án, endpoint là `GET /api/v1/search/available-tutors`; code nằm tại [SearchCompositionService.cs](<../../../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs>).

Luồng hiện có:

```text
Frontend gửi môn/ngày/múi giờ/tìm kiếm/sắp xếp
  → Gateway kiểm quyền Student và chuẩn hóa khoảng ngày
  → Student: lấy lịch bận cá nhân trong khoảng đó
  → Tutor: lấy từng trang gia sư, 100 người/trang nguồn
     → Scheduling: lấy booking của gia sư và học viên
     → Tutor: lấy lịch khóa học của gia sư và học viên
     → ghép lịch bận → tạo slot → loại giao nhau
  → sắp xếp các gia sư còn slot → phân trang kết quả → frontend
```

Hai truy vấn booking và course của một trang nguồn được chờ bằng `Task.WhenAll`: chúng có thể chạy đồng thời vì đều đã có danh sách tutorIds và khoảng ngày. Lịch học viên được ghép từ booking, course và busy times tự khai báo. Đây là mối liên hệ trực tiếp giữa panel lịch bận trên dashboard và kết quả “Fits my schedule”. Hệ thống chưa tự đọc lịch trường học hoặc Google Calendar; người dùng phải khai báo lịch ngoài hệ thống qua chức năng hiện có.

## 4. SlotComposer tính kết quả từng bước

`SlotComposer` nằm trong [Search/Domain/SlotComposer.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Domain/SlotComposer.cs). `Search/Application/SearchCompositionService.cs` gọi thuật toán này sau khi thu thập lịch từ các service. Cả hai chạy trong Gateway, không phải microservice riêng.

Bước đầu, nó loại các khoảng bận không có độ dài dương, sắp xếp theo giờ bắt đầu rồi gộp những khoảng bận giao hoặc liền nhau. Ví dụ 09:00–10:00 và 09:30–10:30 được gộp thành 09:00–10:30. Hai khoảng 09:00–10:00 và 10:00–10:30 cũng có thể gộp vì giữa chúng không có khoảng trống.

Tiếp theo, với mỗi availability window, nó lấy điểm bắt đầu không sớm hơn biên tìm kiếm. Nếu điểm đó là 09:12 thì làm tròn lên 09:30; nếu 09:30:01 thì lên 10:00. Sau đó cứ tăng 30 phút và chỉ giữ ứng viên có thời điểm kết thúc sau một giờ nằm trọn trong cửa sổ và khoảng ngày.

Các điểm bắt đầu được khử trùng bằng `Distinct()` rồi sắp tăng dần. Khử trùng cần thiết khi hai availability window cùng sinh một điểm bắt đầu. Nó không có nghĩa thuật toán tìm một phương án xếp nhiều buổi tối ưu; nó chỉ tạo danh sách ứng viên cho người dùng lựa chọn.

Cuối cùng, thuật toán dùng một chỉ số chạy qua danh sách bận đã gộp. Khi một khoảng bận kết thúc không muộn hơn ứng viên bắt đầu, nó bỏ qua khoảng đó. Ứng viên được nhận nếu không còn khoảng bận nào, hoặc khoảng bận kế tiếp bắt đầu không sớm hơn lúc ứng viên kết thúc:

```csharp
while (index < merged.Count && merged[index].EndAtUtc <= start) index++;
if (index == merged.Count || merged[index].StartAtUtc >= start.AddHours(1))
    result.Add(new(start, start.AddHours(1)));
```

Ví dụ khoảng bận 12:00–13:00 bị bỏ qua khi xét ứng viên bắt đầu 13:00. Cách so sánh này giữ được buổi liền kề.

## 5. Chi phí thuật toán và giới hạn

Gọi B là số khoảng bận đầu vào, C là số ứng viên được sinh trước khử trùng. Sắp xếp khoảng bận tốn khoảng `O(B log B)`, sắp xếp ứng viên khoảng `O(C log C)`. Sau đó con trỏ qua các khoảng đã gộp chỉ đi tới, nên bước đối chiếu tăng tuyến tính theo số khoảng và ứng viên. Bộ nhớ bổ sung chủ yếu tỷ lệ với B và C.

Đó là chi phí của việc ghép slot cho một lượt dữ liệu, chưa tính HTTP, đọc database và việc lặp qua nhiều gia sư. Trong bản hiện tại, Gateway thu thập các gia sư phù hợp rồi mới phân trang kết quả. Cách này tránh bỏ sót người ở sau trang nguồn đầu tiên, nhưng lượng gọi mạng và dữ liệu tăng khi danh sách gia sư lớn. Tối ưu truy vấn/batch/cache là hướng cải tiến cần đo, không phải khẳng định hiện đã tối ưu cho mọi quy mô.

Gateway loại thời điểm quá khứ và giới hạn thời điểm bắt đầu trong 90 ngày. Nếu một nguồn lịch bắt buộc thất bại hoặc thiếu lịch học viên trong response, nó không tự coi nguồn đó là “rảnh”; lỗi HTTP của dependency được chuyển thành 503. Kết quả trả `Partial = false`, không phải hỗ trợ trả một tập lịch thiếu nguồn nhưng vẫn tuyên bố phù hợp.

Sắp xếp `name` theo tên rồi ID; mặc định theo giờ khả dụng đầu tiên, kinh nghiệm giảm dần rồi ID. Đây là quy tắc xếp kết quả, chưa phải mô hình AI đánh giá chất lượng ghép cặp.

## 6. Kết quả tìm kiếm không phải lời hứa giữ chỗ

Response được tính tại một thời điểm (`GeneratedAtUtc`). Sau lúc đó, người khác có thể đặt lịch hoặc lịch bận có thể thay đổi. Vì thế danh sách slot chỉ là kết quả đọc, không khóa tất cả giờ trên màn hình. Request giữ chỗ và confirm phải kiểm lại những ràng buộc liên quan.

Các test để đối chiếu gồm [SlotComposerTests](<../../../tests/Gateway/TutorMatching.Gateway.Tests/SlotComposerTests.cs>) và [SearchBusyScheduleTests](<../../../tests/Gateway/TutorMatching.Gateway.Tests/SearchBusyScheduleTests.cs>). Sự tồn tại của test là căn cứ đọc các tình huống đã được mô tả; lần bổ sung tài liệu này không chạy lại toàn bộ kiểm thử.
