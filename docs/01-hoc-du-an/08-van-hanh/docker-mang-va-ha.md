# Docker, mạng, Nginx, HAProxy và giới hạn HA

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Một request từ localhost:3000 đi qua những container nào?

Trong cấu hình HA của dự án, trình duyệt mở web ở cổng 3000. Nginx phục vụ frontend và chuyển request API tới lớp cân bằng tải; HAProxy chuyển tới gateway; gateway định tuyến hoặc ghép dữ liệu rồi gọi service. Mỗi chặng dùng địa chỉ thuộc mạng container, không dùng localhost của trình duyệt.

Gateway được đổi địa chỉ downstream ở file override:

**Code thật:** [compose.ha.yaml — dòng 25](<../../../compose.ha.yaml>)

```yaml
gateway:
  <<: *single-instance
  ports: !reset []
  environment:
    <<: *replica-environment
    Services__Tutor: http://service-lb:8082
    Services__Scheduling: http://service-lb:8084
    ReverseProxy__Clusters__identity__Destinations__primary__Address: http://service-lb:8081
    ReverseProxy__Clusters__tutor__Destinations__primary__Address: http://service-lb:8082
    ReverseProxy__Clusters__student__Destinations__primary__Address: http://service-lb:8083
    ReverseProxy__Clusters__scheduling__Destinations__primary__Address: http://service-lb:8084
    ReverseProxy__Clusters__notification__Destinations__primary__Address: http://service-lb:8085
```

`ports: !reset []` bỏ cổng host của gateway từ file nền: cổng 8080 công khai được service-lb nhận. `service-lb:8082` là listener đi Tutor; `8084` đi Scheduling. Các số này không có nghĩa API Tutor bên trong container tự chuyển sang cổng 8082; HAProxy nghe ở đó và chuyển tiếp tới cổng ứng dụng.

Số bản Scheduling được khai báo riêng:

**Code thật:** [compose.ha.yaml — dòng 58](<../../../compose.ha.yaml>)

```yaml
scheduling-service:
  <<: *single-instance
  deploy:
    replicas: 3
```

Ba replica là ba tiến trình API dùng chung dữ liệu Scheduling và Redis. Request đầu có thể tới replica A, lần confirm tới B; hold không được giữ riêng trong RAM A vì B sẽ không thấy. Outbox worker cũng cần khóa hàng database để nhiều process không tranh xử lý cùng việc.

HAProxy dùng [replicas.cfg](<../../../deploy/haproxy/replicas.cfg>) để kiểm tra readiness và chọn backend. Tuy vậy các service khác đang cấu hình một replica, database/Redis/broker không tự thành cụm dự phòng nhờ dòng replicas của Scheduling. “Có HA override” là mô tả một phần đường phục vụ có nhiều bản, không phải bằng chứng mọi thành phần chịu được mất một máy.

Volume database giữ dữ liệu ngoài lớp filesystem tạm của container. Thay image API không đồng nghĩa xóa bảng; xóa volume dữ liệu lại là thao tác khác hoàn toàn. Đây là lý do lệnh rebuild và lệnh hủy volume có tác động khác nhau đối với tài khoản, booking và lịch sử chat.
<!-- project-walkthrough:end -->

## Image, container và volume

**Image** là mẫu đóng gói ứng dụng/môi trường. **Container** là một bản đang chạy từ image. **Volume** là nơi dữ liệu được quản lý độc lập với vòng đời container.

Build lại image Scheduling cập nhật code; thay container PostgreSQL không nhất thiết xóa dữ liệu nếu volume vẫn được gắn. Ngược lại, xóa volume database có thể xóa dữ liệu thật dù source code vẫn nguyên.

Dockerfile backend dùng hai stage: SDK restore/publish, rồi runtime chạy DLL. Dockerfile frontend dùng Node build bundle, rồi Nginx phục vụ output. Browser không chạy Node backend của Vite trong container production; nó nhận file tĩnh từ Nginx.

## Compose ghép hệ thống

Compose khai báo service, image/build, environment, network, volume, dependency và healthcheck. YAML anchor `&api-common`/`*api-common` tái sử dụng cấu hình, giảm sao chép giữa service.

Base Compose chạy một instance mỗi API. Overlay `compose.ha.yaml` thay cấu hình một số thành phần, thêm HAProxy và tăng Scheduling lên 3. Overlay dùng tag `!reset` để bỏ published port của Gateway; cần Compose hỗ trợ cú pháp cấu hình này, không chỉ một trình YAML bất kỳ.

## Hai network và DNS

`backend` nối các thành phần HTTP; `data` nối API với DB/Redis. Docker DNS cho container gọi tên `identity-service`, `scheduling-db` thay vì IP thay đổi mỗi lần dựng.

`localhost` bên trong container nghĩa là chính container đó. Scheduling gọi `localhost:5432` không có nghĩa gọi PostgreSQL container khác. Connection string đúng trong Compose dùng `Host=scheduling-db;Port=5432`.

Trên máy Windows, nếu bật debug overlay thì `localhost:54324` được map vào scheduling-db:5432. Hai địa chỉ thuộc hai góc nhìn mạng khác nhau.

## Port mapping

`3000:80` nghĩa máy host cổng 3000 chuyển vào container cổng 80. `127.0.0.1:5050:80` chỉ bind loopback host, giảm khả năng máy khác trong mạng truy cập pgAdmin trực tiếp.

| Địa chỉ host | Nội dung |
|---|---|
| `http://localhost:3000` | Website Nginx |
| `http://localhost:8080` | Gateway trực tiếp ở base; public HAProxy ở HA |
| `http://localhost:8404/stats` | HAProxy stats khi dùng overlay HA |
| `http://localhost:8025` | Mailpit UI |
| `http://localhost:5050` | pgAdmin |
| `http://localhost:15672` | RabbitMQ Management |

Internal listeners 8081–8085 của HAProxy không tự là published host ports. `EXPOSE 8080` trong Dockerfile cũng không tự publish port ra ngoài.

## Đường đi trong cấu hình HA

```text
Browser :3000
  → Nginx web
  → service-lb:8080 (HAProxy public_api)
  → gateway:8080 (YARP)
  → service-lb:8084 (Scheduling pool)
  → một Scheduling replica khỏe :8080
  → PostgreSQL/Redis dùng chung
```

Đường đi qua HAProxy hai lần ở hai listener/role khác nhau không phải vòng lặp: lần đầu chọn Gateway, lần sau chọn service pool. Gateway cấu hình cluster trỏ tới các listener 8081–8085 của service-lb.

Không phải mọi HTTP client nội bộ đều tự chuyển sang HAProxy. Overlay chỉ override các URL được khai báo, còn một số directory/reminder client vẫn dùng DNS service mặc định. Không nên nói mọi request của mọi service chắc chắn đi qua leastconn.

## Least connections và health check

HAProxy dùng `leastconn`: ưu tiên server có ít connection đang hoạt động hơn. Khác round-robin chia lượt theo vòng, thuật toán này phản ứng phần nào với request chậm giữ connection lâu.

Nó kiểm `/health/ready`; `fall 2` loại sau hai lần lỗi liên tiếp, `rise 2` nhận lại sau hai lần tốt. DNS resolver Docker cập nhật backend địa chỉ theo chu kỳ. Failover có độ trễ phát hiện, không phải tức thì.

## Không retry mù các request ghi ở proxy

HAProxy retry-on conn-failure, còn Nginx HA tắt `proxy_next_upstream`. Ý định là tránh tự phát lại request ghi mà không biết server đã commit hay chưa. Frontend/backend có idempotency ở từng operation để xử lý kết quả không chắc chắn.

Một replica chết giữa confirm có thể khiến request hiện tại lỗi. Load balancer chọn replica khỏe cho request sau, không chuyển stack frame/transaction đang chạy của process cũ sang process mới.

## Scale-out nhờ trạng thái dùng chung

Ba Scheduling dùng cùng Scheduling DB và Redis. Một replica tạo hold, replica khác confirm vẫn đọc được hold. Outbox workers chia việc bằng khóa DB. Không giữ booking authority chỉ trong biến static của một process.

Nhưng khóa ghi toàn cục vẫn tuần tự hóa nhiều mutation, nên tăng replica không tương đương tăng gấp ba tốc độ ghi lịch. Replica giúp khả năng phục vụ và xử lý đọc/worker, trong khi bottleneck chung vẫn còn.

## Đây là HA của một phần hệ thống

Gateway, Identity, Tutor, Student, Notification, Redis, RabbitMQ và các DB đều một instance trong overlay. HAProxy cũng một instance. Mất datastore hoặc load balancer vẫn có thể làm hệ thống ngừng phục vụ.

Do đó tên chính xác là demo nhiều instance Scheduling và failover ở tầng đó, không phải HA toàn hệ thống. Muốn HA toàn bộ cần chiến lược riêng cho datastore replication, broker, gateway/load balancer và backup/recovery.

## Healthcheck và depends_on

`depends_on: service_healthy` đợi dependency đạt health lúc khởi động, không phải cam kết dependency không bao giờ chết sau đó. Service vẫn cần timeout/retry và cách xử lý lỗi khi chạy.

Notification readiness hiện kiểm database, không xác nhận consumer đang nối RabbitMQ hay SMTP gửi được. Gateway readiness cũng không lần lượt kiểm mọi upstream. Vì vậy container healthy chỉ chứng minh probe đã định nghĩa đạt, không chứng minh mọi use case thành công.
