# Docker chạy service, Gateway tìm service bằng cách nào?

[Mục lục](../../README.md) · Trước: [Thứ tự khởi động trong Program.cs](khoi-dong-program.md)

Đối chiếu `compose.yaml`, `compose.ha.yaml`, cấu hình Nginx, HAProxy và Gateway trong source đang làm việc ngày 29/11/2026. Các ví dụ địa chỉ dưới đây lấy từ cấu hình; không có mật khẩu thật trong bài.

## 1. Từ object C# đến một ứng dụng độc lập

Ở bài DI, `IBookingHoldStore` là công cụ trong bộ nhớ Scheduling. Nhưng để người dùng gửi request, Scheduling phải tồn tại dưới dạng tiến trình đang chạy. Trong môi trường Docker của dự án, tiến trình ấy chạy bên trong container.

**Image** là gói chứa ứng dụng và môi trường cần để chạy. **Container** là một lần chạy từ image đó. Cùng một image Scheduling có thể tạo ba container; mỗi container chạy một bản ứng dụng và có DI riêng. **Compose service** là mục cấu hình cho Docker biết dùng image/build nào, môi trường nào, mạng nào và cần bao nhiêu bản chạy.

Vì thế một thay đổi C# có thể cần build lại image và tạo lại container mới có hiệu lực. Chỉ sửa file trong checkout không bảo đảm tiến trình trong container đang dùng code mới.

Trong [compose.yaml](<../../../compose.yaml>), `scheduling-service` là tên service của Docker. Tên này được dùng làm địa chỉ trong mạng container. Nó không cần giống namespace C# hay chuỗi `"scheduling"` trong `AddTutorMatchingApi`.

## 2. DNS giúp gọi bằng tên, thay vì ghi IP

**DNS** là cơ chế đổi tên thành địa chỉ IP. Trong mạng Compose, một container có thể gọi tên như `tutor-service` để tìm container Tutor cùng mạng. Các cấu hình hiện tại dùng tên này thay vì cố định IP, vì IP có thể thay đổi khi container được tạo lại.

Ví dụ cấu hình base của Scheduling:

```yaml
Services__Tutor: http://tutor-service:8080
Services__Student: http://student-service:8080
```

.NET đọc thành `Services:Tutor` và `Services:Student`, rồi `AddHttpClient` dùng các giá trị đó làm BaseAddress. Khi handler gọi TutorClient, HTTP request đi tới địa chỉ đã cấu hình. DNS giải quyết phần `tutor-service`; cổng `8080` chỉ nơi ứng dụng bên trong container đang nghe.

`localhost` luôn là máy/môi trường mạng hiện tại của bên gọi. Từ trình duyệt, localhost là máy Windows. Từ Scheduling container, localhost là chính Scheduling container. Vì vậy không thể lấy một URL localhost đang dùng tốt trong trình duyệt rồi mặc định nó cũng trỏ cùng chỗ từ container.

Cổng publish trên host cũng khác cổng container. Ví dụ web được truy cập qua `localhost:3000`, nhưng Nginx bên trong web container nghe cổng 80. Tên và cổng trong mạng backend không nhất thiết phải được công khai ra Windows.

## 3. Gateway có hai cách tiếp cận các service

Mở [Gateway/Program.cs](<../../../src/Gateway/TutorMatching.Gateway/Program.cs>) thấy cả:

```csharp
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
builder.Services.AddHttpClient("tutor", client => client.BaseAddress = new Uri(
    builder.Configuration["Services:Tutor"] ?? "http://tutor-service:8080"));
```

Hai đăng ký giải quyết hai công việc khác nhau.

**Reverse proxy** nhận request rồi chuyển tới service chịu trách nhiệm. Ví dụ request booking được chuyển tới Scheduling; Gateway không tự thực hiện thuật toán giữ chỗ. Phần này dùng YARP cùng `ReverseProxy:Routes` và `ReverseProxy:Clusters`.

**Composition** nghĩa là Gateway gọi nhiều nguồn rồi ghép kết quả. Tìm gia sư phù hợp cần dữ liệu gia sư cùng lịch đã đặt/lịch bận, nên Gateway có `SearchCompositionService` và các HTTP client để thực hiện việc đó. Phần này dùng `Services:Tutor`, `Services:Scheduling`, `Services:Student`.

Nếu chỉ cập nhật địa chỉ trong ReverseProxy mà quên các khóa Services, route chuyển tiếp có thể chạy trong khi tìm kiếm tổng hợp gọi sai nơi. Đây là lý do HA overlay cập nhật cả hai nhóm khóa.

## 4. Route, cluster, destination: ba tầng cấu hình YARP

Đây là trích đoạn rút từ [appsettings.json của Gateway](<../../../src/Gateway/TutorMatching.Gateway/appsettings.json>):

```json
"bookings": {
  "ClusterId": "scheduling",
  "Match": { "Path": "/api/v1/bookings/{**catch-all}" }
}
```

Một **route** quy định request nào thuộc nhóm này. Ở đây phần đường dẫn booking được match; `catch-all` cho phép bắt phần đường dẫn còn lại như `holds`. `ClusterId` nói route này gửi tới nhóm đích mang tên `scheduling`.

Nhóm đích đó được khai báo trong `Clusters`:

```json
"scheduling": {
  "Destinations": {
    "primary": { "Address": "http://scheduling-service:8080" }
  }
}
```

**Cluster** là nhóm đích của proxy. **Destination** là một địa chỉ cụ thể trong nhóm ấy. `primary` chỉ là tên khóa trong cấu hình này; nó không có nghĩa đây là PostgreSQL primary hay một cơ chế leader election.

Cuối Program còn có `app.MapReverseProxy()`. Đăng ký YARP và nạp cấu hình chuẩn bị proxy; MapReverseProxy đưa các route proxy vào ứng dụng nhận HTTP. Thiếu một mắt xích thì việc “đã viết route trong JSON” chưa đủ.

Gateway hiện không có route public tổng quát cho `/internal/...` trong cấu hình này. Tuy nhiên đó chỉ là ranh giới truy cập qua Gateway. Service nhận lời gọi nội bộ vẫn phải kiểm token/role/scope; tên đường dẫn bắt đầu bằng internal không tự tạo bảo mật.

## 5. Dự án có dùng registry kiểu Consul/Eureka không?

Trong các file triển khai và khởi động được đối chiếu cho bài này, đường tìm service là **cấu hình URL + Docker DNS + HAProxy**. Không có bước các ứng dụng tự gửi tên và địa chỉ lên một registry Consul/Eureka trong những file này.

**Service registry** là nơi tập trung lưu các service đang có và địa chỉ của chúng. Đó là một cách triển khai service discovery, nhưng không phải thứ phải có chỉ vì dự án dùng microservices. Ở TutorMatching, tên container được Docker phân giải; các đích và pool được khai báo trong cấu hình.

Cần nói rõ điều này để tránh đọc “đăng ký service” trong DI rồi tưởng ứng dụng đã tự đăng ký với hệ thống khám phá service qua mạng.

## 6. Khi bật HA, địa chỉ thay đổi như thế nào?

[compose.ha.yaml](<../../../compose.ha.yaml>) được ghép lên file Compose nền. Nó chạy Scheduling với `replicas: 3` và đưa HAProxy vào giữa các lời gọi. Ví dụ:

```yaml
Services__Scheduling: http://service-lb:8084
ReverseProxy__Clusters__scheduling__Destinations__primary__Address: http://service-lb:8084
```

`service-lb` là service HAProxy. Cổng 8084 trên HAProxy dẫn tới pool Scheduling, còn tiến trình .NET trong từng Scheduling replica vẫn nghe 8080. Đây là hai điểm nghe khác nhau; không có mâu thuẫn giữa 8084 và 8080.

Trong [replicas.cfg](<../../../deploy/haproxy/replicas.cfg>) có:

```text
listen scheduling_pool
    bind :8084
    balance leastconn
    option httpchk GET /health/ready
    http-check expect status 200
    server-template api 1-3 scheduling-service:8080 check resolvers docker init-addr none resolve-prefer ipv4
```

`bind :8084` mở cổng nhận request cho pool. `leastconn` ưu tiên server có ít kết nối đang hoạt động hơn. `httpchk` gọi readiness của ứng dụng để quyết định khả năng nhận traffic. `server-template api 1-3` chuẩn bị ba vị trí backend; resolver Docker giúp tìm địa chỉ các Scheduling replica.

Vì pool hiện khai báo ba vị trí, tăng replicas trong Compose lên năm không tự có nghĩa pool này đã được cấu hình dùng đủ năm. Phải đối chiếu cả số replica lẫn cấu hình proxy.

HA overlay hiện đặt một instance cho Gateway, Identity, Tutor, Student và Notification. Chỉ Scheduling có ba replica. Vì vậy tên file HA không đồng nghĩa mọi thành phần đều được nhân bản hoặc hệ thống không còn điểm lỗi đơn. HAProxy, Redis và database vẫn cần được xem xét riêng khi đánh giá khả năng chịu lỗi.

## 7. Một request giữ chỗ đi chính xác qua đâu?

Với cấu hình HA, người dùng mở web ở cổng 3000. Khi frontend gửi `POST /api/v1/bookings/holds`, đường đi là:

```text
Trình duyệt → localhost:3000/api/v1/bookings/holds
  → Nginx trong web container
  → service-lb:8080                (cổng API chung của HAProxy)
  → gateway:8080                   (YARP match route bookings)
  → service-lb:8084                (pool riêng cho Scheduling)
  → một scheduling-service:8080   (xác thực/quyền/khóa/handler)
```

Đường đi này được xác định bởi [Nginx ha.conf](<../../../deploy/nginx/ha.conf>), HAProxy và cấu hình Gateway sau overlay. Request đi qua cùng HAProxy ở hai vai trò: lần đầu chọn Gateway, lần sau chọn Scheduling. Không nên vẽ tắt thành “trình duyệt gọi thẳng Scheduling” nếu đang giải thích bản Docker này.

Bên trong Scheduling, `TutorClient` và `StudentClient` tiếp tục gọi các service cần thiết. Các client không bắt buộc quay qua Gateway public: chúng dùng BaseAddress riêng. Redis giữ chỗ và PostgreSQL cũng được truy cập bằng giao thức của chúng, không phải mọi giao tiếp đều là REST qua Gateway.

Response quay ngược đường proxy về trình duyệt. Booking chưa chắc đã được xác nhận chỉ vì hold thành công: hold là bước tạm thời; confirm là request nghiệp vụ sau đó. Sự khác nhau này thuộc [chương Scheduling](../03-dich-vu/scheduling.md).

## 8. Bốn việc cần đủ khi đưa một service vào hệ thống

Giả sử một chức năng mới được tách thành ứng dụng .NET riêng. Đây là ví dụ giải thích các trách nhiệm, không phải khẳng định dự án đang có thêm service thứ sáu về nghiệp vụ.

Đầu tiên, ứng dụng ấy cần Program đăng ký những dependency handler thực sự dùng và map endpoint. Thứ hai, cần cấu hình để chạy được ứng dụng: project build, Docker image/container, mạng và các dependencies như database nếu có. Thứ ba, các bên gọi cần địa chỉ và cơ chế xác thực phù hợp. Thứ tư, nếu chức năng được công khai qua Gateway thì cần route/cluster; nếu dùng HA thì cần đối chiếu pool và overlay.

Chỉ thêm một dòng AddScoped giải quyết bước đầu trong nội bộ tiến trình. Chỉ thêm một mục Compose giải quyết cách chạy container. Chỉ thêm route Gateway giải quyết cách chuyển traffic. Những thao tác đó không thay thế nhau.

Đây cũng là cách hiểu các file hiện có: `Program.cs` lắp thành phần của ứng dụng; Compose lắp các ứng dụng và hạ tầng; cấu hình Gateway/HAProxy nối đường đi giữa chúng. Khi đọc dự án theo ba lớp này, mỗi loại “đăng ký service” sẽ có một chỗ đứng cụ thể.
