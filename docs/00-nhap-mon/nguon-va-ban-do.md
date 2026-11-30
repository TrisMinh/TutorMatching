# 03. Đang đọc phiên bản nào và mã nằm ở đâu?

[Mục lục](../README.md)

<!-- project-walkthrough:start -->
## Một tính năng nằm ở nhiều file nào?

Lấy thông báo **Your lesson is confirmed** làm điểm xuất phát. Các file cần liên hệ không nằm cạnh nhau vì mỗi tầng chịu một phần công việc:

| Khi nào chạy | File/hàm thật | Việc của nó |
|---|---|---|
| Bấm Confirm booking | [BookingFlow.tsx — dòng 106](<../../src/Web/TutorMatching.Web/src/features/student/BookingFlow.tsx>) | Lấy hold/proof đang giữ và gọi client |
| Dựng HTTP request | [GatewayClient.ts — dòng 325](<../../src/Web/TutorMatching.Web/src/api/GatewayClient.ts>) | Gửi POST bookings qua cùng origin |
| Chọn service | [appsettings.json — dòng 22](<../../src/Gateway/TutorMatching.Gateway/appsettings.json>) | Chọn cluster Scheduling |
| Thực hiện nghiệp vụ | [BookingEndpoints.cs — dòng 153](<../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Endpoints/BookingEndpoints.cs>) | Kiểm hold, tạo booking/outbox, commit |
| Kiểm quy tắc object | [Booking.cs — dòng 77](<../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Domain/Booking.cs>) | Tạo trạng thái Confirmed và giữ các ID |
| Ánh xạ DB | [SchedulingDbContext.cs — dòng 12](<../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/SchedulingDbContext.cs>) | Chỉ cách EF lưu các field |
| Phát sự kiện sau đó | [OutboxPublisher.cs — dòng 35](<../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/OutboxPublisher.cs>) | Đẩy event đã lưu sang RabbitMQ |

Bạn không phải mở từng file mới hiểu bài: các chương sau trích đoạn và giải thích ngay. Bảng này giúp biết vì sao sửa một tính năng có thể chạm frontend, handler và migration cùng lúc. Nhìn riêng `Booking.cs` sẽ bỏ lỡ HTTP/Redis; nhìn riêng `BookingFlow.tsx` sẽ bỏ lỡ transaction và constraint.

Tên file ở bảng có liên kết đúng dòng trên máy hiện tại; vị trí và commit được giải thích bên dưới.
<!-- project-walkthrough:end -->

## Git worktree là gì?

Git lưu lịch sử dự án thành các commit. Một **worktree** là thư mục làm việc khác của cùng repository, cho phép mở các nhánh hoặc commit khác nhau mà không phải liên tục đổi file của thư mục đang dùng.

Máy này có các bản sau tại thời điểm biên soạn:

| Thư mục | Commit | Vai trò trong việc đối chiếu |
|---|---|---|
| Thư mục TutorMatching người dùng đang mở | `793616b` | Nhánh `main`, ít mã nguồn, có tài liệu chưa được Git theo dõi |
| `.worktrees/docs-complete-technical-handbook` | `c720316` | Bản triển khai ban đầu, nhánh `feat/initial-microservices` |
| `C:/Users/minht/.codex/worktrees/main-integration/TutorMatching` | `90a0241` | Bản tích hợp dùng làm căn cứ chính |
| `C:/Users/minht/.codex/worktrees/figma-ui-integration/TutorMatching` | `8c3187e` | Bản sửa giao diện đã được merge vào bản tích hợp |

Đối chiếu Git cho thấy tree của hai commit cuối không khác nhau ở thời điểm kiểm tra. Giáo trình lấy `90a0241` để có một mốc thống nhất. Không merge nhánh hoặc di chuyển mã nguồn trong quá trình viết tài liệu.

## Bản đồ thư mục ứng dụng

```text
TutorMatching.slnx                Danh sách các project .NET
global.json                       Cấu hình phiên bản SDK
Directory.Build.props             Quy tắc build dùng chung
Directory.Packages.props          Phiên bản package .NET tập trung
src/
  BuildingBlocks/                 Hạ tầng và quy ước dùng chung
  Gateway/TutorMatching.Gateway/   YARP và tìm kiếm tổng hợp
  Services/
    Identity/                     Tài khoản, token, email, settings
    Tutor/                        Hồ sơ gia sư, môn, lịch rảnh, khóa học
    Student/                      Hồ sơ học sinh, sở thích, saved tutors
    Scheduling/                   Hold, booking, outbox
    Notification/                 Sự kiện, thông báo, reminder, chat
  Web/TutorMatching.Web/           React, TypeScript, CSS, frontend tests
tests/                            Kiểm thử backend
postman/                          Collections và hợp đồng API
scripts/                          Setup, seed, kiểm chứng, phục hồi
deploy/                           Dockerfile, Nginx, HAProxy, pgAdmin
compose.yaml                      Stack cơ sở
compose.ha.yaml                   Bổ sung HAProxy và 3 Scheduling
compose.debug.yaml                Mở cổng loopback để debug
docs/                             Thiết kế, báo cáo, contracts, runbooks
```

## Một service thực tế được chia như thế nào?

Phần lớn service là **một project `.Api.csproj`**, bên trong có thư mục `Domain`, `Endpoints`, `Infrastructure`. Đây là điểm khác với bản thiết kế có bốn project Domain/Application/Infrastructure/API riêng.

`Program.cs` ghép các thành phần và khởi động web app. `Endpoints` khai báo route và điều phối use case. `Domain` mô tả đối tượng/quy tắc. `Infrastructure` hiện thực database, Redis, broker hoặc HTTP client. `Infrastructure/Migrations` ghi lịch sử thay đổi schema.

Cấu trúc này dễ triển khai demo nhưng không tự cưỡng chế mọi quy tắc phụ thuộc bằng compiler. Vì cùng project, endpoint có thể dùng trực tiếp DbContext; thực tế mã đang làm như vậy. Không nên mô tả đây là Clean Architecture bốn project hoàn chỉnh.

## Mỗi loại file trả lời câu hỏi gì?

| Loại file | Thông tin đáng tin nhất trong file |
|---|---|
| `Program.cs` | Đăng ký dependency, middleware, worker, migration khi khởi động |
| `*Endpoints.cs` | HTTP method, route, quyền, validation, response |
| Domain `*.cs` | Các trạng thái, dữ liệu và hành vi nghiệp vụ |
| `*DbContext.cs` | Entity được ánh xạ vào bảng, index, quan hệ, concurrency token |
| Migration `*.cs` | Lệnh thay đổi schema, đặc biệt constraint SQL thủ công |
| `GatewayClient.ts` | Frontend thực sự gửi gì và xử lý phản hồi thế nào |
| `compose*.yaml` | Container, network, port, volume và biến môi trường |
| `*Tests.cs`, `*.test.tsx` | Tình huống mà tác giả muốn bảo vệ; không tự chứng minh test đã chạy |
| `docs/superpowers` | Kế hoạch/lịch sử thiết kế, không phải xác nhận tính năng hoàn thành |

## Vì sao cần ưu tiên mã khi tài liệu mâu thuẫn?

Báo cáo Word nói rõ đó là đề xuất cần chốt. Tài liệu baseline sau đó chốt nhiều quyết định, nhưng code tiếp tục mở rộng. Ví dụ baseline nói ID là UUID và enum gửi string; code có Course ID dạng string và một số enum response dạng số. Mô tả API phải theo endpoint/serializer thật, không chép nguyên quy tắc cũ.

Tương tự, có `SecurityAuditEvent` trong schema chưa đủ để nói mọi hành động đã được ghi audit. Phải có đường ghi event, chính sách bảo vệ log và cách quan sát thực tế.

## Phạm vi rà soát

Giáo trình đối chiếu mã nghiệp vụ backend, frontend và client gọi API, cấu hình triển khai, migration, test, script và tài liệu thiết kế. File sinh tự động như `obj`, `bin`, `node_modules` không phải nguồn giải thích nghiệp vụ. Ảnh/font là tài nguyên giao diện; danh mục có nhận diện nhưng không biến từng byte tài nguyên thành một bài giảng.

[Danh mục file](../10-tra-cuu/danh-muc-file.md) cung cấp chỉ mục theo commit; phần diễn giải trong từng chương chọn các file có trách nhiệm trực tiếp thay vì yêu cầu người đọc tự hiểu cả kho mã.
