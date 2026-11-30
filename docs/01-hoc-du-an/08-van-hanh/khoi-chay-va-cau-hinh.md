# Khởi chạy, cấu hình và ý nghĩa từng lệnh sẵn có

[Mục lục](../../README.md)

**Phần giải thích nền bổ sung:** [Cách đăng ký, khởi động và kết nối service](../01-kien-truc/khoi-dong-program.md). Bài này đi từ từng dòng cấu hình đến tác dụng trong dự án, nên đọc trước phần chuyên sâu bên dưới.

<!-- project-walkthrough:start -->
## Script khởi chạy của dự án đang làm gì thay cho người dùng?

Điểm vào quan trọng là [start-ha.ps1](<../../../scripts/start-ha.ps1>). Script tìm gốc dự án từ vị trí chính nó rồi chuyển thư mục làm việc. Vì vậy đường dẫn compose được hiểu trong worktree chứa ứng dụng, không phải thư mục tài liệu đang mở.

Đoạn khởi động thật:

**Code thật:** [start-ha.ps1 — dòng 26](<../../../scripts/start-ha.ps1>)

```powershell
docker compose --progress plain -f compose.yaml -f compose.ha.yaml up -d --build --wait --wait-timeout 300
if ($LASTEXITCODE -ne 0) { throw 'Docker build/start failed. See errors above. Existing database volumes were preserved.' }
docker compose -f compose.yaml -f compose.ha.yaml ps
if ($LASTEXITCODE -ne 0) { throw 'Unable to read container status.' }
foreach ($url in @('http://localhost:3000/', 'http://localhost:8080/health/ready', 'http://localhost:5050/misc/ping')) {
    $response = Invoke-WebRequest -UseBasicParsing -Uri $url -TimeoutSec 15
    if ($response.StatusCode -ne 200) { throw "HTTP verification failed: $url" }
    Write-Host ("Verified HTTP 200: " + $url)
}
```

Hai lần `-f` ghép file nền với file HA. `--build` dựng image theo source; `-d` để container chạy nền; `--wait` đợi điều kiện sẵn sàng; timeout 300 đặt giới hạn chờ. Sau đó script xem trạng thái và gọi HTTP tới web, gateway readiness, pgAdmin. Các kiểm tra này xác nhận những điểm vào trả lời, chưa thực hiện đăng ký hay đặt lịch end-to-end.

Trước đoạn trên, script kiểm tra Docker chạy Linux containers, gọi initialize-env, kiểm tra cấu hình email và đồng bộ mật khẩu local. Cấu hình Compose sau thay biến chứa credential nên script chủ động không in toàn bộ nó ra log. Biến kiểu `ConnectionStrings__SchedulingDb` được .NET hiểu là cấu hình phân cấp `ConnectionStrings:SchedulingDb`; dấu hai gạch dưới không phải tên biến ngẫu nhiên.

Một thay đổi frontend dùng `VITE_API_BASE_URL` liên quan lúc Vite build bundle. Thay biến trong container đã chạy không nhất thiết thay chuỗi đã đóng vào JavaScript. Backend .NET đọc cấu hình khi khởi động, nên cũng cần phân biệt thay file cấu hình với tiến trình đã nạp cấu hình ấy.

Các lệnh ở phần dưới là mô tả công cụ có sẵn và tác động của chúng. Bộ tài liệu này không yêu cầu người đọc tự chạy để suy ra kiến trúc; các kết quả và ý nghĩa đã được giải thích. Seed tạo dữ liệu, script kiểm chứng HA có thể dừng replica, còn đọc health chỉ quan sát: cùng nằm trong scripts nhưng không cùng mức tác động.
<!-- project-walkthrough:end -->

Các lệnh dưới giải thích workflow đã có trong mã nguồn; chúng không được tự chạy khi biên soạn tài liệu. Chúng phải chạy ở **gốc worktree có source và compose.yaml**, không phải thư mục `main` chỉ có tài liệu.

## Hai cách chạy

Chạy toàn bộ bằng Docker phù hợp demo vì không phải tự cấu hình năm tiến trình. Chạy `.NET + Vite` trên host phù hợp debug từng dòng nhưng phải cấu hình URL/DB theo cổng host và mở dependencies phù hợp.

Source pin .NET SDK 10.0.401, frontend Docker dùng Node 22. Docker Desktop cần Linux containers. SDK local phục vụ build/test host; Docker build đã có SDK trong image.

## Các script Windows

`setup.cmd` gọi script cài/kiểm môi trường máy mới. `rebuild.cmd` gọi start-ha để dựng lại stack. `seed-data.cmd` gọi quy trình nạp dữ liệu demo. Đây là ba tác dụng khác nhau; rebuild không đồng nghĩa reset database.

`scripts/start-ha.ps1` thực hiện: kiểm Docker Linux engine; chuẩn bị `.env`; đọc Compose config vào bộ nhớ; kiểm email settings; đồng bộ password local; build/up/wait; liệt kê container; kiểm HTTP web/Gateway/pgAdmin. Nó ghi transcript `.logs/rebuild-*.log` và cố ý không in Compose config đã resolve vì chứa credential.

`initialize-env.ps1` tạo `.env` từ mẫu khi chưa có, bổ sung JWT/local password ngẫu nhiên nếu thiếu hoặc còn placeholder được nhận diện. Nó không thay mọi secret tùy ý, và không nên ghi đè `.env` hiện hữu chỉ để làm hướng dẫn trông đơn giản.

## Lệnh Compose tương ứng

```powershell
Set-Location 'C:/Users/minht/.codex/worktrees/main-integration/TutorMatching'
./scripts/start-ha.ps1
```

Lệnh trực tiếp mà script bao quanh:

```powershell
docker compose -f compose.yaml -f compose.ha.yaml up -d --build --wait --wait-timeout 300
docker compose -f compose.yaml -f compose.ha.yaml ps
```

`-d` chạy nền. `--build` cập nhật image từ code. `--wait` đợi trạng thái sẵn sàng theo health. Timeout 300 giây không là bảo đảm máy nào cũng build xong trong 5 phút; cache, network và tài nguyên ảnh hưởng thời gian.

Để dừng mà giữ dữ liệu:

```powershell
docker compose -f compose.yaml -f compose.ha.yaml stop
```

`down -v` khác hẳn: có thể xóa named volumes của stack, mất database. Không dùng như bước sửa lỗi thông thường.

## Cấu hình .NET qua environment

Trong .NET, biến `Jwt__Issuer` ánh xạ khóa `Jwt:Issuer`. Dấu gạch dưới kép biểu diễn cấp cấu hình. `ConnectionStrings__SchedulingDb` đi vào `GetConnectionString("SchedulingDb")`.

| Nhóm | Biến/cấu hình | Tác động |
|---|---|---|
| JWT | JWT_SIGNING_KEY → Jwt__SigningKey | Ký/validate token dùng chung |
| JWT | Jwt__AccessTokenMinutes, RefreshTokenDays, ClockSkewSeconds | 15 phút, 7 ngày, 30 giây trong Compose |
| Database | ConnectionStrings__IdentityDb/TutorDb/StudentDb/SchedulingDb/NotificationDb | Kết nối đúng database service |
| Redis | ConnectionStrings__Redis | Hold/khóa; Tutor có fallback trong Program |
| Broker | RABBITMQ_USER/PASSWORD → ConnectionStrings__RabbitMq | AMQP connection |
| Email | EMAIL_PROVIDER → Email__Provider | Mailpit hoặc Gmail |
| Email | GMAIL_USERNAME, GMAIL_APP_PASSWORD | Credential mail thật nếu được chọn |
| UI link | FRONTEND_ORIGIN → Frontend__Origin | Link recovery/reminder trong thư |
| Service HTTP | Services__Identity/Tutor/Student/Scheduling | URL dependency |
| Diagnostic | Diagnostics__ExposeInstance | Header nhận diện replica, bật trong HA |
| GC | DOTNET_GCHeapHardLimit | Giới hạn heap GC; không phải giới hạn tổng RAM container |

Frontend biến `VITE_*` thường được nhúng vào bundle khi build, không nên chứa secret. Đổi environment của Nginx sau khi build không tự thay mã JavaScript đã xuất ra.

## Migration khi khởi động

Năm service chạy MigrateAsync trước app.Run. Khi database mới, schema được tạo theo migration; khi đã có, chỉ migration còn thiếu được áp dụng. Cần phân biệt schema update với seed account/course.

Nếu database không kết nối được hoặc migration lỗi, API có thể không bắt đầu phục vụ. Health retry không sửa được schema lỗi; cần đọc log service và đối chiếu migration.

## Dữ liệu demo

Các script `seed-demo.mjs`, `seed-courses.mjs`, `seed-demo-avatars.mjs` gọi API thật. Seed account mới đọc mã xác minh từ Mailpit, vì vậy workflow demo cần provider Mailpit. Không có đường “tắt verification cho tiện seed” trong mô tả này.

Seed làm thay đổi dữ liệu và lịch; ngày trong seed có thể cố định. Không thấy buổi trên tuần hiện tại không nhất thiết là seed lỗi: có thể lịch đang hiển thị tuần khác. Script verification cũng có thể tạo fixture và phải dùng môi trường local phù hợp.

## Build và test host

```powershell
dotnet build TutorMatching.slnx
dotnet test TutorMatching.slnx --no-build
```

Build kiểm mã biên dịch; test kiểm các trường hợp tác giả đã viết. Build thành công không kiểm Docker DNS hoặc SMTP. `--no-build` dùng kết quả build trước, nên nếu code đã thay phải build lại trước.

Frontend, chạy từ `src/Web/TutorMatching.Web`:

```powershell
npm ci
npm run dev
npm run test:run
npm run build
```

Đây là các lệnh độc lập, không phải cần chạy dev server xong rồi nó tự chuyển sang test. Dev server thường chạy dài ở terminal riêng. Build frontend chạy kiểm TypeScript rồi Vite bundle.

## Debug overlay

`compose.debug.yaml` mở API 8081–8085, PostgreSQL 54321–54325, Redis 6379, AMQP 5672 và SMTP 1025 trên loopback. Nó dành cho base stack debug; ghép tùy tiện với HA có thể gây xung đột fixed port khi Scheduling có ba replica.

Các fallback localhost trong Program phục vụ một số tình huống host nhưng không nhất quán đủ để bỏ qua cấu hình. Ví dụ AccountDirectory default là tên Docker, host không tự resolve được. Khi debug service host, Services URL phải trỏ đúng endpoint host đang được publish.

## Vì sao đổi .env chưa chắc đổi password database cũ?

PostgreSQL image sử dụng biến khởi tạo khi tạo data directory lần đầu. Volume đã có account/password không tự đổi chỉ vì sửa POSTGRES_PASSWORD rồi restart container. Repository có sync-local-passwords để đồng bộ local; đó là thao tác quản trị có tác động thật, không chỉ thay một chuỗi cấu hình.

Giáo trình không đưa credential thật vào ví dụ và không yêu cầu người đọc gửi `.env` để hiểu kiến trúc.
