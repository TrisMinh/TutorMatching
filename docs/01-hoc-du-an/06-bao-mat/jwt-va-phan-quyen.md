# JWT, mật khẩu và phân quyền: hiểu từng lớp bằng ví dụ

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Một request đặt lịch phải qua những cửa kiểm tra nào?

Khi học viên bấm xác nhận, API client gửi access token bằng header Bearer. Middleware dùng cấu hình thật này để đọc token:

**Code thật:** [ServiceDefaultsExtensions.cs](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ServiceDefaultsExtensions.cs>)

```csharp
    ValidateIssuer = true,
    ValidIssuer = jwtOptions.Issuer,
    ValidateAudience = true,
    ValidAudience = jwtOptions.Audience,
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
    ValidateLifetime = true,
    ClockSkew = TimeSpan.FromSeconds(jwtOptions.ClockSkewSeconds),
    NameClaimType = "sub",
    RoleClaimType = "role",
};
```

`ValidateIssuer` kiểm tra bên phát hành, `ValidateAudience` kiểm tra bên được nhận, `ValidateIssuerSigningKey` kiểm tra chữ ký, `ValidAlgorithms` chỉ chấp nhận HS256, `ValidateLifetime` kiểm tra thời hạn. `NameClaimType="sub"` và `RoleClaimType="role"` nối các trường JWT với danh tính và vai trò trong backend.

Ví dụ tự sửa `role` từ Student thành Tutor trong payload JWT: phần JSON có thể sửa được nhưng chữ ký không còn khớp. Việc giải mã để nhìn thấy nội dung không đồng nghĩa tạo được token hợp lệ. JWT đang dùng chữ ký bảo đảm tính toàn vẹn, không mã hóa nội dung để giấu email hay ID.

Sau cửa token còn hai cửa nghiệp vụ. Route tạo hold yêu cầu Student. Handler confirm trong [BookingEndpoints.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs>) kiểm tra hold/booking thuộc đúng người và token hold khớp. Minh cũng là Student nhưng không được xác nhận hold của Lan chỉ bằng cách biết ID. Đây là khác biệt giữa kiểm tra role và kiểm tra quyền trên tài nguyên cụ thể.

Worker nhắc lịch sử dụng tài khoản kỹ thuật với role Service và scope reminders.read ở [AccountDirectoryClient.cs](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Security/AccountDirectoryClient.cs>). Scope chỉ công việc được phép, không phải một vai trò học viên giả. Tuy vậy không phải mọi endpoint có chữ internal hiện đều yêu cầu scope chuyên biệt; cần đọc policy của từng route, không suy ra bảo mật từ tên URL.

Do các service dùng shared signing key, cấu hình issuer/audience/key phải khớp. Một service cấu hình sai có thể trả 401 dù cùng token gọi service khác được. Khóa chung cũng có nghĩa service nắm khóa ký nằm trong cùng vùng tin cậy; đây chưa phải kiến trúc mỗi service chỉ giữ public key.
<!-- project-walkthrough:end -->

## Ba thao tác mật mã khác nhau

**Hash** biến input thành dấu kiểm một chiều. Khi đăng nhập, hệ thống kiểm password nhập vào với password hash; không giải mã hash để lấy password cũ.

**Encryption — mã hóa** biến dữ liệu thành dạng khó đọc và có thể giải mã bằng khóa phù hợp. TLS bảo vệ dữ liệu trên đường truyền. Dự án không dùng JWT ký thông thường để giấu nội dung claim.

**Signature/MAC — ký hoặc mã xác thực** giúp kiểm dữ liệu có bị sửa và có do bên giữ khóa hợp lệ tạo ra không. HS256 dùng HMAC với bí mật chung. Ai giữ secret xác minh HS256 cũng có khả năng tạo token có MAC hợp lệ; đây là khác biệt với ký bất đối xứng.

## JWT gồm gì?

JWT có dạng `header.payload.signature`, ba phần Base64URL. Header nói thuật toán, payload chứa claims, signature/MAC bảo vệ tính toàn vẹn. Base64URL là biểu diễn dữ liệu, không phải mã hóa bí mật. Người có token thường đọc được email/role trong payload.

Ví dụ ý nghĩa payload, không phải token thật:

```json
{
  "sub": "account-uuid",
  "email": "lan@example.test",
  "role": "Student",
  "iss": "tutormatching.identity",
  "aud": "tutormatching.api",
  "jti": "token-uuid",
  "sid": "refresh-family-uuid",
  "exp": 1796472900
}
```

`sub` là account ID, `iss` bên phát, `aud` đối tượng API được dùng, `exp` thời điểm hết hạn dạng Unix seconds, `jti` định danh token, `sid` family phiên. `role` là quyền cấp vai trò, không phải quyền đối với mọi object cụ thể.

## Server validate gì?

`ServiceDefaultsExtensions` cấu hình kiểm issuer, audience, signing key, thuật toán chỉ HS256 và lifetime. `MapInboundClaims = false` giúp dùng trực tiếp tên claim `sub`/`role`; NameClaimType và RoleClaimType được đặt rõ.

Secret phải có ít nhất 32 byte theo `JwtOptions.Validate`. 32 byte không đồng nghĩa 32 ký tự trong mọi encoding, và đủ chiều dài không thay thế yêu cầu ngẫu nhiên khó đoán. Defaults có các khóa demo trong cấu hình; không được dùng nguyên trên public deployment.

Clock skew 30 giây cho phép sai lệch nhỏ giữa đồng hồ các máy. Token hết hạn có thể còn được chấp nhận trong khoảng tolerance cấu hình; không nên hứa chặn đúng từng millisecond của exp. Các kiểm tra nền này phù hợp hướng dẫn [JWT bearer của ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0).

## Authentication khác authorization

Authentication trả lời “đây có phải Lan với account U không?”. Authorization trả lời “Lan có được hủy booking B không?”. Token hợp lệ mới giải quyết phần đầu.

Ví dụ Lan là Student, booking B thuộc Huy. Policy RequireRole Student không chặn được Lan vì đúng vai trò. Handler phải so `StudentUserId`/`TutorUserId` của B với `sub` của Lan. Đây là **resource ownership**.

Với conversation, kiểm quyền là membership: `sub` nằm trong hai người của cuộc trò chuyện. Với notification, kiểm recipient. Với course, Tutor có role đúng vẫn phải sở hữu TutorProfile của course.

## Ma trận trách nhiệm kiểm quyền

| Thao tác | Vai trò | Kiểm đối tượng |
|---|---|---|
| Sửa Tutor `/me` | Tutor | User ID lấy từ token |
| Tạo hold/confirm | Student | Hold owner và proof |
| Hủy booking | Người đã xác thực | Một trong hai participant, thời gian/policy |
| Đổi status course | Tutor | Tutor profile sở hữu course + version |
| Rút course | Student | Enrollment của chính account |
| Đọc/gửi chat | Student/Tutor | Membership conversation |
| Mark notification read | Đã xác thực | Recipient chính là người gọi |
| Account directory | Service | Claim scope `identity.directory` |

## Access token và refresh token

Access là vé ngắn hạn gửi qua `Authorization: Bearer ...` để gọi API. Bearer nghĩa là người cầm token có thể sử dụng quyền trong token; phải bảo vệ token như thông tin xác thực.

Refresh là chuỗi ngẫu nhiên dùng với Identity, không phải JWT access. Database lưu SHA256 của chuỗi refresh ngẫu nhiên 32 byte. Với secret ngẫu nhiên độ mạnh cao, hash nhanh phù hợp cho lookup; password người dùng có thể đoán được nên cần password hasher chuyên dụng. Hai trường hợp không nên áp cùng một công thức máy móc.

Rotation tạo refresh mới, thu hồi cũ, liên kết family. Replay refresh cũ thu hồi family. Tuy nhiên defaults không tra family/session DB cho mọi access request, nên thu hồi refresh chỉ ngăn xin access mới theo đường đó, không xóa hiệu lực access đã phát ngay lập tức.

## Token của service

`AccountDirectoryClient.CreateToken` tạo token 2 phút, sub `backend-worker`, role `Service`, scope do caller cung cấp. Một số endpoint yêu cầu scope `identity.directory` hoặc `reminders.read`.

Scope là nhãn năng lực được kiểm ở endpoint. Khác role Student/Tutor, nó diễn tả công việc hệ thống được phép làm. Tuy nhiên token này vẫn dùng cùng secret HS256 với token người dùng. Một service bị chiếm và lộ secret có thể gây phạm vi ảnh hưởng lớn; scope không ngăn bên đã có khả năng ký tự chọn claim khác.

Không có mTLS/PKI trong bản căn cứ. Nhánh bảo mật nâng cao được README nhắc đến không phải bằng chứng chức năng đó có trong commit đang giảng.

## Gateway không thay thế kiểm quyền service

Gateway đăng ký authentication, search endpoint có policy riêng. Proxy route trong appsettings chưa áp AuthorizationPolicy chung. Service đích là nơi kiểm role/owner cho nghiệp vụ.

Một response 401 có thể đến từ service đích dù request đã đi qua Gateway. Không có nguyên tắc “đã qua Gateway thì tin toàn bộ header UserId do client gửi”. `sub` chỉ đáng tin sau validate chữ ký/cấu hình đúng.

## Frontend guard không phải lớp bảo mật cuối

`ProtectedRoute` đọc session/role trong browser storage để điều hướng. Người dùng có thể sửa storage hoặc bật cấu hình dev bypass guard; backend vẫn phải kiểm thật. TypeScript role và nút bị disable không thể thay endpoint policy.

Tài khoản chỉ nên được tự đăng ký Student/Tutor; endpoint có whitelist rõ, ngăn gửi `Admin` hoặc enum numeric bất ngờ để tự nâng quyền. Đây là ví dụ backend từ chối một field nhạy cảm ngay ở boundary.
