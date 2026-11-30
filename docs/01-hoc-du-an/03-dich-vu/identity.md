# Identity: từ tài khoản mới đến phiên đăng nhập an toàn

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Tài khoản đi từ đăng ký đến được phép đăng nhập như thế nào?

Đăng ký được xử lý ở Identity. Đoạn ghi tài khoản thật là:

**Code thật:** [RegisterAsync.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Application/RegisterAsync.cs>)

```csharp
var passwordHash = passwordHasher.HashPassword(request.Email.Trim(), request.Password);
var account = UserAccount.Register(request.Email, passwordHash, role, timeProvider.GetUtcNow());
account.SetDisplayName(request.FullName);
account.RequireEmailVerification(timeProvider.GetUtcNow());
dbContext.UserAccounts.Add(account);
await dbContext.SaveChangesAsync(cancellationToken);
await emailVerification.IssueAsync(account, cancellationToken);
if (transaction is not null) await transaction.CommitAsync(cancellationToken);
```

`HashPassword` tạo dữ liệu kiểm tra mật khẩu. `Register` tạo tài khoản; `RequireEmailVerification` yêu cầu xác minh; `Add` đưa thực thể vào bộ theo dõi EF; `SaveChangesAsync` ghi database. Có dòng tài khoản chưa có nghĩa được đăng nhập: login còn kiểm tra đã xác minh hay chưa.

Ví dụ Lan đăng ký Student: Identity biết Lan là ai, mật khẩu hợp lệ không và vai trò gì. Student service giữ hồ sơ học viên, sở thích môn học. Hai nhóm dữ liệu không nằm chung một bảng chỉ vì cùng mô tả Lan.

[EmailVerificationService.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Verification/Application/EmailVerificationService.cs>) tạo mã sáu chữ số, hạn 10 phút, tối đa 5 lần sai và dùng HMAC gắn với tài khoản để lưu bằng chứng đối chiếu. [VerifyAsync.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Verification/Application/VerifyAsync.cs) kiểm tra mã rồi chuyển trạng thái tài khoản; endpoint chỉ tiếp nhận và gọi use case. Mã của Lan không kích hoạt được tài khoản bất kỳ.

Sau login, [TokenService.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Infrastructure/Security/TokenService.cs>) cấp access token và refresh token. Access token đi cùng request nghiệp vụ; refresh token xin access token mới. Thu hồi refresh session không khiến mọi access JWT đã cấp biến mất tức thì: các service còn dựa vào chữ ký và thời hạn JWT. Các phần bên dưới giải thích từng bước này sâu hơn, gắn với các file vừa nêu.
<!-- project-walkthrough:end -->

## Trách nhiệm và dữ liệu

Identity giữ `user_accounts`, `refresh_sessions`, `email_verifications`, `password_resets`, `account_settings` và cấu trúc `security_audit_events`. Nó không giữ môn dạy hoặc learning goal. Các dữ liệu đó thuộc Tutor/Student.

Email được trim và chuẩn hóa chữ hoa để so tính duy nhất. Nhờ unique index trên normalized email, hai request đồng thời đăng ký cùng địa chỉ vẫn không tạo hai tài khoản, kể cả cả hai đã vượt qua bước kiểm trước đó.

Mật khẩu được hash qua `PasswordHasher<string>` của ASP.NET Core Identity. Hash là kết quả kiểm tra một chiều; database không giữ mật khẩu để giải mã lại. Không dùng SHA256 thuần để hash mật khẩu người dùng trong luồng đăng ký.

## Đăng ký chưa phải được đăng nhập ngay

`POST /api/v1/auth/register` nhận email, password, role và tên tùy chọn. Use case [RegisterAsync.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Application/RegisterAsync.cs) kiểm password 12–128 ký tự, role chỉ Student hoặc Tutor, rồi tạo tài khoản.

Factory domain `UserAccount.Register` ban đầu tạo Active, nhưng endpoint gọi ngay `RequireEmailVerification` trong transaction để chuyển thành `PendingVerification`. Vì vậy đọc riêng unit test factory mà kết luận tài khoản public đăng ký xong là Active sẽ sai.

Luồng thực tế:

```text
Request đăng ký
  → kiểm input/email trùng
  → hash password
  → tạo account PendingVerification
  → tạo và gửi mã email
  → lưu mã hash và commit
  → trả 201, chờ người dùng xác minh
```

SMTP không phải tài nguyên tham gia transaction PostgreSQL. Nếu email được gửi nhưng database commit sau đó lỗi, người dùng có thể nhận mã không sử dụng được. Đó là một khoảng lỗi phân tán còn tồn tại; transaction database không thể “thu hồi email đã gửi”.

## Xác minh email sáu chữ số

`EmailVerificationService` tạo mã bằng bộ sinh số ngẫu nhiên mật mã, định dạng đủ 6 chữ số kể cả số 0 đầu. Mã hết hạn sau 10 phút, tối đa 5 lần sai. Gửi lại cần đợi 60 giây và thay mã cũ.

Không lưu mã thô. Mã được HMAC-SHA256 cùng User ID và chuỗi phân biệt mục đích, dùng secret cấu hình. Sáu chữ số có không gian nhỏ, nên HMAC có khóa giúp tránh việc ai chỉ lấy được database có thể dễ dàng thử toàn bộ mã như với hash không khóa. Giới hạn số lần thử vẫn cần vì endpoint online có thể bị đoán mã.

Khi xác minh, tài khoản được khóa hàng `FOR UPDATE` trong transaction. Hai request nhập mã đồng thời không được tùy ý cùng tiêu thụ mã. So sánh dùng `FixedTimeEquals`, sau thành công đổi Active và xóa bản ghi verification.

## Login

Login tìm tài khoản qua normalized email và kiểm hash password. Sai thông tin trả 401 chung. Tài khoản disabled không được đăng nhập. Đúng password nhưng chưa verify trả 403 với code `email_verification_required`.

Thành công tạo access token và refresh token, lưu **hash refresh token** trong database, cập nhật thời gian đăng nhập. Access token có các claim `sub`, `email`, `role`, `jti`, `sid`; ý nghĩa chi tiết ở chương JWT.

Trong cấu hình hiện tại access token sống 15 phút, refresh token sống 7 ngày. Chúng có mục đích khác nhau: access dùng gọi API, refresh dùng xin access mới.

## Refresh rotation và phát hiện dùng lại

Giả sử refresh A đang hoạt động. Client dùng A, server thu hồi A và tạo B cùng `FamilyId`, tức cùng một chuỗi phiên. Client phải thay A bằng B.

Nếu A được gửi lại sau khi đã bị thay, code thu hồi cả family. Đây là cách xử lý nghi ngờ token bị sao chép. Tác dụng phụ là hai tab cùng dùng một refresh token cũ có thể vô tình tạo tình huống giống replay; frontend chỉ gom refresh trong cùng instance GatewayClient, chưa có khóa xuyên mọi tab.

Identity khóa account, khóa advisory theo family và khóa session khi cần. **Advisory lock** là khóa do ứng dụng đặt tên/khóa số để các transaction cùng tuân thủ một quy tắc phối hợp; nó không tự bảo vệ code bỏ qua việc lấy khóa.

## Logout và giới hạn thu hồi

`/auth/revoke` nhận refresh token, băm và thu hồi session tìm được. Frontend xóa storage trong `finally`, nên kể cả request revoke lỗi thì giao diện local vẫn đăng xuất.

Access JWT đã phát không tự biến mất. Defaults kiểm chữ ký/issuer/audience/lifetime nhưng không tra trạng thái `sid` của mọi request. Vì vậy không được hứa logout hoặc đổi mật khẩu làm mọi access token mất hiệu lực tức thì. Các token còn hạn có thể vẫn hợp lệ ở endpoint chỉ validate JWT.

## Quên và đặt lại mật khẩu

Forgot-password trả thông điệp chung: nếu có tài khoản hoạt động sẽ gửi email. Token reset là ngẫu nhiên 32 byte, database lưu hash, hết hạn sau 30 phút. Mỗi account có thời gian chờ 60 giây giữa các lần tạo; token chưa dùng cũ được đánh dấu hết sử dụng.

Reset kiểm token tồn tại, chưa dùng, chưa hết hạn và account còn hoạt động; sau đó hash password mới, đánh dấu mọi token reset chưa dùng đã dùng và thu hồi refresh session. Các bước dữ liệu nằm trong transaction và khóa account để giảm race.

Nginx tắt access log đối với trang `/auth/reset-password`, giảm nguy cơ token trong URL bị ghi vào access log của web. Điều này không chứng minh token không thể xuất hiện ở mọi log/proxy/browser history khác.

## Settings và optimistic concurrency

Settings gồm email reminder, in-app notification, enrollment alert, profile visibility, cancellation notice và version. Student không được thay đổi cài đặt chỉ dành cho Tutor.

Ví dụ hai tab đều tải version 4. Tab A lưu trước, server tăng 5. Tab B gửi version 4 thì nhận 409 để không âm thầm ghi đè thay đổi A. Đây là **optimistic concurrency**: không khóa record suốt lúc người dùng đang suy nghĩ; chỉ phát hiện phiên bản cũ lúc ghi.

## API nội bộ cho worker

Account directory trả email, trạng thái active, role, tên và preferences. Endpoint yêu cầu role `Service` cùng scope `identity.directory`. Service gọi không truy cập trực tiếp Identity DB.

Đây là nguồn dữ liệu để reminder quyết định còn nên gửi email hay không và để Student bootstrap hồ sơ. Việc Identity tắt có thể ảnh hưởng những luồng cần directory ngay lúc chạy, dù dữ liệu booking đã lưu vẫn còn.

Nguồn: `AuthEndpoints.cs`, `AccountEndpoints.cs`, `EmailVerificationEndpoints.cs`, `TokenService.cs`, `EmailVerificationService.cs`, `IdentityDbContext.cs`.
