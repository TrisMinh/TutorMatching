# Tutor và Student: hồ sơ, lịch rảnh và các ID liên quan

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Lưu lịch rảnh: từ giờ trên màn hình đến dữ liệu tìm kiếm

Tại [TutorLive.tsx — dòng 45](<../../../src/Web/TutorMatching.Web/src/features/tutor/TutorLive.tsx>) giao diện gửi cả danh sách `windows`. Window là khoảng cho phép tìm buổi học, chưa phải booking có học viên. Khi nhập giờ, giao diện ghép offset `+07:00` rồi gọi `toISOString()`: 19:00 Việt Nam trở thành 12:00Z cùng ngày, hai cách biểu diễn một thời điểm.

Phía domain thay toàn bộ lịch bằng danh sách mới:

**Code thật:** [TutorProfile.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Domain/TutorProfile.cs>)

```csharp
public void ReplaceAvailability(IEnumerable<AvailabilityWindow> replacements)
{
    var values = replacements.OrderBy(window => window.StartAtUtc).ToList();
    if (values.Any(window => window.TutorId != Id))
    {
        throw new InvalidOperationException("Every availability window must belong to this profile.");
    }

    for (var index = 1; index < values.Count; index++)
    {
        if (values[index - 1].EndAtUtc > values[index].StartAtUtc)
        {
            throw new InvalidOperationException("Availability windows cannot overlap.");
        }
    }

    availabilityWindows.Clear();
    availabilityWindows.AddRange(values);
}
```

`replacements` là danh sách thay thế, không phải chỉ một khoảng thêm vào. Nếu client bỏ các khoảng cũ khỏi payload thì ý nghĩa là không giữ chúng nữa. Các kiểm tra server vẫn cần dù frontend đã kiểm tra, vì API có thể được gọi trực tiếp.

Gateway đọc availability để sinh các buổi 60 phút. Khi tạo hold, Scheduling lại hỏi Tutor xem còn nhận dạy môn và giờ đó không. Lưu availability không tự sinh booking hoặc thông báo xác nhận.

Student có hồ sơ riêng gắn ID tài khoản. ID tài khoản trả lời “ai đăng nhập”; ID hồ sơ trả lời “bản thông tin học viên/gia sư nào”. Booking giữ các định danh riêng để kiểm tra quyền và quan hệ nghiệp vụ. Không thể lấy mọi biến tên `id` trong frontend thay thế cho nhau.
<!-- project-walkthrough:end -->

## Tài khoản không phải hồ sơ

Identity lưu người đăng nhập, Tutor/Student lưu thông tin cần cho dạy và học. Ví dụ tài khoản có User ID `U`, hồ sơ Tutor có Tutor ID `T`; `TutorProfile.UserId = U`. Khi tìm gia sư, frontend nhận `T`. Khi kiểm ai được sửa hồ sơ, server lấy `U` từ claim `sub`.

Lưu hai loại ID giúp mô hình rõ ràng nhưng tạo nguy cơ lập trình viên so nhầm. So `booking.TutorId` với `sub` là sai nếu một bên là profile ID và bên kia là account ID. Booking có `TutorUserId` riêng phục vụ kiểm người tham gia.

## TutorProfile

Hồ sơ gồm tên hiển thị, giới thiệu, kinh nghiệm, avatar, trạng thái, môn dạy và availability. Các endpoint `/me` dùng User ID từ token, nên body không được dùng để chọn chủ sở hữu khác.

`PUT /tutors/me` là upsert: chưa có thì tạo, đã có thì cập nhật. **Upsert** là kết hợp insert/update theo điều kiện nhận diện. Database có unique User ID để một tài khoản không sở hữu nhiều hồ sơ cùng loại ngoài ý muốn.

## Subject và TutorSubject

Subject là danh mục môn. TutorSubject nói gia sư nào dạy môn nào và trình độ tương ứng. Một môn có nhiều gia sư, một gia sư có nhiều môn: đây là quan hệ nhiều–nhiều được biểu diễn qua bảng liên kết.

Endpoint thay môn kiểm ID môn đang hoạt động, không trùng và proficiency hợp lệ. Trình độ trong request hiện dùng enum dạng số ở client. Không nên gửi chuỗi bất kỳ rồi nghĩ compiler TypeScript sẽ bảo vệ backend.

Tutor Program còn bổ sung các môn catalog khi khởi động nếu chưa có. Đây là seed dữ liệu tham chiếu trong code, khác với script tạo tài khoản/course demo.

## Availability là khoảng có ngày cụ thể

Một window có start/end UTC. Endpoint nhận cả danh sách, sắp xếp và kiểm không chồng lấn, không có khoảng đảo chiều, mốc phút theo lưới 30 và không có giây/millisecond khác 0.

Ví dụ `[09:00, 11:00)` và `[11:00, 13:00)` được phép vì chỉ tiếp giáp. `[09:00, 11:00)` và `[10:30, 12:00)` bị từ chối. Dữ liệu không mô tả lịch lặp “thứ Hai hằng tuần” tự động; đó là một chức năng khác cần mô hình recurrence.

Thay availability không tự dời/xóa booking đã xác nhận. Booking đã có là dữ liệu của Scheduling. Luồng confirm đọc lại availability để không chỉ tin ảnh chụp lúc tạo hold, nhưng thay availability hiện không đi qua cùng khóa ghi toàn cục `/courses` và `/bookings`; vẫn cần hiểu giới hạn race ở thời điểm kiểm.

## Kiểm availability để booking

API internal kiểm Tutor active, dạy subject, khoảng 60 phút nằm trong window, không đụng course đang dạy và không đụng course Student đang tham gia. Nó dùng token của Student để biết lịch course nào của Student phải xét.

Điều này giải thích vì sao truyền Authorization qua dependency có ý nghĩa nghiệp vụ: nếu thay tùy tiện bằng một token Service không có User ID phù hợp, kiểm course của Student sẽ không còn cùng ý nghĩa.

## Profile visibility

Settings visibility nằm ở Identity. Search Tutor gọi directory lấy danh sách tài khoản ẩn để bỏ khỏi kết quả. Course list cũng lọc theo visibility.

Tuy nhiên `GetByIdAsync` của Tutor hiện chỉ kiểm status Active, không kiểm visibility từ Identity. Do đó “ẩn khỏi tìm kiếm” chưa đồng nghĩa “không ai có thể đọc hồ sơ bằng URL trực tiếp”. Đây là khác biệt quan trọng khi giải thích một tùy chọn riêng tư.

## StudentProfile và bootstrap

Student lưu tên, avatar, education level, learning goal, timezone và interests. `StudentProfileBootstrap.EnsureAsync` tạo hồ sơ mặc định từ account đã active khi chưa có. Tên ưu tiên tên đăng ký, nếu không có dùng phần trước `@` của email; timezone mặc định `Asia/Ho_Chi_Minh`.

Hai màn hình có thể đồng thời gọi profile lần đầu. Cả hai thấy chưa có, cùng thử insert. Unique constraint chặn một bản; code bắt lỗi duplicate, detach bản vừa tạo và đọc hàng đã được request kia lưu. Đây là ví dụ cụ thể của “kiểm trước rồi vẫn cần constraint”.

Vì bootstrap, `GET /students/me` có thể gây tạo dữ liệu mặc định. Theo nguyên tắc API thuần túy GET thường chỉ đọc; hiện trạng này cần được biết khi phân tích side effect.

Frontend `ProfileCompletionGate` cho Student đi tiếp, còn Tutor bị kiểm hồ sơ trước khi dùng các màn chính. Tài liệu cũ nói mọi tài khoản mới đều phải qua màn hoàn thiện không hoàn toàn đúng với code hiện tại.

## Interests và saved tutors

Interests là các môn học sinh quan tâm cùng mức ưu tiên. SavedTutor lưu cặp Student ID và Tutor ID; thao tác lưu kiểm gia sư tồn tại qua API Tutor. Unsave xóa liên kết saved, không xóa Tutor.

Không có foreign key xuyên sang Tutor DB. Nếu trạng thái gia sư thay đổi, các read flow phải xử lý tài nguyên không còn sẵn; không được giả định một FK liên database sẽ tự dọn giúp.

## Xem hồ sơ học sinh liên quan

Public endpoint `/bookings/{id}/student-profile` yêu cầu Tutor và chỉ lấy booking có `TutorUserId` đúng người gọi trước khi đọc Student. Đây là kiểm quyền theo tài nguyên cụ thể.

Nhưng internal `/students/by-user/{userId}` hiện chỉ `RequireAuthorization`, không tự kiểm quan hệ booking. Không expose internal qua Gateway giúp giảm truy cập từ ngoài, song người có quyền vào mạng nội bộ và token hợp lệ có thể có phạm vi rộng hơn mong muốn. Đây là phần cần siết nếu triển khai thật.

Nguồn: `TutorEndpoints.cs`, `TutorProfile.cs`, `StudentEndpoints.cs`, `StudentProfileBootstrap.cs`, hai DbContext và `ProfileCompletionGate.tsx`.
