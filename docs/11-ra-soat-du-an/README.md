# Rà soát chức năng TutorMatching — 29/11/2026

Tiến độ thực hiện sau báo cáo: [bản Docker và hai bản sửa đầu tiên](tien-do-sua-loi.md).

Báo cáo này liệt kê lỗi và phần cần hoàn thiện trong **mã ứng dụng hiện tại**, bao gồm thay đổi ghép cặp đang làm dở trên Git. Mỗi mục nói rõ người dùng gặp gì, liên quan phần nào và cần sửa gì; không phải bài tập.

## Phạm vi và cách đọc

Ứng dụng được kiểm tra tại `C:/Users/minht/.codex/worktrees/main-integration/TutorMatching`, nhánh `fix/schedule-aware-matching`, nền commit `90a0241` và các thay đổi chưa commit. Workspace đang mở chứa bộ tài liệu. Không dùng bản mã cũ ở worktree tài liệu để kết luận về ứng dụng mới.

Đã đối chiếu frontend React, Gateway, Identity, Tutor, Student, Scheduling, Notification, các lớp dùng chung, kiểm thử và cấu hình vận hành. Đã chạy sáu ứng dụng .NET với PostgreSQL, Redis, RabbitMQ và Mailpit riêng; tạo hai học viên, hai gia sư qua luồng đăng ký/xác minh thật. Email chỉ đi vào Mailpit cục bộ.

- **Chạy thật:** có kết quả HTTP hoặc kiểm thử tái hiện; xem [bằng chứng](bang-chung.json).
- **Mã nguồn:** xác định từ nhánh xử lý, kiểu dữ liệu hoặc thiếu thành phần; chưa tái hiện tất cả bằng trình duyệt.
- **Cải thiện:** giới hạn thiết kế hoặc nhu cầu sản phẩm, không tự động coi là lỗi.
- **P1:** nên sửa trước vì ảnh hưởng luồng chính hoặc quyền truy cập. **P2:** cần xử lý tiếp để tránh sai dữ liệu, trải nghiệm khó hiểu hoặc vấn đề khi tăng tải. **P3:** hoàn thiện sản phẩm/vận hành.

Đây không phải chứng nhận không còn lỗi. Chưa chạy đầy đủ bộ E2E trình duyệt, kiểm tra thiết bị di động, tải lớn, kiểm thử xâm nhập hay phục hồi thảm họa. Các nhận xét hiệu năng bên dưới là phân tích mã, không phải kết quả benchmark.

## Những luồng đã xác nhận hoạt động

Đăng ký → nhận email cục bộ → xác minh → đăng nhập; tạo hồ sơ; khai báo môn dạy/lịch rảnh; giữ chỗ → xác nhận → hủy; đăng ký/rút khóa học; gửi tin nhắn; phát sinh thông báo qua RabbitMQ đều chạy được trong kịch bản đã thử.

Ghép cặp mới đã loại giờ trùng booking của học viên và phiên học của khóa đã đăng ký. Đặt chỗ trực tiếp vào phiên học đang trùng bị từ chối `422`. Tìm gia sư theo tên chạy được trên PostgreSQL thật. Người ngoài đọc booking hoặc hội thoại của người khác nhận `404`. Gửi lại xác nhận booking hoặc tin nhắn cùng khóa chống trùng không tạo thao tác mới trong kịch bản thử.

Không nên kết luận “hệ thống không chống trùng lịch” hoặc “tất cả thông báo đều hỏng”: các phần trên đang hoạt động; lỗi cụ thể nằm ở các trường hợp dưới đây.

## Danh sách ưu tiên

| Mã | Mức | Vấn đề | Căn cứ |
|---|---|---|---|
| 01 | P1 | Thông báo booking không nhận diện được chưa đọc | Chạy thật + mã |
| 02 | P1 | Giữ chỗ chặn nhầm buổi học liền kề | Chạy thật + mã |
| 03 | P1 | Nội dung hồ sơ hợp lệ với UI nhưng lưu lỗi 500 | Chạy thật + mã |
| 04 | P1 | Nhiều đầu vào sai làm API lỗi 500 | Chạy thật |
| 05 | P1 | “Phù hợp lịch” chưa biết thời khóa biểu ngoài hệ thống | Thiếu chức năng |
| 06 | P1 | Có API tạo/sửa khóa học nhưng thiếu giao diện | Thiếu chức năng |
| 07 | P1 có điều kiện | API nội bộ đọc hồ sơ chưa giới hạn đúng bên gọi | Chạy thật; chỉ mạng nội bộ |
| 08 | P2 | Kết quả tìm giờ chưa xét chỗ đang được giữ | Mã nguồn |
| 09 | P2 | Có thể xác nhận hold sau giờ bắt đầu | Mã nguồn |
| 10 | P2 | Tìm kiếm tổng chỉ tìm trong 100 gia sư đầu | Mã nguồn |
| 11 | P2 | Ghép cặp chưa dùng mục tiêu/trình độ/sở thích | Cải thiện |
| 12 | P2 | Ghép cặp quét toàn bộ ứng viên trước phân trang | Cải thiện hiệu năng |
| 13 | P2 | Cho tạo khóa học có toàn bộ phiên trong quá khứ | Chạy thật |
| 14 | P2 | Sửa khóa học thiếu kiểm tra phiên bản từ người dùng | Mã nguồn |
| 15 | P2 | Chấp nhận môn quan tâm không tồn tại | Chạy thật |
| 16 | P2 | Múi giờ không được kiểm tra và dùng nhất quán | Chạy thật + mã |
| 17 | P2 | Tên trong chat không theo hồ sơ đã sửa | Chạy thật |
| 18 | P2 | Lịch khóa học mặc định quay về phiên cũ nhất | Mã nguồn |
| 19 | P2 | Phiên học qua nửa đêm không tách sang ngày sau | Mã nguồn |
| 20 | P2 | Thông báo cũ bị giới hạn, thiếu thao tác xem tiếp | Mã nguồn |
| 21 | P2 | Thông báo xác nhận đến muộn có thể đứng sau thông báo hủy | Mã nguồn |
| 22 | P2 | Nhắc lịch khóa học giới hạn 1.000 phiên mỗi cửa sổ | Mã nguồn |
| 23 | P2 | Khóa Redis toàn cục làm thao tác không liên quan chặn nhau | Mã nguồn |
| 24 | P2 | Thu hồi phiên chưa vô hiệu hóa ngay access token | Chạy thật; giới hạn thiết kế |
| 25 | P2 | Refresh nhiều tab có nguy cơ làm mất phiên | Mã nguồn; cần thử đa tab |
| 26 | P2 | Rate limit cần hoàn thiện khi chạy sau proxy/nhiều replica | Mã nguồn |
| 27 | P3 | “Top Performing Courses” dùng ID cố định | Mã nguồn |
| 28 | P3 | Thiếu chức năng cập nhật ảnh gia sư trên giao diện | Thiếu chức năng |
| 29 | P3 | Quản trị và xử lý sau buổi học chưa hoàn chỉnh | Thiếu chức năng/cần chốt phạm vi |
| 30 | P2 | Kiểm thử có thể báo xanh dù bỏ qua tích hợp hoặc sai hợp đồng | Chạy thật + mã |

Tra đường dẫn và dòng cụ thể tại [vị trí mã nguồn đối chiếu](vi-tri-ma-nguon.md).

## Giải thích chi tiết

### 01. Thông báo booking: có dữ liệu nhưng trạng thái chưa đọc bị hỏng

**Hiện tượng:** API thật trả `status: 0`; frontend lại so sánh với chuỗi `'Unread'`. Thông báo có thể xuất hiện nhưng không được tô chưa đọc, bộ đếm bỏ sót và bấm vào không gọi đánh dấu đã đọc do điều kiện trả về sớm. API đánh dấu đã đọc tự nó vẫn hoạt động, trả `204`.

**Ở đâu:** `NotificationEndpoints.cs` trả thẳng enum `item.Status`; `GatewayClient.ts` khai báo kiểu chuỗi; `TutorRoutes.tsx`, `StudentRoutes.tsx`, `NotificationDropdown.tsx` kiểm tra `'Unread'`. Thông báo khóa học trả chuỗi đúng nên cần phân biệt với thông báo booking.

**Cần sửa:** thống nhất JSON trạng thái ở API/client, bổ sung test dùng response thật. Tiêu chí: booking mới tăng số chưa đọc; mở thông báo đổi trạng thái và tải lại vẫn giữ đã đọc. Bằng chứng: `NOTIFICATION_STATUS`.

### 02. Giữ chỗ chặn nhầm giờ liền kề

**Ví dụ đã chạy:** giữ gia sư từ `12:00–13:00 UTC`; học viên khác giữ `13:00–14:00` cùng gia sư nhận `409`, dù hai khoảng chỉ tiếp giáp. Đây là chặn nhầm, không phải lịch trùng.

**Nguyên nhân:** `RedisBookingHoldStore.cs`, phần tạo khóa, lấy ba mốc `start−30 phút`, `start`, `start+30 phút`. Hai ca liền nhau vẫn có một khóa chung. Cơ chế khóa cho cả tutor và student cũng có thể tạo chặn thừa tương tự.

**Cần sửa:** khóa những đơn vị thời gian thật sự bị chiếm hoặc kiểm tra giao nhau nguyên tử trong Redis. Khoảng thời gian phải có nghĩa `[bắt đầu, kết thúc)`: kết thúc lúc 13 giờ cho phép ca mới bắt đầu lúc 13 giờ. Bổ sung test ca trùng, lệch 30 phút, liền kề và khác người. Bằng chứng: `ADJACENT_HOLD`.

### 03. Ô giới thiệu gia sư cho nhập nhiều hơn backend cho phép

**Ví dụ:** `TutorRoutes.tsx` đặt `maxLength={4000}` nhưng domain giới hạn bio 2.000 ký tự. Gửi 2.500 ký tự nhận `500`. Người dùng làm đúng theo khả năng ô nhập mà vẫn không lưu được.

**Cần sửa:** chọn một giới hạn thống nhất, hiển thị số ký tự, kiểm tra phía API và trả lỗi trường cụ thể thay vì lỗi server. Bằng chứng: `BIO_2500`.

### 04. Validation đầu vào chưa bao phủ các endpoint

Đã tái hiện bốn trường hợp ngoài bio: giữ chỗ ở phút `:15` thay vì lưới nửa giờ; tiêu đề khóa học 200 ký tự vượt cột 160; avatar gia sư dài hơn cột 500; login với `email: null`. Tất cả nhận `500` thay vì lỗi đầu vào `400`/`422` có giải thích.

**Ở đâu:** `BookingEndpoints.cs`/`TimeSlot.Create`, `CourseEndpoints.cs`/mapping cơ sở dữ liệu, `TutorEndpoints.cs`/mapping avatar, `AuthEndpoints.cs` xử lý email. Không có bằng chứng rằng UI gia sư hiện cho tải avatar dài; đây là lỗi kiểm tra của API.

**Cần sửa:** kiểm tra null, độ dài, định dạng và quy tắc thời gian trước domain/database; thống nhất phản hồi lỗi để UI gắn vào đúng trường. Bằng chứng: `INVALID_GRID`, `COURSE_TITLE_200`, `AVATAR_600`, `EMPTY_LOGIN`.

### 05. “Phù hợp thời khóa biểu” chưa bao gồm lịch học bên ngoài

**Hiện có:** `SearchComposition.cs` đối chiếu booking và khóa học trong TutorMatching. Phần này đã kiểm chứng hoạt động sau thay đổi ghép cặp.

**Còn thiếu:** học viên chưa có mô hình và màn hình nhập giờ bận, lịch học ở trường, lịch lặp hằng tuần hoặc ngày ngoại lệ. Ví dụ học viên học trên trường thứ Hai 8–10 giờ nhưng chưa có booking nào trong TutorMatching thì hệ thống không biết khoảng đó bận.

**Cần bổ sung:** lịch bận của học viên, hỗ trợ lặp theo tuần và phạm vi ngày; hợp nhất các khoảng bận với booking/course khi tìm và khi xác nhận. Trước khi có chức năng này, nhãn nên giải thích rõ “không trùng lịch học đã có trên TutorMatching”. Không thể sửa bằng cách chỉ đổi phép lọc khi dữ liệu lịch chưa tồn tại.

### 06. Gia sư chưa tự tạo/sửa khóa học qua giao diện

**Hiện có:** `CourseEndpoints.cs` có `PUT /api/v1/courses/{id}` tạo/cập nhật tiêu đề, mô tả, sức chứa, các phiên học. API tạo khóa học đã chạy thành công.

**Còn thiếu:** `MyCourses.tsx` và các route tutor chủ yếu xem khóa, xem chi tiết và thay đổi trạng thái; `GatewayClient.ts` chưa nối form tạo/sửa khóa học. Người dùng bình thường không thể sử dụng API bằng thao tác trên sản phẩm.

**Cần bổ sung:** nút tạo, form sửa, quản lý danh sách phiên, kiểm tra trùng, xem lỗi từng phiên và xử lý khóa đã có người đăng ký. Đây là chức năng thiếu, không phải API không tồn tại.

### 07. API nội bộ đọc hồ sơ học viên cần giới hạn bên gọi

**Đã thử:** token học viên B gọi trực tiếp Student service `/internal/v1/students/by-user/{A}` đọc được hồ sơ A, trả `200`. Cùng đường dẫn qua gateway trả `404`.

**Ý nghĩa:** không có bằng chứng lộ endpoint này qua public gateway. Tuy nhiên, khi service port được mở hoặc có caller trong mạng nội bộ, điều kiện “đã đăng nhập” chưa đủ để phân biệt người dùng với dịch vụ được tin cậy.

**Cần sửa:** service token với scope phù hợp hoặc kiểm tra quyền quan hệ/ownership theo đúng nghiệp vụ. Đối chiếu `StudentEndpoints.cs` và cơ chế service token đã có ở `AccountDirectoryClient.cs`. Bằng chứng: `INTERNAL_OTHER_STUDENT`, `public internal blocked`. Ưu tiên P1 nếu service port có thể tiếp cận ngoài mạng tin cậy.

### 08. Tìm giờ chưa loại chỗ đang được người khác giữ

`SearchComposition.cs` nhận booking đã xác nhận và lịch khóa học, chưa nhận khoảng giữ chỗ trong Redis. Vì vậy một ô giờ có thể vẫn được gợi ý trong vài phút người khác đang ở màn hình xác nhận; đến bước giữ mới bị báo xung đột.

**Cần cải thiện:** đưa trạng thái giữ vào phép tính hoặc hiển thị “đang được giữ” và cập nhật khi hết hạn. Vẫn phải kiểm tra nguyên tử ở thao tác giữ vì kết quả tìm kiếm luôn có thể cũ. Probe `SEARCH_WHILE_HELD` chỉ ghi nhận HTTP `200`, chưa chứng minh nội dung slot; kết luận này dựa vào đường dữ liệu trong mã.

### 09. Thiếu kiểm tra giờ bắt đầu tại bước xác nhận

`CreateHold` kiểm tra giờ tương lai nhưng `ConfirmAsync` chỉ kiểm tra hold còn hiệu lực, availability và xung đột. `Booking.ConfirmFromHold` cũng không từ chối giờ đã bắt đầu; endpoint kiểm tra availability ở Tutor không đối chiếu thời gian hiện tại.

**Kịch bản từ mã:** giữ lúc 11:59 cho ca 12:00, đến 12:01 xác nhận khi hold chưa hết hạn. Hệ thống có thể tạo booking đã bắt đầu. Chưa chạy kịch bản chờ qua mốc giờ này.

**Cần sửa:** kiểm tra lại thời gian ngay trước xác nhận; xác định có yêu cầu đặt trước tối thiểu bao nhiêu phút. Không chỉ dựa vào kiểm tra lúc tạo hold.

### 10. Ô tìm kiếm tổng bỏ sót gia sư ngoài 100 kết quả đầu

`GlobalSearch.tsx` gọi `searchTutors(undefined, 1, 100)`, sau đó lọc tên tại trình duyệt. Người dùng gõ đúng tên gia sư ở trang sau vẫn không thấy. Đây là luồng khác với trang Find Tutors đã được sửa truy vấn theo tên ở server.

**Cần sửa:** truyền từ khóa xuống API, có phân trang/giới hạn theo loại kết quả. Tránh tải lại toàn bộ courses, bookings và subjects sau mỗi lần thay đổi từ khóa.

### 11. Ghép cặp mới chủ yếu là lọc điều kiện, chưa cá nhân hóa sâu

Môn học, thời gian và thứ tự sắp xếp đã có. Tuy nhiên, mục tiêu học, môn quan tâm, mức độ ưu tiên và trình độ chưa hình thành điểm phù hợp trong `SearchComposition.cs`.

**Ví dụ:** hai học viên cùng chọn môn và cùng rảnh nhưng một người mới bắt đầu, người kia cần nâng cao vẫn có thể nhận cùng thứ tự kết quả. Đây là cơ hội cải thiện, không phải cam kết hiện có bị hỏng.

**Cần làm:** tách điều kiện bắt buộc như không trùng lịch khỏi điểm ưu tiên; xác định dữ liệu nào đã có và dữ liệu nào cần thêm. Hiển thị lý do “phù hợp vì…” dựa trên dữ liệu thật, tránh điểm số tùy ý.

### 12. Ghép cặp đúng hơn nhưng chi phí tăng theo toàn bộ tập ứng viên

`SearchComposition.cs` lấy các trang ứng viên rồi tính slot, lọc và phân trang cuối cùng. Cách này sửa lỗi lọc sau phân trang, nhưng yêu cầu trang đầu vẫn có thể xử lý rất nhiều gia sư và lịch.

**Cần cải thiện:** đo thời gian theo số gia sư/khoảng lịch, đẩy điều kiện thích hợp xuống truy vấn, tái sử dụng lịch bận của học viên trong một request, giới hạn cửa sổ dữ liệu và cân nhắc read model tìm kiếm. Chưa đo tải nên chưa kết luận hiện tại chắc chắn chậm ở số lượng cụ thể.

### 13. Tạo được khóa học đã kết thúc

`CourseEndpoints.cs` kiểm tra thứ tự đầu/cuối và trùng phiên, nhưng khóa mới không bị từ chối khi mọi phiên đã ở quá khứ. API thử trả `200`; đăng ký lại có điều kiện từ chối khóa đã bắt đầu. Kết quả là tạo ra khóa không sử dụng được theo luồng đăng ký hiện tại.

**Cần sửa:** yêu cầu phiên tương lai khi tạo khóa công khai. Nếu cần nhập lịch sử thì nên có luồng riêng với trạng thái phù hợp. Bằng chứng: `PAST_COURSE`.

### 14. Sửa khóa học chưa bảo vệ dữ liệu từ form cũ

`CourseInput` không mang `Version`, dù course có phiên bản và API đổi trạng thái có dùng phiên bản. Hai tab mở cùng khóa: tab B lưu trước; tab A lưu dữ liệu cũ sau có thể ghi đè thay đổi của B.

Transaction và kiểm tra concurrency tại DB không tự phát hiện một form được mở từ lâu nếu request sau tải lại phiên bản mới trước khi ghi.

**Cần sửa:** gửi phiên bản đã đọc hoặc `If-Match`, so sánh trước cập nhật và trả `409`/`412` khi dữ liệu đã đổi. Rà tương tự các form hồ sơ đang không gửi phiên bản. Đây là phân tích mã, chưa chạy thử ghi đè hai tab.

### 15. Lưu được môn quan tâm không có trong danh mục

Gửi UUID không tồn tại vào `/students/me/interests` vẫn nhận `204`. `ReplaceInterestsAsync` chưa xác nhận các ID với danh mục môn. Dữ liệu có thể lưu nhưng không hiển thị được tên, gây lỗi khi dùng cho gợi ý.

**Cần sửa:** kiểm tra danh mục hợp lệ, phân biệt “môn không tồn tại” với “dịch vụ danh mục đang lỗi”; không âm thầm nhận dữ liệu sai. Bằng chứng: `UNKNOWN_INTEREST`.

### 16. Múi giờ chưa nhất quán

API nhận `Not/AZone` và trả `200`. Trong khi đó, một số trang cố định `Asia/Ho_Chi_Minh`; `CourseCalendar.tsx` có danh sách bảy múi giờ với offset cố định và fallback +07:00.

**Hậu quả:** trường timezone trong hồ sơ chưa bảo đảm toàn bộ lịch, booking và thông báo dùng cùng cách hiển thị. Một timezone được lưu không đồng nghĩa sản phẩm hỗ trợ đúng timezone đó.

**Cần sửa:** xác thực định danh múi giờ, dùng một nguồn timezone của người dùng và helper định dạng chung. Nếu chỉ hỗ trợ Việt Nam thì giới hạn rõ lựa chọn. Bằng chứng: `INVALID_TIMEZONE`; chưa thử DST trên UI.

### 17. Tên trong chat không theo tên hồ sơ mới

Đổi hồ sơ học viên thành `Student renamed`, sau đó tạo chat; phía gia sư vẫn nhận `peerName: Audit student-a`. `ConversationEndpoints.cs` lấy tên tài khoản Identity và lưu tên vào hội thoại, trong khi tên hồ sơ được sửa ở Student service.

**Cần sửa:** chọn nguồn tên hiển thị thống nhất và có cách cập nhật tên hội thoại hoặc tra cứu hiện tại. Bằng chứng: `CHAT_PROFILE_NAME`. Không phát hiện người ngoài đọc được chat: probe đó trả `404` đúng.

### 18. Lịch khóa học mở ở tuần của phiên cũ nhất

`CourseCalendar.tsx::calendarWeek` sắp xếp toàn bộ sessions rồi lấy phiên đầu tiên làm mốc, thay vì tuần hiện tại hoặc phiên sắp tới. Khi còn khóa lịch sử, người dùng có thể phải chuyển nhiều tuần mới thấy buổi sắp học.

**Cần sửa:** lịch cá nhân mặc định tuần hiện tại; lịch chi tiết một khóa có thể dùng tuần đầu của khóa theo ngữ cảnh. Thêm thao tác về hôm nay và kiểm tra dữ liệu chứa cả phiên cũ/mới.

### 19. Phiên qua nửa đêm chỉ xuất hiện trong ngày bắt đầu

`CourseCalendar.tsx` chọn event theo `startAtUtc` nằm trong ngày. Một phiên từ 23:30 đến 00:30 hôm sau không được chia thành hai phần theo hai cột ngày, dù API khóa học không cấm loại phiên này.

**Cần sửa:** chọn event giao với ngày đang vẽ và cắt khoảng hiển thị tại biên ngày. Dùng timezone đang chọn để xác định biên. Chưa chụp kiểm chứng giao diện trường hợp này.

### 20. Thiếu cách xem thông báo cũ đầy đủ

`GatewayClient.ts::listNotifications` cố định trang 1, 100 bản ghi rồi hợp nhất các nguồn thông báo. Các trang thông báo chưa có cơ chế tải trang tiếp theo. Người có lịch sử dài không truy cập đầy đủ thông báo cũ qua UI.

**Cần sửa:** phân trang/cursor nhất quán cho dữ liệu hợp nhất, có “xem thêm”; tính số chưa đọc riêng với số item xem trước. Không suy ra tổng chưa đọc của toàn tài khoản từ vài thông báo trong dropdown.

### 21. Sự kiện đến sai thứ tự làm thông báo gây hiểu nhầm

`BookingEventProjector.cs::AddConfirmedAsync` có kiểm tra đã nhận hủy để tránh tạo reminder, nhưng vẫn thêm thông báo “Booking confirmed” với thời gian xử lý hiện tại.

**Kịch bản:** sự kiện hủy được xử lý trước; xác nhận đến muộn sau đó. Người dùng có thể thấy xác nhận như cập nhật mới nhất của booking đã hủy. Chống gửi trùng theo event ID không giải quyết việc hai loại sự kiện đến ngược thứ tự.

**Cần sửa:** dùng thời gian/phiên bản nghiệp vụ hoặc đối chiếu trạng thái cuối khi trình bày; không để thông báo đến muộn gợi ý rằng booking hoạt động trở lại. Chưa tạo thử sự kiện đảo thứ tự ở đợt audit này.

### 22. Nhắc lịch khóa học có giới hạn cứng 1.000 phiên

Endpoint nội bộ trong `CourseEndpoints.cs` dùng `Take(1000)` trước khi mở rộng người nhận. `CourseReminderSync.cs` hỏi cửa sổ từ hiện tại đến một giờ tới mỗi 30 giây, chưa phân trang.

**Kịch bản rủi ro:** trên 1.000 phiên cùng bắt đầu trong một thời điểm; các lần polling tiếp tục lấy nhóm đầu, nhóm còn lại có thể qua giờ mà chưa được lập reminder. Đây là giới hạn từ mã, chưa tạo dữ liệu tải lớn để đo.

**Cần sửa:** cursor/phân trang ổn định hoặc hàng đợi lịch nhắc bền vững; đo số phiên được phát hiện, còn chờ và quá hạn.

### 23. Khóa ghi lịch toàn cục tạo điểm nghẽn

`ScheduleWriteLock.cs` dùng một khóa Redis `tutormatching:schedule-write:v1` cho các thao tác ghi booking/course. Hai cặp học viên–gia sư hoàn toàn khác nhau vẫn tranh cùng khóa; request không lấy được khóa nhận `503` ngay.

**Ý nghĩa:** khóa đang giúp tuần tự hóa kiểm tra chéo dịch vụ, nhưng mức tuần tự hóa quá rộng. Không nên xóa khóa đơn giản vì có thể làm trở lại lỗi đua dữ liệu.

**Cần cải thiện:** thiết kế khóa theo các tài nguyên bị ảnh hưởng, thứ tự lấy khóa tránh deadlock, rồi kiểm thử đồng thời cả booking–booking và booking–course. Chưa benchmark thông lượng.

### 24. Thu hồi refresh session chưa chặn access token đang sống

Sau thao tác thu hồi, dùng lại access token cũ gọi bookings vẫn được `200`. Đây là hệ quả của xác thực JWT độc lập cho tới lúc token hết hạn, không đồng nghĩa refresh token cũ vẫn đổi được token mới.

**Cần chốt hành vi sản phẩm:** nếu logout/khóa tài khoản phải có hiệu lực ngay thì bổ sung session version hoặc kiểm tra thu hồi tại các hành động cần thiết. Nếu chấp nhận cửa sổ access token còn sống thì tài liệu và UI phải mô tả đúng. Bằng chứng: `ACCESS_AFTER_LOGOUT`; mã `expected: 401` trong probe là tiêu chí mong muốn của audit, không phải hợp đồng hiện có đã được chứng minh.

### 25. Refresh token giữa nhiều tab chưa được phối hợp

`GatewayClient.ts` dùng `refreshInFlight` để gộp refresh trong một instance. `browserSession.ts` có lưu phiên dùng chung giữa tab, nhưng promise trên không đồng bộ giữa các tab. Backend lại xoay refresh token và thu hồi khi phát hiện dùng lại.

**Rủi ro:** hai tab cùng refresh token cũ; request thứ hai có thể bị xem là replay và ảnh hưởng phiên vừa đổi. Đây là khả năng từ cách ghép client/server, chưa chạy bài thử nhiều tab.

**Cần cải thiện:** khóa refresh giữa tab bằng cơ chế trình duyệt, đồng bộ kết quả đổi token; vẫn giữ bảo vệ phát hiện token bị dùng lại phía server.

### 26. Rate limit chưa phù hợp đầy đủ với proxy và nhiều instance

`ServiceDefaultsExtensions.cs` đặt auth limit 120 request/phút theo `RemoteIpAddress`, bộ đếm trong từng process. Chưa thấy cấu hình xử lý forwarded headers tương ứng trong pipeline được rà.

**Rủi ro triển khai:** sau proxy, nhiều người có thể bị tính chung IP proxy; nhiều replica lại có các bộ đếm riêng. Chưa có kết quả tấn công brute force để kết luận mức độ khai thác.

**Cần cải thiện:** cấu hình đúng trusted proxy, phối hợp giới hạn theo IP và tài khoản với bộ đếm dùng chung khi cần. Không tin tùy ý header IP do client gửi.

### 27. “Top Performing Courses” chưa dựa trên hiệu quả thật

`StudentRoutes.tsx` phía học viên lấy bốn ID cố định: `css-designers`, `design-foundations`, `composition`, `color`. Khóa mới có nhiều người học hơn chưa chắc xuất hiện; bỏ dữ liệu mẫu có thể làm mục này rỗng. Phía tutor có logic khác, không nên gom cả hai thành một lỗi.

**Cần sửa:** nếu muốn xếp hạng thì định nghĩa chỉ số và truy vấn thật; nếu là danh sách biên tập thì đổi nhãn và quản lý danh sách nổi bật có chủ đích.

### 28. Hồ sơ gia sư chưa có thao tác đổi ảnh

`TutorRoutes.tsx` giữ giá trị avatar từ hồ sơ và gửi lại khi lưu, nhưng form onboarding chưa có điều khiển chọn ảnh/URL tương ứng. API có trường avatar không có nghĩa người dùng đã có chức năng cập nhật ảnh.

**Cần bổ sung:** chọn ảnh, xem trước, giới hạn dung lượng/định dạng, lưu đường dẫn phù hợp giới hạn backend; đồng bộ avatar tại danh sách gia sư, hồ sơ và chat. Không lưu data URL dài vào cột URL 500 ký tự.

### 29. Còn thiếu các bước nghiệp vụ sau khi đặt học và quản trị

Trong phạm vi source được rà, đặt/hủy và vòng đời khóa học đã có; chưa thấy luồng hoàn chỉnh cho đổi lịch có xác nhận hai bên, điểm danh/no-show, phản hồi sau buổi học, báo cáo vấn đề và xử lý bởi quản trị. Domain có khái niệm Admin/Disabled nhưng chưa thấy giao diện quản trị tương ứng để người vận hành xử lý xuyên suốt.

Đây là **danh sách cần chốt phạm vi sản phẩm**, không phải tất cả đều bắt buộc với phiên bản hiện tại. Nên ưu tiên đổi lịch và xử lý vấn đề sau booking nếu mục tiêu là sử dụng thực tế. Không gắn nút giả hoặc tự hiển thị “hoàn thành” như bằng chứng buổi học đã diễn ra.

### 30. Kiểm thử đang bỏ sót vấn đề xuyên frontend–backend

**Hai trường hợp cụ thể:** test UI thông báo mock `status: 'Unread'` nên không phát hiện API thực trả số; `RedisBookingHoldStoreIntegrationTests.cs` tự `return` khi thiếu `TEST_REDIS_CONNECTION`, khiến bài test được tính thành pass dù không chạm Redis. Một số integration test database có điều kiện môi trường tương tự.

**Cần sửa:** đánh dấu skip rõ hoặc fail trong job tích hợp bắt buộc; tạo môi trường riêng trong CI; dùng response thật/schema chung cho contract test. Test Redis có `FLUSHDB`, vì vậy chỉ được nối Redis dùng riêng cho test.

Trong đợt này đã dùng Redis và PostgreSQL riêng để chạy kiểm thử tích hợp. Lần chạy solution đầu có một lỗi do lệnh `FLUSHDB` cần `allowAdmin=true`; cấu hình lại Redis test và chạy lại Scheduling thì 15/15 đạt. Không giấu lần thất bại này và không coi đó là lỗi nghiệp vụ của ứng dụng.

## Kết quả kiểm chứng và giới hạn

| Hạng mục | Kết quả |
|---|---|
| Frontend Vitest | 109/109 đạt, 15 file |
| Frontend TypeScript + Vite build | Thành công |
| Backend Architecture / BuildingBlocks / Student / Gateway | 7 / 15 / 5 / 8 đạt |
| Backend Identity / Notification / Tutor | 21 / 12 / 6 đạt |
| Backend Scheduling | 15 đạt sau cấu hình lại Redis test như trên |
| Tổng backend | 89 test đạt, tổng hợp lần chạy solution và lần chạy lại Scheduling |
| Probe HTTP nghiệp vụ | 56 bản ghi; gồm cả tình huống cố ý gây lỗi, không phải 56 test đạt |

File bằng chứng chỉ chứa tên tình huống, HTTP status và một số giá trị quan sát; không chứa password/token. Trường `matches` chỉ so mã HTTP với kỳ vọng của script. Ví dụ chat trả `200` vẫn sai tên, còn thông báo trả `200` vẫn sai kiểu trạng thái; vì thế không được dùng tổng `matches` để kết luận nghiệp vụ đúng.

Đã tìm thấy `scripts/replay-outbox.mjs`, nên **không kết luận dự án thiếu hoàn toàn cơ chế replay outbox**. Đã có tài liệu backup/recovery; chưa chạy khôi phục dữ liệu thực trong đợt này. Cũng chưa đánh giá định lượng độ sẵn sàng cao hoặc gửi email ra nhà cung cấp thật.

## Thứ tự nên thực hiện sau báo cáo

1. Sửa 01–04: lỗi quan sát được trực tiếp ở thông báo, giữ chỗ, lưu hồ sơ và validation.
2. Hoàn thiện 05–07: dữ liệu thời khóa biểu, giao diện khóa học, quyền API nội bộ theo môi trường triển khai.
3. Khép kín các biên nghiệp vụ 08–10, 13–17: hold, xác nhận, tìm kiếm, dữ liệu và cập nhật cũ.
4. Sửa lịch/thông báo 18–22 rồi đo để tối ưu 12 và 23; không đánh đổi tính đúng chỉ để tăng tốc.
5. Bổ sung test xuyên tầng của mục 30 cùng từng thay đổi; chốt ưu tiên sản phẩm cho các chức năng mở rộng.

Đợt rà soát này chỉ thêm báo cáo và bằng chứng vào bộ `docs` hiện có; không sửa mã nghiệp vụ hoặc tự nhận các lỗi trên đã được khắc phục.
