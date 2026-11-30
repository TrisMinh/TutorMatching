# 06. Mỗi công nghệ đang giải quyết vấn đề nào?

[Mục lục](../README.md)

<!-- project-walkthrough:start -->
## Nhìn công nghệ qua một thao tác cụ thể

Với một lần bấm Confirm booking, các công nghệ không chạy cùng một việc:

| Đoạn của thao tác | Công nghệ thật | Vai trò ngay lúc đó |
|---|---|---|
| Nút đổi thành Confirming | React state trong BookingFlow | Cho người dùng biết request đang chạy |
| Gửi JSON/Authorization | GatewayClient + fetch | Mang hold/proof và phiên đăng nhập đến API |
| Chuyển theo `/bookings` | YARP | Gửi đúng Scheduling Service |
| Đọc hold | StackExchange.Redis | Lấy metadata/proof đã tạo ở Continue |
| Thực thi ConfirmAsync | ASP.NET Core/.NET | Chạy policy và handler C# |
| Ghi Booking/Outbox | EF Core + Npgsql | Chuyển object thành thao tác PostgreSQL |
| Từ chối overlap | PostgreSQL GiST exclusion | Ngăn dữ liệu booking mâu thuẫn được commit |
| Gửi event về sau | RabbitMQ.Client + broker | Chuyển ý định thông báo tới consumer |

Đoạn Program sau là chỗ EF được nối thật tới PostgreSQL, không chỉ được nêu tên trong README:


**Code thật:** [Program.cs — dòng 10](<../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Program.cs>)

```csharp
builder.Services.AddDbContext<SchedulingDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("SchedulingDb")
        ?? "Host=localhost;Port=54324;Database=scheduling_db;Username=scheduling_app;Password=scheduling_dev"));
```

`AddDbContext` đăng ký phiên làm việc dữ liệu. `UseNpgsql` chọn PostgreSQL provider. `GetConnectionString("SchedulingDb")` đọc cấu hình nơi kết nối, nên handler không phải chứa host/password. Chuỗi fallback trong code là cấu hình phát triển của repository, không phải credential production được kiểm chứng.

Đoạn tiếp theo là cách bật công việc nền:


**Code thật:** [Program.cs — dòng 24](<../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Program.cs>)

```csharp
builder.Services.AddHostedService<OutboxPublisher>();
```

Dòng này khiến process Scheduling chạy OutboxPublisher bên cạnh HTTP API. Không có dòng đăng ký thì chỉ viết class publisher chưa làm nó tự chạy. Bảng phiên bản phía dưới cho biết chính những thành phần đang làm các việc này được pin ở đâu.
<!-- project-walkthrough:end -->

## Các phiên bản là dữ liệu của repository

Bảng dưới ghi phiên bản pin/tag trong commit căn cứ, không khẳng định đây là phiên bản mới nhất trên thị trường. NuGet package nằm ở `Directory.Packages.props`, frontend ở `package.json`, image ở Compose/Dockerfile.

| Thành phần | Phiên bản trong nguồn | Vai trò |
|---|---|---|
| .NET SDK | `10.0.401`, rollForward `latestFeature` | Biên dịch và chạy công cụ .NET |
| ASP.NET runtime image | `10.0.12` | Chạy API sau khi publish |
| EF Core | `10.0.4` | Truy vấn, ánh xạ và cập nhật database |
| Npgsql EF provider | `10.0.3` | Nối EF Core với PostgreSQL |
| YARP | `2.3.0` | Reverse proxy tại Gateway |
| StackExchange.Redis | `3.4.35` | Redis client cho .NET |
| RabbitMQ.Client | `7.2.2` | AMQP client, không phải phiên bản broker |
| PostgreSQL image | `17-alpine` | Lưu dữ liệu bền vững và ràng buộc lịch |
| Redis image | `7.4-alpine` | Hold và khóa dùng chung |
| RabbitMQ broker | `3.13-management-alpine` | Chuyển sự kiện qua queue |
| React / React DOM | `19.3.1` | Giao diện component |
| TypeScript | `5.9.3` | Kiểm tra kiểu ở frontend |
| Vite | `8.3.8` | Dev server và build asset |
| React Router | `7.18.5` | Điều hướng SPA |
| Vitest | `5.1.0` | Test frontend |
| HAProxy image | `3.2-alpine` | Điều phối request đến replica khỏe |

## C# và .NET khác nhau thế nào?

C# là ngôn ngữ: cú pháp class, record, async, generic. .NET là nền tảng gồm runtime, thư viện và công cụ. ASP.NET Core là framework web chạy trên .NET. Nói “backend dùng .NET” chưa cho biết HTTP handler viết theo Controller hay Minimal API; dự án này dùng Minimal API.

**SDK** có công cụ build/publish. **Runtime** dùng để chạy chương trình đã build. Dockerfile dùng image SDK ở stage đầu, chỉ copy kết quả publish sang image runtime ở stage sau. Nhờ đó image chạy ứng dụng không phải mang toàn bộ môi trường build.

## PostgreSQL, Redis và RabbitMQ không thay thế nhau

PostgreSQL giống sổ ghi chính thức: booking đã xác nhận, trạng thái khóa học, tài khoản. Nó có transaction và constraint để bảo vệ tính đúng đắn.

Redis giống bảng giữ chỗ tạm có đồng hồ hết hạn, đồng thời là nơi các tiến trình thống nhất ai được quyền thực hiện một nhóm thao tác ghi. Lua giúp nhiều thao tác Redis chạy nguyên tử.

RabbitMQ giống hệ thống chuyển công việc: “Booking này vừa được xác nhận, bên thông báo hãy xử lý”. Nó không phải nơi truy vấn lịch học chính thức và không thay thế database lưu notification.

Ba thành phần có thể cùng lưu thông tin liên quan một booking nhưng khác mục đích: PostgreSQL lưu sự thật lâu dài, Redis giữ trạng thái tạm, broker chuyển sự kiện giữa bên phát và bên nhận.

## YARP, Nginx và HAProxy đều chuyển request, sao cần nhiều cái?

Nginx của web phục vụ HTML/CSS/JavaScript và chuyển `/api/` vào backend. YARP hiểu route API theo service và cùng ứng dụng Gateway chứa endpoint composition. HAProxy trong bản HA lựa chọn backend replica còn khỏe.

Các vai trò có thể gộp ở kiến trúc khác, nhưng dự án chọn tách chúng để frontend, gateway và load balancing có trách nhiệm rõ. Không nên gọi mọi thành phần là “API Gateway” rồi bỏ qua chức năng riêng.

## React, TypeScript và CSS

React biểu diễn giao diện thành các component nhận dữ liệu và sinh UI. TypeScript giúp giữ nhất quán hình dạng dữ liệu giữa các hàm frontend. CSS quyết định bố cục, kích thước, màu, chuyển động.

Trong repository có design tokens và component chung thay vì mỗi trang tự định nghĩa mọi màu/khoảng cách. Nguồn ảnh/font Figma là asset cục bộ; việc có asset Figma không có nghĩa ứng dụng cần gọi Figma khi người dùng mở trang.

## Kiểm thử đang dùng gì?

Backend dùng xUnit; một số test API dùng `WebApplicationFactory`, một số dùng EF InMemory, một số cần PostgreSQL/Redis thật qua biến môi trường. Frontend dùng Vitest/Testing Library và Playwright cho browser/live checks. Postman collection mô tả các request xuyên Gateway.

Tài liệu baseline có nhắc Testcontainers, FluentAssertions, OpenTelemetry, Serilog. Không thấy package tương ứng trong central package list hiện tại. Do đó không nên giới thiệu chúng như những tích hợp hoàn chỉnh đang hoạt động. Khái niệm có thể hữu ích, nhưng hiện trạng phải căn cứ vào code.

## Package pinning và lockfile

Pin phiên bản làm cho nhóm biết đang build với thư viện nào. `Directory.Packages.props` tập trung phiên bản .NET để tránh mỗi service vô tình dùng một phiên bản khác. Lockfile npm ghi cây dependency cụ thể; `npm ci` cài theo lockfile trong môi trường sạch.

Pinning làm build có khả năng lặp lại tốt hơn, không bảo đảm package không có lỗ hổng. Cũng không nên tự nâng package khi chỉ cần đọc hiểu dự án: thay phiên bản là một công việc riêng cần build và test tương thích.
