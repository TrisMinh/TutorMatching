# 19. Bảo mật từng lớp: cơ chế nào đang có, cơ chế nào còn thiếu?

[Mục lục](../README.md)

<!-- project-walkthrough:start -->
## Gắn từng lớp bảo mật với một hành động thật

**Đăng nhập:** mật khẩu được hash tại Identity. **Đọc lịch:** JWT xác định người gọi, handler lọc theo người tham gia. **Gửi tin:** kiểm tra thành viên conversation và giới hạn nội dung. **Giữ chỗ:** token hold cộng kiểm tra owner. Những cơ chế này giải quyết các lỗ hổng khác nhau, không phải chỉ thêm một middleware là xong.

Một điểm có thể nhìn trực tiếp là cách lưu phiên trên trình duyệt:

**Code thật:** [browserSession.ts — dòng 20](<../../src/Web/TutorMatching.Web/src/api/browserSession.ts>)

```typescript
save(session, persistent) {
  if (typeof window === 'undefined') return;
  const shouldPersist = persistent ?? window.localStorage.getItem(sessionKey) !== null;
  const target = shouldPersist ? window.localStorage : window.sessionStorage;
  const other = shouldPersist ? window.sessionStorage : window.localStorage;
  other.removeItem(sessionKey);
  target.setItem(sessionKey, JSON.stringify(session));
},
```

`shouldPersist` chọn localStorage khi cần duy trì phiên; ngược lại chọn sessionStorage. `other.removeItem` xóa bản ở nơi còn lại để tránh hai phiên cạnh tranh. Cả hai kho đều được JavaScript của trang đọc được. Vì vậy chọn sessionStorage không tự loại bỏ tác động của XSS: mã độc chạy trong trang vẫn có thể đọc phiên khi tab đang mở.

Trong [MessagesScreen.tsx](<../../src/Web/TutorMatching.Web/src/shared/MessagesScreen.tsx>) nội dung chat được render dưới dạng giá trị văn bản JSX. Chuỗi `<script>...</script>` trong tin nhắn không nên được hiểu thành mã HTML để thực thi. Đây là một điểm phòng vệ cụ thể; nó không đủ để kết luận toàn ứng dụng không thể có XSS nếu nơi khác dùng API chèn HTML hoặc URL không an toàn.

**Rate limit áp dụng ở đâu?**

**Code thật:** [ServiceDefaultsExtensions.cs — dòng 37](<../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ServiceDefaultsExtensions.cs>)

```csharp
options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
    context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions { PermitLimit = 120, Window = TimeSpan.FromMinutes(1), QueueLimit = 0, AutoReplenishment = true }));
```

Policy auth đếm theo địa chỉ IP mà server thấy, 120 request/phút, không xếp hàng chờ. Bộ đếm nằm trong tiến trình; nhiều replica không tự dùng chung một ngân sách. Nếu proxy che IP thật và chưa có cấu hình forwarded headers phù hợp, nhiều người có thể bị nhìn thành cùng nguồn. Vì thế con số này phải được hiểu cùng đường đi Nginx/HAProxy/gateway.

**SQL injection và quyền truy cập là hai vấn đề:** EF và truy vấn có tham số giúp dữ liệu nhập vào không trở thành cú pháp SQL. Nhưng một truy vấn hợp lệ thiếu điều kiện owner vẫn có thể trả hồ sơ người khác. Membership trong ConversationEndpoints và owner trong BookingEndpoints mới trả lời “người này được xem bản này không”. Các mục phía dưới nối từng mối đe dọa với lớp tương ứng, không xem HTTPS hay JWT như lời bảo đảm cho mọi thứ.
<!-- project-walkthrough:end -->

## BOLA/IDOR — đổi ID để đọc dữ liệu người khác

BOLA là lỗi phân quyền ở mức object; IDOR là cách thường gặp khi người dùng đổi ID trong URL/body để truy cập object không thuộc mình. UUID khó đoán không chữa lỗi này.

Code booking, course, conversation, notification có nhiều kiểm ownership cụ thể. Đặc biệt chat query bắt buộc membership và không tin SenderUserId từ client. Nhưng internal Student lookup chỉ yêu cầu token, không kiểm quan hệ; nó là vùng cần gia cố nếu mạng nội bộ không còn được tin ở mức demo.

## Mass assignment — cho client sửa quá nhiều field

Nếu nhận nguyên entity UserAccount từ JSON rồi lưu, client có thể thử đặt Role Admin hoặc Status Active. Dự án dùng DTO riêng cho auth/booking, lấy owner từ token, tạo timestamp phía server. Đây là cách giảm bề mặt mass assignment.

Không phải DTO tự an toàn: nếu DTO cho sửa field nhạy cảm mà handler không kiểm thì vẫn có lỗi. Ví dụ settings kiểm Student không được đổi ProfileVisible/cancellation notice của Tutor.

## SQL injection và parameterization

SQL injection xảy ra khi input được ghép thành cú pháp SQL thay vì được coi là dữ liệu. LINQ và `FromSqlInterpolated`/`ExecuteSqlInterpolatedAsync` trong các đường đã đọc dùng parameterization cho giá trị.

Chuỗi C# có `$"... {value}"` chỉ an toàn theo ngữ nghĩa của API nhận `FormattableString` phù hợp; không nên suy rằng mọi interpolated string đều là SQL parameter. Nếu nối chuỗi rồi đưa vào API SQL raw thì phải đánh giá riêng.

Constraint và input validation giải quyết dữ liệu hợp lệ; parameterization giải quyết input không được trở thành lệnh. Hai lớp bảo vệ khác nhau.

## SSRF và giới hạn tài nguyên

**SSRF** xảy ra khi server bị dụ gọi địa chỉ do người ngoài kiểm soát, chẳng hạn dịch vụ nội bộ hoặc metadata máy chủ. HTTP client nghiệp vụ ở đây dùng base URL từ cấu hình và ID/route dự kiến, không phải API public “fetch URL bất kỳ”. Điều đó giảm một đường SSRF. Nếu sau này server tải ảnh từ avatar URL thì phải kiểm scheme, destination và redirect; validation ở browser không bảo vệ server.

**DoS** là làm cạn tài nguyên để người khác không dùng được dịch vụ. Rate limit, giới hạn body/độ dài, page size, batch và timeout đều liên quan. Một số endpoint course/booking list chưa phân trang đầy đủ, global write lock gây tranh chấp và payload avatar khá lớn. Vì vậy auth rate limiter chưa chứng minh hệ thống chống quá tải toàn diện.

**mTLS** là TLS mà cả client và server xác minh chứng thư của nhau, hữu ích để nhận diện workload. Nó khác JWT scope và chưa được cấu hình trong bản này. **OAuth 2.0** là framework ủy quyền; JWT tự phát hành không đồng nghĩa đã có authorization server OAuth/OIDC đầy đủ. Identity hiện là cơ chế tài khoản/token tự triển khai cho ứng dụng.

## XSS và token trong browser storage

XSS là JavaScript không mong muốn chạy trong origin ứng dụng. React hiển thị text thông thường có escaping; chat không render HTML tùy ý. Điều này giảm một đường tấn công nhưng không loại mọi XSS từ dependency, URL không được kiểm, hoặc mã frontend tương lai.

Access/refresh token hiện nằm trong sessionStorage hoặc localStorage tùy Remember me. JavaScript cùng origin đọc được cả hai. sessionStorage ngắn đời hơn, không tạo tính năng HttpOnly. Nếu có XSS, token có thể bị lấy.

Hướng cải tiến là BFF/cookie HttpOnly/Secure phù hợp cùng CSRF protection, CSP và rà soát DOM sinks. Đây là đề xuất, không phải cơ chế hiện tại. [OWASP HTML5 Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/HTML5_Security_Cheat_Sheet.html) giải thích rủi ro lưu dữ liệu nhạy cảm trong web storage.

## CSRF và CORS

CSRF là website khác khiến trình duyệt gửi một hành động dưới phiên người dùng. API hiện dùng Authorization bearer được client gắn thủ công, không có phiên auth cookie tự gửi cho mọi request; điều này khác mô hình cookie truyền thống nhưng không bảo vệ khỏi XSS.

CORS là cơ chế trình duyệt quản lý quyền đọc response giữa các origin. Nó không phải authentication, không ngăn curl/server khác gửi HTTP. Frontend dùng Vite/Nginx proxy `/api`, nên phần lớn request là same-origin; không thấy cấu hình CORS middleware đầy đủ trong Gateway hiện tại.

Nếu đổi sang browser gọi trực tiếp host API khác origin, phải thiết kế CORS phù hợp. Không dùng `AllowAnyOrigin` như một cách giải quyết phân quyền.

## Brute force, rate limit và proxy IP

Auth có fixed window 120 request/phút theo RemoteIpAddress, không queue. Email verification còn giới hạn 5 lần sai và 60 giây giữa resend. Messaging có 60 write request/phút theo sub.

Rate limiter in-memory tính theo instance. Thêm replica có thể tăng tổng lượng request được chấp nhận. Nginx có gửi X-Forwarded-For nhưng defaults chưa cấu hình xử lý forwarded headers đáng tin; RemoteIpAddress có thể là proxy thay vì IP cuối. Vì vậy giới hạn “theo IP người dùng” chưa được chứng minh xuyên toàn chuỗi proxy.

Đặt forwarded headers không kiểm proxy tin cậy cũng nguy hiểm vì client có thể giả IP. Giải pháp production cần đồng thời xử lý trusted proxies và bộ đếm phân tán nếu yêu cầu hạn mức toàn hệ thống.

## Secret management

Secret gồm JWT signing key, password DB, broker credential và SMTP credential. `.env` là nơi cấu hình local; `.gitignore` giúp tránh commit nhưng không mã hóa file và không ngăn người có quyền đọc ổ đĩa.

Compose hiện có fallback credential demo, dùng cùng biến LOCAL_ADMIN_PASSWORD cho nhiều DB và pgAdmin. POSTGRES_USER khởi tạo theo Docker image có quyền rất cao, nên tên `*_app` không tự chứng minh least privilege. Hướng triển khai thật cần user runtime hạn chế và user migration riêng.

Đổi JWT key làm token ký bằng key cũ không còn qua validation với cấu hình chỉ một key. Vì email-code HMAC cũng dùng key này, rotation có thể ảnh hưởng mã verification đang chờ. Nên tách khóa theo mục đích và có kế hoạch đổi khóa; chưa thấy key ring/JWKS trong bản này.

## TLS, network và container

TLS bảo vệ dữ liệu khi truyền, chống nghe lén/sửa trên đường. Compose demo dùng HTTP nội bộ và public local; không có TLS termination HTTPS được cấu hình đầy đủ ở stack này. HS256 không thay TLS vì người nghe lén vẫn có thể lấy bearer token và dùng lại.

Database không publish port trong stack cơ sở, admin UI bind loopback. Tuy nhiên `backend`/`data` là Docker network thông thường, không tự tạo zero-trust. Dockerfile runtime chưa khai báo USER non-root rõ, chưa cấu hình đầy đủ read-only filesystem/capability drop. Không nên mô tả hardening production là đã hoàn tất.

## Logging và dữ liệu cá nhân

Không nên log password, access/refresh token, raw hold proof, reset URL, connection string hoặc toàn bộ chat body. Trạng thái lỗi có thể lưu LastError trong outbox/reminder; nội dung exception từ dependency cần được xem xét để tránh rò dữ liệu.

Nginx đã loại log trang reset-password nhưng release hold còn đưa token vào query. Bảng audit tồn tại không đủ để nói có audit trail hoàn chỉnh, vì cần chứng minh các handler thực sự ghi và dữ liệu được bảo vệ khỏi chỉnh sửa.

## Avatar và upload

Frontend nhận ảnh, giảm kích thước tối đa 1024 px và tạo data URL. Student backend giới hạn chuỗi ảnh 2 triệu ký tự; Nginx cho body tối đa 3 MB. Client validation là trải nghiệm, server limit mới là lớp cưỡng chế với request tự tạo.

Tutor avatar mapping còn giới hạn 500 ký tự, khác Student. Vì vậy không nên khẳng định hai vai trò có cùng khả năng lưu data URL lớn. Base64 trong database thuận tiện demo nhưng tăng payload và dung lượng; object storage với validation nội dung là hướng khác.

## Cách đọc một nhận định bảo mật cho đúng

“Có JWT” chỉ nói có một cơ chế token. “Có RBAC” chỉ nói có kiểm vai trò. “Có Docker network” chỉ nói có phân đoạn kết nối. An toàn của thao tác cần xem đồng thời xác thực, quyền object, dữ liệu đầu vào, bí mật, truyền tải, concurrency và vận hành. Các chương hiện trạng ghi cụ thể giới hạn để tránh biến tên công nghệ thành bảo đảm không có căn cứ.
