# Chạy demo và kiểm chứng bản hoàn thiện

[Mục lục](../01-hoc-du-an/11-trong-tam-de-tai/README.md) · [Kế hoạch](../04-bao-cao-kiem-chung/2026-11-29-de-tai/ke-hoach-hoan-thien.md)

## 1. Mở đúng thư mục

Trên máy hiện tại, source ứng dụng nằm tại `C:/Users/minht/.codex/worktrees/main-integration/TutorMatching`. Các lệnh trong bài phải chạy ở thư mục có `TutorMatching.slnx` và `compose.yaml`, không phải thư mục chỉ có bộ docs.

Bộ ZIP bàn giao ghép source và giáo trình vào một thư mục `TutorMatching`. Khi giải nén, mở terminal trong thư mục đó. Không cần tạo lại cấu trúc worktree của máy tác giả.

## 2. Chạy ứng dụng để xem giao diện

Cần Docker Desktop chạy Linux containers. Quy trình Windows sẵn có:

```powershell
./scripts/start-ha.ps1
```

Script chuẩn bị cấu hình môi trường rồi dựng stack. Web tại `http://localhost:3000`. Lần đầu database trống chưa có các tài khoản mẫu; nạp bằng quy trình `seed-data.cmd` của dự án hoặc đăng ký qua giao diện. Seed dùng Mailpit để xác minh tài khoản demo. Không thay thế file .env đang dùng bằng một file mẫu rồi mong mật khẩu database đã tồn tại tự đổi theo.

Để cập nhật riêng Gateway và web sau thay đổi lịch tổng:

```powershell
docker compose -f compose.yaml -f compose.ha.yaml up -d --build --wait gateway web
```

Trên máy tác giả, stack đang dùng env ở worktree cấu hình khác; lệnh triển khai thực tế đã chỉ định `--env-file` và `-p tutormatching`. Người nhận bộ ZIP dùng .env của chính checkout sau khi khởi tạo, không cần sao chép đường dẫn riêng trên máy tác giả.

## 3. Kiểm thử có Redis/PostgreSQL thật

Cần .NET SDK theo global.json, Docker và PowerShell:

```powershell
./scripts/test-integration.ps1
```

Script tạo hai container test tên ngẫu nhiên, dùng cổng loopback tự chọn. Nó thiết lập TEST_REDIS_CONNECTION, TEST_SCHEDULING_DB, TEST_NOTIFICATION_DB và bật chế độ bắt buộc chạy integration. Sau test, nó khôi phục biến môi trường và dọn đúng hai container do nó tạo. Không dùng Redis hoặc database của bản demo.

Kết quả TRX nằm ở `.logs/integration-tests`. Nếu chỉ chạy `dotnet test` mà chưa cấu hình dependency, test phụ thuộc Redis/PostgreSQL báo Skip rõ; không còn return sớm rồi giả thành Passed. Trong chế độ REQUIRE_INTEGRATION_TESTS=1, thiếu cấu hình phải làm test fail.

Lưu ý cách đếm của xUnit: khi thiếu Redis, cả một theory có nhiều dòng dữ liệu có thể được tính là một Skip. Vì vậy tổng số case của lần chạy có và không có dependency có thể khác nhau; không chỉ nhìn tổng số để suy ra đã chạy cùng lượng kiểm tra.

## 4. Kiểm chứng đầu cuối qua API và Mailpit

Cần thêm Python trên PATH:

```powershell
./scripts/test-acceptance.ps1
```

Script tạo project Docker mới `tm-acceptance-<mã ngẫu nhiên>`, dùng database/volume riêng và Mailpit riêng. Gateway và Mailpit được mở trên cổng loopback tự chọn, tránh tranh cổng với demo. Nó dựng từ database trống, tạo tài khoản và xác minh bằng email thật đi qua SMTP vào Mailpit.

Sau đó tự thực hiện:

1. Tạo ba cặp học viên/gia sư với lịch theo thời điểm chạy, không dựa vào một ngày seed cố định.
2. Đặt buổi học qua hold/confirm; hủy một booking và tắt nhắc cho một học viên.
3. Tạo/enroll khóa học và kiểm Gateway ghép đúng booking với khóa học; tên gia sư đúng và tài khoản khác không thấy lịch.
4. Cho Notification xử lý sự kiện; quan sát email nhắc trong Mailpit và kiểm trạng thái đã lưu ở database.

Kết quả mong đợi: booking bình thường có hai email cho hai bên; booking hủy không gửi; học viên opt-out không nhận nhưng gia sư còn nhận. Trong fixture này có ba email nhắc, ngoài các email xác minh. “Không trùng” chỉ là kết quả quan sát trong kịch bản này, không phải bảo đảm exactly-once email trong mọi sự cố.

Notification của **stack test** được tạm dừng trong lúc chuẩn bị fixture để tránh gửi trước khi kịch bản hủy/opt-out hoàn tất, rồi được bật lại. Bản Notification demo không bị dừng. Kết quả ở `.logs/tm-acceptance-*/results.json`; log chẩn đoán cùng thư mục. Script dọn project test và volume test khi kết thúc. Có thể dùng `-KeepStack` để giữ stack test khi cần tự xem; không chạy dọn volume của project demo.

Kiểm chứng này dựng backend từ dữ liệu trống, chưa thay thế kiểm tra UI trong trình duyệt hay kiểm tra trên một máy Windows khác hoàn toàn.

## 5. Kiểm tra frontend

Chạy trong `src/Web/TutorMatching.Web`:

```powershell
npm ci
npm run test:run -- --maxWorkers=2
npm run build
```

Dashboard hiện lấy lịch từ `/api/v1/schedule/me`, không tự ghép ba danh sách API. Tên gia sư được trả từ Gateway và xuất hiện trên sự kiện booking. Giao diện vẫn giữ các thao tác xem tuần, đổi múi giờ và mở chi tiết booking/khóa học.

## 6. Đóng gói để bàn giao

Từ gốc source trên máy tác giả:

```powershell
python scripts/export-submission.py --handbook "C:/Users/minht/OneDrive/Tài liệu/TutorMatching/docs" --output ".logs/submission/TutorMatching.zip"
```

Script lấy source đang làm việc, bao gồm file mới chưa commit; ghép giáo trình vào docs; loại thư mục build, node_modules, log, volume và .env thật. Nó không ghi đè ZIP đã có. Những link code trỏ tới checkout hiện tại được chuyển sang link tương đối trong ZIP. Manifest ghi checksum từng file để biết nội dung bàn giao.

Bộ ZIP không mang dữ liệu database hiện tại, thông tin đăng nhập SMTP thật hay bằng chứng token của các phiên chạy. Người nhận khởi tạo môi trường và seed riêng.
