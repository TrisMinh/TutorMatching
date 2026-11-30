# Bắt đầu từ một lần đặt lịch — không cần biết microservices trước

[Mục lục phần đề tài](../11-trong-tam-de-tai/README.md)

Bài này giải thích TutorMatching từ đầu bằng một tình huống xuyên suốt. Tên An và cô Lan cùng các giờ học bên dưới là ví dụ minh họa, không phải dữ liệu lấy từ tài khoản thật. Những phần mô tả cách hệ thống làm việc dựa trên source đang làm việc ngày 29/11/2026.

## 1. Trước hết, ứng dụng này giúp ai làm việc gì?

An là học viên muốn học Toán. Cô Lan là gia sư dạy Toán. An muốn biết cô Lan có dạy được vào chiều mai hay không, chọn một giờ rồi đặt buổi học. Đến gần giờ học, ứng dụng gửi email nhắc.

Nếu chỉ có một học viên và một gia sư, có thể ghi lịch lên giấy. Nhưng ứng dụng có nhiều người cùng sử dụng. Cô Lan không thể dạy hai học viên khác nhau vào cùng giờ, An cũng không thể học hai buổi cùng lúc. Có người vừa đặt, có người vừa hủy; thông tin trên màn hình có thể đã cũ sau vài giây.

Vì vậy dự án phải giải quyết ba câu hỏi riêng:

1. **Giờ nào có thể học?** Đây là việc tìm khoảng thời gian trống.
2. **Ai được đặt khi nhiều người cùng chọn?** Đây là việc giữ chỗ và chống trùng lịch.
3. **Đến gần buổi học, ai gửi lời nhắc?** Đây là công việc chạy nền theo thời gian.

Đó là trọng tâm đề tài Scheduling & Time-Constraints. “Scheduling” nghĩa là lập lịch. “Time constraints” là những điều kiện về thời gian mà lịch phải tuân theo, ví dụ không trùng giờ và mỗi buổi phải đủ 60 phút.

## 2. Màn hình người dùng và phần xử lý phía sau khác nhau thế nào?

An mở website, nhìn danh sách gia sư và bấm nút. Phần An nhìn thấy gọi là **frontend**. Trong dự án, frontend được viết bằng React. Nó hiển thị dữ liệu, nhận thao tác và gửi yêu cầu đi.

Phần chạy phía server gọi là **backend**. Nó kiểm tra yêu cầu, đọc hoặc ghi dữ liệu và trả kết quả. TutorMatching dùng các ứng dụng .NET làm backend.

Ví dụ, frontend có thể hiển thị nút “Confirm”. Nhưng việc An bấm nút không tự tạo ra booking. Backend còn phải xác nhận người gọi là An, chỗ giữ vẫn hợp lệ và giờ học không vi phạm quy tắc.

**Request** là yêu cầu gửi từ bên gọi tới bên xử lý. **Response** là câu trả lời gửi lại. An tìm giờ học tạo ra một request; danh sách gia sư và giờ phù hợp là dữ liệu trong response. Nếu server từ chối, response có thể chứa thông báo lỗi thay vì kết quả thành công.

**API** là cách backend cho các bên khác yêu cầu nó làm việc. Có thể hiểu một API cụ thể gồm địa chỉ, loại thao tác, dữ liệu cần gửi và dạng câu trả lời. Ví dụ API giữ chỗ có đường dẫn `/api/v1/bookings/holds`. Đường dẫn này là địa chỉ thao tác, không phải tên file trong ổ đĩa.

## 3. Vì sao backend lại chia thành nhiều service?

Một **service** trong kiến trúc này là một ứng dụng backend có trách nhiệm riêng. Nó có thể được chạy thành tiến trình riêng và trao đổi dữ liệu với ứng dụng khác qua mạng. “Microservices” là cách tổ chức hệ thống thành các ứng dụng như vậy; không có nghĩa chỉ chia code thành nhiều thư mục là xong.

Trong câu chuyện của An, từng nơi biết một phần thông tin:

| Thành phần | Nó biết hoặc làm gì? | Câu hỏi cụ thể nó giúp trả lời |
|---|---|---|
| Identity | Tài khoản và xác thực | Người đang gửi yêu cầu có đúng là An không? |
| Tutor | Hồ sơ gia sư, môn dạy, lịch có thể dạy, khóa học | Cô Lan dạy Toán không, cô công bố rảnh giờ nào? |
| Student | Hồ sơ học viên và lịch bận tự khai báo | An có việc riêng trong giờ ấy không? |
| Scheduling | Giữ chỗ và booking | Giờ ấy đã bị đặt chưa, có xác nhận được không? |
| Notification | Thông báo và lịch nhắc | Cần nhắc An và cô Lan vào lúc nào? |

Trong đề bài, Provider/Resource là phía cung cấp dịch vụ: ở đây là Tutor. Consumer là phía sử dụng: ở đây là Student. Reminder/Cron là phía xử lý việc nhắc theo thời gian: ở đây nằm trong Notification.

Mỗi service có database riêng. **Database** là nơi lưu dữ liệu có tổ chức để đọc lại và cập nhật, chẳng hạn danh sách booking. Dữ liệu được lưu bền vững trong PostgreSQL không biến mất chỉ vì người dùng đóng trình duyệt.

Chia service giúp làm rõ ai chịu trách nhiệm dữ liệu nào, nhưng cũng tạo thêm việc: muốn biết đầy đủ một lịch học phải hỏi nhiều nơi; một nơi lỗi có thể ảnh hưởng nơi khác. Đây là lý do cần hiểu cách chúng phối hợp, không chỉ học thuộc tên service.

## 4. An bấm tìm gia sư: yêu cầu đi đâu trước?

Frontend gửi yêu cầu tìm kiếm tới **API Gateway**. Gateway là ứng dụng đứng ở cửa vào API của hệ thống. Nó có thể chuyển yêu cầu tới đúng service hoặc tự gọi nhiều service để ghép câu trả lời.

Với request booking thông thường, Gateway chuyển tới Scheduling. Với tìm gia sư phù hợp lịch, Gateway cần hỏi nhiều nguồn rồi xử lý kết quả. Hai việc này khác nhau.

Ta có thể hình dung đường xử lý tìm kiếm ở mức nghiệp vụ như sau:

```text
An chọn môn Toán và ngày học
        ↓
Frontend gửi yêu cầu
        ↓
Gateway hỏi các service về gia sư và lịch
        ↓
Gateway tính các giờ phù hợp
        ↓
Frontend hiển thị kết quả cho An
```

Sơ đồ này cố ý chưa vẽ Nginx, HAProxy và mạng Docker để dễ hiểu vai trò trước. Đường truyền triển khai đầy đủ nằm ở [bài Docker và Gateway](../01-kien-truc/ket-noi-service-docker-gateway.md).

## 5. Dữ liệu nào phải được ghép lại?

Giả sử cô Lan công bố có thể dạy 13:00–17:00. An có việc riêng 13:30–14:30. Cô Lan đã có booking 15:00–16:00.

Chỉ hỏi Tutor “cô Lan rảnh khi nào?” là chưa đủ. Phải biết cả booking ở Scheduling và lịch của An. Trong dự án còn có lịch khóa học: nếu An đã đăng ký một buổi khóa học trùng giờ, đó cũng là thời gian bận.

Gateway thu thập:

- Khung giờ có thể dạy và hồ sơ từ Tutor.
- Booking của gia sư và học viên từ Scheduling.
- Các buổi khóa học liên quan từ Tutor.
- Lịch bận cá nhân của An từ Student.

Sau đó nó kết hợp các dữ liệu ấy thành kết quả cuối. Đó là **API Composition**. Từ “composition” ở đây đơn giản là “ghép các phần lại”. Không chỉ ghép tên gia sư vào một bảng; nó còn dùng các khoảng bận để loại giờ không phù hợp.

Nguồn Student chỉ biết lịch ngoài hệ thống mà An đã khai báo. Ứng dụng chưa tự biết ngày mai trường của An tổ chức thi nếu An không nhập thông tin đó. Nút “Fits my schedule” không có khả năng đọc mọi lịch ngoài đời của người dùng.

## 6. Tính từng giờ như thế nào? Làm bằng ví dụ trước

Quy tắc hiện tại của booking 1–1 là mỗi buổi dài **60 phút**, điểm bắt đầu cách nhau **30 phút**. Hai con số có vai trò khác nhau:

- 60 phút trả lời “một buổi kéo dài bao lâu?”.
- 30 phút trả lời “có thể đề xuất những mốc bắt đầu nào?”.

Từ khung 13:00–17:00, hệ thống tạo các **ứng viên** sau. Ứng viên nghĩa là giờ cần kiểm tra, chưa chắc được trả về cho người dùng.

| Giờ ứng viên | So với lịch của An 13:30–14:30 | So với booking cô Lan 15:00–16:00 | Kết luận |
|---|---|---|---|
| 13:00–14:00 | Trùng 13:30–14:00 | Không trùng | Loại |
| 13:30–14:30 | Trùng toàn bộ | Không trùng | Loại |
| 14:00–15:00 | Trùng 14:00–14:30 | Chỉ chạm mốc 15:00 | Loại vì An bận |
| 14:30–15:30 | An đã rảnh | Trùng 15:00–15:30 | Loại |
| 15:00–16:00 | An rảnh | Trùng toàn bộ | Loại |
| 15:30–16:30 | An rảnh | Trùng 15:30–16:00 | Loại |
| 16:00–17:00 | An rảnh | Chỉ chạm mốc 16:00 | Giữ lại |

Tại sao không có 16:30–17:30? Vì cô Lan chỉ công bố có thể dạy đến 17:00, không đủ chỗ cho trọn buổi 60 phút.

Tại sao 16:00–17:00 không trùng booking kết thúc 16:00? Vì một buổi vừa kết thúc thì buổi tiếp theo có thể bắt đầu. Trong quy tắc này chưa có khoảng nghỉ bắt buộc giữa hai buổi. Nếu muốn nghỉ 15 phút thì phải thêm một ràng buộc mới, không thể coi đó là hành vi đã có.

Giờ ta mới cần thuật ngữ **slot**: trong bài này slot là một khoảng giờ ứng viên hoặc được chọn cho buổi học, ví dụ 16:00–17:00. Slot không phải một chiếc ghế thật hay một bảng database riêng bắt buộc phải có.

## 7. Từ ví dụ đến điều kiện trong code

Để kiểm hai khoảng có trùng hay không, ta so sánh hai cặp đầu/cuối:

```text
A bắt đầu trước khi B kết thúc
VÀ
B bắt đầu trước khi A kết thúc
```

Cả hai điều kiện phải đúng thì có phần thời gian chung. Chữ VÀ rất quan trọng: chỉ một điều kiện đúng chưa đủ.

Ví dụ A là 16:00–17:00, B là 15:00–16:00. Điều kiện đầu hỏi “16:00 có trước 16:00 không?”; câu trả lời là không. Vì vậy hai buổi không giao nhau. Ta dùng “trước”, không dùng “trước hoặc bằng”.

Cách viết toán học `[start, end)` thể hiện đúng ý này: có lấy đầu khoảng, không lấy cuối khoảng. Người mới chỉ cần nhớ ý nghĩa buổi trước kết thúc thì buổi sau được bắt đầu; ký hiệu là cách ghi ngắn lại, không phải một quy tắc khác.

Trong dự án, class `SlotComposer` thực hiện phần tạo và lọc slot, nằm trong [SearchCompositionService.cs](<../../../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs>). Nó còn sắp xếp và gộp các khoảng bận để không phải so sánh lại quá nhiều lần. Phần tối ưu ấy được giải thích sau tại [bài thuật toán](../11-trong-tam-de-tai/tim-gio-trong-va-composition.md); hiểu bảng trên trước là đủ để hiểu thuật toán cần cho ra kết quả gì.

## 8. An thấy 16:00–17:00: vì sao chưa được coi là đặt thành công?

Ngay lúc An đang đọc màn hình, Bình cũng có thể thấy cùng giờ đó. Kết quả tìm kiếm chỉ nói giờ ấy phù hợp theo dữ liệu đã đọc. Nó không giữ giờ riêng cho An.

Khi An chọn tiếp tục đặt, frontend yêu cầu backend **giữ chỗ**, gọi là hold. Hệ thống kiểm lại điều kiện rồi giữ tạm để người dùng xác nhận. Giữ tạm có hạn dùng 300 giây, tức năm phút trong code hiện tại.

Nếu An bỏ dở, hold hết hạn để không chặn gia sư mãi mãi. Nếu An xác nhận hợp lệ, backend tạo **booking**: bản ghi buổi học đã đặt chính thức.

Có thể phân biệt ba việc bằng một câu cho mỗi việc:

| Việc | Ý nghĩa |
|---|---|
| Tìm thấy giờ | “Theo dữ liệu vừa đọc, giờ này phù hợp.” |
| Giữ chỗ | “Đang tạm giữ giờ này cho thao tác đặt của bạn.” |
| Xác nhận booking | “Buổi học đã được ghi nhận chính thức.” |

## 9. Redis và PostgreSQL làm hai việc khác nhau

**Redis** là hệ thống lưu dữ liệu hỗ trợ các thao tác nhanh và hết hạn theo thời gian. TutorMatching dùng Redis cho hold và các khóa phối hợp. **TTL** là thời gian sống: sau thời gian đó, dữ liệu/khóa tương ứng được phép hết hạn tự động.

**PostgreSQL** là database quan hệ lưu các dữ liệu bền vững như booking. “Quan hệ” ở đây nói đến cách dữ liệu được tổ chức thành bảng có cấu trúc và liên kết, không phải quan hệ giữa người dùng.

Không nên hiểu “Redis chỉ tạm, PostgreSQL chỉ lâu dài” là định nghĩa tuyệt đối của hai sản phẩm. Đó là cách hai công nghệ được sử dụng cho phần đặt lịch trong dự án này.

Khi giữ 16:00–17:00, hold store dùng hai ô nửa giờ: 16:00 và 16:30 cho gia sư, cùng hai ô cho học viên. Nhờ vậy một người khác xin giữ 16:30–17:30 sẽ đụng ô 16:30. Người xin 17:00–18:00 không đụng các ô đó, dù vẫn phải đáp ứng các điều kiện khác như availability.

Việc kiểm và tạo khóa Redis được thực hiện bằng một script như một thao tác thống nhất. Nếu tách thành “kiểm trống” và một lúc sau mới “ghi giữ”, An và Bình có thể cùng chen vào khoảng giữa. Thuật ngữ **atomic** mô tả việc tránh khoảng xen ngang ở chính thao tác Redis này.

Ngoài hold, dự án còn có khóa ghi lịch chung ở middleware. **Middleware** là code chạy trên đường xử lý request trước/sau handler chính. Khóa này có thể trả lời “hệ thống đang xử lý thao tác lịch khác, thử lại” trước khi đến kiểm hold. Vì thế trên thực tế, hai người cùng bấm không phải lúc nào người thua cũng nhận cùng một loại lỗi. Chi tiết các lớp bảo vệ nằm ở [bài giữ chỗ](../11-trong-tam-de-tai/giu-cho-va-xung-dot.md).

## 10. Confirm ghi gì, và vì sao vẫn cần database kiểm trùng?

Khi An bấm Confirm, backend kiểm hold còn hợp lệ, thuộc đúng người và các điều kiện thời gian còn đúng. Sau đó nó ghi booking vào PostgreSQL.

Database có quy tắc cấm hai booking đã xác nhận của cùng gia sư giao giờ, và quy tắc tương tự cho học viên. Đây là **constraint**, nghĩa là ràng buộc do database kiểm. Nếu code phía trên bỏ sót một trường hợp, database vẫn có thể từ chối dữ liệu vi phạm quy tắc này.

Booking và một bản ghi sự kiện cần gửi được lưu trong cùng **transaction**. Hiểu transaction là “nhóm thay đổi phải được chốt cùng nhau”: hoặc ghi nhận cả nhóm, hoặc hoàn tác nhóm khi thất bại. Nó không phải nhóm bao gồm mọi thao tác trên mọi service; ở đây đang nói transaction trong database Scheduling.

Tại sao còn ghi sự kiện? Vì Notification cần biết booking thành công để tạo thông báo và lịch nhắc. Nếu chỉ ghi booking rồi gửi tin qua mạng ngay, có thể booking đã lưu nhưng mạng hỏng khiến tin không đến. Vì vậy Scheduling lưu trước việc “cần gửi sự kiện này” vào bảng gọi là **outbox**.

## 11. Sau khi booking thành công, việc nhắc được chuẩn bị thế nào?

Một thành phần chạy nền tên `OutboxPublisher` đọc các sự kiện chưa gửi trong outbox và gửi tới **RabbitMQ**. RabbitMQ là hệ thống chuyển thông điệp giữa các ứng dụng. Nó không tính giờ trống và không thay database booking.

Notification nhận sự kiện `BookingConfirmed`. Có thể đọc tên đó thành câu “một booking đã được xác nhận”. Từ sự kiện, Notification tạo thông báo và lịch nhắc cho người nhận.

Ví dụ buổi học bắt đầu lúc 19:00. Chính sách hiện tại nhắc trước một giờ, nên thời điểm cần nhắc là 18:00. Lịch nhắc được ghi vào database Notification; An đóng trang web không xóa lịch nhắc này.

**Worker** là đoạn chương trình chạy nền cùng ứng dụng, không cần chờ người dùng bấm nút. `ReminderWorker` kiểm database để tìm lịch nhắc đã tới hạn rồi gửi email. Sau mỗi lượt xử lý, nó nghỉ 15 giây rồi tiếp tục. Vì còn thời gian xử lý và chờ mạng, đây không phải lời hứa email luôn được gửi đúng 18:00:00.

Đề bài dùng từ Cron. Trong dự án hiện tại, cơ chế thực tế là worker kiểm định kỳ, không phải một biểu thức cron như “chạy vào phút thứ 0 mỗi giờ”. Cả hai đều phục vụ công việc theo thời gian, nhưng cách hoạt động khác nhau; báo cáo nên gọi đúng cách đang dùng.

## 12. Nếu An hủy buổi học hoặc email gửi lỗi thì sao?

Khi booking bị hủy, hệ thống phát sự kiện hủy để Notification cập nhật. Trước lúc gửi, sender còn đọc lại trạng thái buổi học và cài đặt nhận email. Việc đọc lại tránh chỉ tin vào thông tin đã lưu từ lúc đặt.

Nếu tài khoản không cho phép email reminders hoặc buổi đã hủy, hệ thống không tiếp tục gửi như một nhắc lịch bình thường. Nếu gửi thất bại do sự cố, worker lưu lần thử lỗi và hẹn thử lại sau một khoảng chờ tăng dần, tối đa theo số lần được code cho phép.

**Retry** nghĩa là thử lại sau lỗi. Retry hữu ích nhưng không bảo đảm không bao giờ gửi trùng: nếu phía gửi đã nhận email, còn ứng dụng chết trước khi ghi “đã gửi”, lần khôi phục có thể gửi lại. Hiểu giới hạn này giúp tránh viết báo cáo rằng hệ thống bảo đảm gửi chính xác một lần trong mọi tình huống.

Chi tiết trạng thái Pending/Processing/Sent, khóa hàng và khoảng chờ retry được giải thích từng bước ở [bài nhắc lịch](../11-trong-tam-de-tai/nhac-lich-va-tac-vu-nen.md).

## 13. Docker Compose liên quan gì đến tất cả những phần trên?

Đến đây đã có frontend, Gateway, năm service, các database, Redis và RabbitMQ. Chúng đều cần được chạy và biết cách kết nối với nhau. Không thể chỉ mở trang React rồi coi như backend cũng tự xuất hiện.

**Docker image** là gói phần mềm đã chuẩn bị để chạy. **Container** là một lần chạy từ gói ấy. **Docker Compose** đọc các khai báo trong file cấu hình để dựng/chạy nhiều container cùng mạng và gắn cấu hình cần thiết.

Trong TutorMatching, `compose.yaml` là cấu hình nền; `compose.ha.yaml` bổ sung cách chạy qua bộ phân phối traffic và ba bản Scheduling. Mỗi bản chạy Scheduling được gọi là một **replica**. Ba replica có bộ nhớ riêng, vì thế phải phối hợp qua Redis/database; một biến trong code của replica này không tự đồng bộ sang replica kia.

Compose đáp ứng nhu cầu chạy hệ thống cục bộ để demo. Nhưng việc container đã chạy chưa chứng minh mọi nghiệp vụ đúng. Ví dụ trang mở được vẫn có thể gặp lỗi gửi email; kiểm tra khởi động và kiểm tra chức năng là hai việc khác nhau.

## 14. Đọc code từ đâu sau khi hiểu câu chuyện?

Không cần mở mọi file cùng lúc. Những file dưới đây ứng với từng đoạn vừa giải thích:

| Muốn hiểu đoạn nào trong câu chuyện? | File chính | Tìm gì trong file? |
|---|---|---|
| Tìm giờ phù hợp | [SearchCompositionService.cs](<../../../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs>) | `SearchAsync` hỏi các nguồn; `SlotComposer` tạo/lọc giờ |
| Nhận yêu cầu giữ và xác nhận | [BookingEndpoints.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs>) | Khai báo route/quyền rồi gọi `Bookings/Application/CreateHoldAsync.cs` hoặc `ConfirmAsync.cs` để kiểm tra và xử lý |
| Tạo các khóa hold | [RedisBookingHoldStore.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs>) | TTL và `BuildLockKeys` |
| Biến sự kiện thành lịch nhắc | [BookingEventProjector.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Application/BookingEventProjector.cs>) | `AddConfirmedAsync` và thời điểm trước một giờ |
| Gửi nhắc tới hạn | [ReminderWorker.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Workers/ReminderWorker.cs>) | Vòng lặp, lấy công việc đến hạn và `DeliverAsync` |

Đây là bản đồ nối lời giải thích với code, không phải yêu cầu tự đọc code để tìm phần giải thích còn thiếu. Khi gặp `AddSingleton`, `AddScoped` trong Program.cs, đọc tiếp [bài đăng ký service](../01-kien-truc/dang-ky-service-va-di.md): bài đó giải thích cách các công cụ trong câu chuyện được tạo ra và đưa cho handler sử dụng.
