# Tiến độ sau rà soát — 29/11/2026

## Đã cập nhật Docker sau kiểm thử — 29/11/2026

**Trạng thái mới nhất: bản sửa 10 ưu tiên đã chạy tại http://localhost:3000.** Các ghi chú “chưa đưa lên Docker” ở các mốc bên dưới là lịch sử trước lần triển khai này.

- Chạy lại backend suite thành công, frontend 121/121 test đạt với 2 worker; TypeScript/Vite build thành công.
- Chạy lại 37 kiểm tra API hồi quy trên môi trường riêng: tất cả đạt.
- Build lại 7 image ứng dụng; dừng đồng bộ các dịch vụ ứng dụng rồi khởi động bản mới, giữ nguyên các database/volume. Trước chuyển phiên bản kiểm tra Redis không có hold đang chờ.
- Migration bảng lịch bận đã áp dụng; 19 container đều healthy, bao gồm 3 Scheduling replica.
- Playwright/Chrome trên Docker thật: tài khoản demo Student đăng nhập, thấy My busy times; Tutor đăng nhập, mở được form Create course. API busy-times, available-tutors, notifications, conversations, courses/mine trả 200.
- Bản frontend mới: `index-jNh8mEej.js`. Kịch bản kiểm chứng sau triển khai: `src/Web/TutorMatching.Web/tests/audit/deployment-smoke.mjs`.
- Đã sao lưu 5 DB vào `.superpowers/backup-before-priorities-20261129-120157` của workspace tài liệu trước cập nhật. Không reset hoặc seed lại dữ liệu người dùng. Các tiến trình/container audit riêng đã dừng.


## Cập nhật: đã triển khai mã cho 10 ưu tiên

Các thay đổi bên dưới đã được kiểm tra trong môi trường riêng, **chưa cập nhật vào Docker cổng 3000**. Phần “hai bản sửa đầu tiên” bên dưới giữ lại làm lịch sử triển khai.

| Ưu tiên người dùng chọn | Thay đổi hiện tại |
|---|---|
| 1. Thông báo | `ReadStatus` serialize thành `Unread`/`Read`; test JSON và API thật xác nhận |
| 2. Giữ chỗ | Chiếm đúng hai bucket nửa giờ; ca liền kề được phép; khóa tutor/student và tính nguyên tử giữ nguyên |
| 3. Bio | UI giới hạn 2.000 ký tự và có bộ đếm; API kiểm tra null/độ dài trước domain |
| 4. Validation | Login thiếu thông tin, giờ không nằm trên lưới, bio/avatar sai, tiêu đề/session khóa học sai được từ chối với lỗi đầu vào; khóa có form cũ trả 409 |
| 5. Lịch ngoài | Mục **My busy times** trên dashboard học viên; thêm/sửa/xóa, một lần hoặc lặp tuần 1–52 lần; lưu PostgreSQL qua migration mới; ghép vào search và kiểm tra lại ở hold/confirm/enroll |
| 6. Khóa học | Gia sư có Create course và Edit course trong My courses; form nội dung, sức chứa và nhiều phiên; khóa đã có học viên không cho sửa lịch phiên; gửi version chống ghi đè form cũ |
| 7. Global search | Gửi từ khóa về API, tìm trên catalog rồi lấy tối đa 12 gợi ý; không còn lọc riêng 100 gia sư đầu |
| 8. Nội bộ | Student profile nội bộ yêu cầu role Service và scope student.profile; Scheduling/Notification gọi bằng service token; quyền booking/hội thoại vẫn kiểm tra trước khi đọc hồ sơ |
| 9. Tên và lịch | Chat đọc tên profile hiện tại; lỗi phụ thuộc trả 503. Lịch cá nhân mở tuần hiện tại theo múi giờ; thêm Today |
| 10. Kiểm chứng | Bổ sung test JSON, HTTP phân quyền/validation, tìm kiếm, lịch, form và Redis; thêm kịch bản kiểm chứng API thật và trình duyệt thật |

### Bằng chứng mới

- Backend: 130 test đạt trên 8 project; đã cấu hình Redis/PostgreSQL test riêng cho các bài tích hợp cần chúng.
- Frontend: 121/121 test đạt với `npm run test:run -- --maxWorkers=2`; TypeScript/Vite build thành công.
- Lượt frontend đầu chạy đồng thời với backend có một timeout ở `AuthRoutes.test.tsx` (test chọn Tutor khi đăng ký, ngưỡng 5 giây). Chưa sửa logic test đó; chạy lại toàn bộ suite với 2 worker thì đạt. Không diễn giải lượt đầu là đã đạt.
- 37 bản ghi kiểm tra API thật trên stack riêng, tất cả đạt: [kết quả sau sửa](bang-chung-sau-sua.json). Gồm trường hợp lịch bận đổi giữa hold và confirm, chặn enroll, ca liền kề, khóa học sửa version cũ, tên chat và JSON thông báo.
- Playwright/Chrome headless gọi API thật: tạo lịch bận → reload còn dữ liệu → xóa; tạo khóa học → reload còn dữ liệu. Không dùng mock cho hai luồng này.
- `git diff --check` và kiểm tra cấu hình Compose thành công. 19 container Docker bản cũ vẫn healthy.

Kịch bản tái sử dụng nằm trong worktree ứng dụng: `scripts/verify-priority-fixes.py` (chỉ chạy stack audit riêng cổng 5280–5285, Mailpit 58026) và `src/Web/TutorMatching.Web/tests/audit/verify-priorities.mjs` (frontend test riêng 5290, `AUDIT_CONTEXT` trỏ vào context thử). Các script tạo tài khoản/dữ liệu thử, không dùng trên dữ liệu thật. Token/context chỉ ghi trong `.superpowers` đã gitignore; file bằng chứng công khai không chứa token/password.

### Giới hạn còn lại và triển khai

- Lịch bận được nhập theo giờ Việt Nam UTC+7, lặp tuần có số lần rõ ràng. Chưa tích hợp Google Calendar/ICS hoặc quy tắc DST. Thêm lịch bận không tự hủy booking đã có; giao diện nói rõ điều này.
- Màn hình lịch bận hiện có danh sách riêng, chưa vẽ thành block trong lưới lịch tuần. Mỗi học viên tối đa 200 lịch bận, mỗi lịch lặp tối đa 52 lần.
- Global search vẫn phụ thuộc tìm chuỗi của PostgreSQL; chưa bổ sung tìm không dấu tiếng Việt.
- Chat hiện phụ thuộc dịch vụ hồ sơ để hiển thị tên mới; khi phụ thuộc lỗi trả 503 thay vì âm thầm hiện tên cũ. Chưa đo tải cho hội thoại lớn.
- Không khẳng định đã kiểm thử toàn bộ tình huống UI, mọi tổ hợp validation hoặc mọi mục trong báo cáo 30 vấn đề. Các mục khác ngoài 10 ưu tiên vẫn là backlog.
- Khi triển khai bản mới, phải cập nhật các dịch vụ liên quan cùng nhau: Gateway/Scheduling/Tutor cần API busy-slots mới của Student; Scheduling/Notification cần quyền service profile mới. Student có migration bổ sung bảng, không xóa dữ liệu cũ.
- Khóa ghi lịch bận dùng cùng Redis schedule lock với booking/course để việc sửa lịch bận và xác nhận không chen nhau. Compose Student đã bổ sung Redis connection. Tình huống nhiều request đồng thời có thể nhận 503/retry theo cơ chế hiện có; chưa tối ưu khóa toàn cục trong đợt này.

## Bản Docker để kiểm tra

Đã build lại từ worktree `main-integration/TutorMatching`, nhánh `fix/schedule-aware-matching`, gồm các thay đổi ghép cặp trước đợt rà soát. Triển khai vào Compose project `tutormatching`, dùng `compose.yaml` + `compose.ha.yaml`, giữ volume dữ liệu và cấu hình môi trường của stack cũ. Có 3 replica Scheduling.

- Web: http://localhost:3000
- Gateway: http://localhost:8080
- 19 container đều healthy sau triển khai.
- Trang web, gateway readiness, API subjects và courses qua web đều trả 200.
- Bundle frontend: `index-Cx-O9cOY.js`.

Cấu hình môi trường dùng lại từ `C:/Users/minht/.codex/worktrees/figma-ui-integration/TutorMatching/.env`; không chép secrets vào báo cáo. Không reset hoặc seed lại dữ liệu. Các probe triển khai chỉ đọc dữ liệu; chưa kiểm tra đăng nhập bằng tài khoản của người dùng.

## Hai bản sửa đầu tiên trong mã nguồn

**Chưa triển khai hai bản sửa này lên Docker:** bản Docker phía trên được giữ làm mốc để người dùng kiểm tra.

### Mục 01 — trạng thái thông báo

Thêm JSON string converter cho `ReadStatus`, để phản hồi chứa `Unread`/`Read` đúng với hợp đồng frontend thay vì số 0/1. Không thay đổi schema database. Thêm hai trường hợp kiểm tra JSON thực sau khi tạo và sau khi đánh dấu đã đọc, tránh test chỉ mock chuỗi có sẵn.

Kiểm chứng: 4/4 test thuộc `NotificationTests` đạt. Chưa chạy lại luồng browser trên bản sửa này.

### Mục 02 — giữ chỗ liền kề

Khóa Redis giờ chỉ chiếm hai khoảng nửa giờ bên trong buổi học một giờ. Ví dụ 12:00–13:00 chiếm bucket 12:00 và 12:30, không chiếm 11:30. Lua lấy số khóa từ tham số thay vì cố định sáu khóa; thao tác kiểm tra/tạo vẫn nguyên tử. Release dùng danh sách khóa trong hold nên mã mới có thể giải phóng cả hold định dạng cũ.

Thêm 10 trường hợp tích hợp: cùng tutor hoặc cùng student, lệch −60/−30/0/+30/+60 phút. Xác nhận ca liền kề được phép, ca trùng bị chặn; giải phóng một hold không làm mất khóa của hold kế bên. Test đồng thời cùng tutor/slot hiện có vẫn đạt.

Kiểm chứng: 11/11 Redis integration test đạt trên container riêng `tm-audit-redis-1129`; container này đã dừng sau kiểm tra. Không dùng Redis của stack người dùng để chạy test vì test cũ có lệnh `FLUSHDB`.

**Lưu ý lần triển khai bản sửa:** không chạy lẫn Scheduling cũ/mới khi có hold mới. Mã cũ giả định sáu khóa nên không giải phóng được hold bốn khóa của mã mới. Cần thay đồng bộ các replica sau khi ngừng nhận hold mới và chờ hold đang tồn tại hết hạn (TTL 5 phút), hoặc bổ sung tương thích trước một đợt rolling deployment. Không xóa Redis dữ liệu người dùng.

## Phần còn lại

Trạng thái tại mốc hai bản sửa đầu tiên: khi đó các mục 03–30 chưa được thực hiện. Trạng thái mới nhất của 10 ưu tiên nằm ở đầu tài liệu; các mục khác vẫn cần đánh giá tiếp. Docker vẫn là bản trước đợt sửa này.

Bổ sung kiểm tra UI: khóa học chưa có ảnh dùng ảnh mặc định ở các vị trí hiển thị, tránh `src` rỗng.
