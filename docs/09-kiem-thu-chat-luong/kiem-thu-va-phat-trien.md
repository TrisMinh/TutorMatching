# 24. Kiểm thử chứng minh điều gì và một thay đổi đi qua những lớp nào?

[Mục lục](../README.md)

<!-- project-walkthrough:start -->
## Một test trong dự án chứng minh điều gì, và không chứng minh điều gì?

Đây là test thật của quy tắc buổi học 60 phút:

**Code thật:** [TimeSlotTests.cs — dòng 20](<../../tests/Scheduling/TutorMatching.Scheduling.Tests/TimeSlotTests.cs>)

```csharp
public void CreateRejectsNonSixtyMinuteDuration(int minutes)
{
    var start = new DateTimeOffset(2026, 11, 15, 8, 0, 0, TimeSpan.Zero);

    Assert.Throws<ArgumentException>(() => TimeSlot.Create(start, start.AddMinutes(minutes)));
}
```

Tham số minutes đến từ InlineData 45 và 90 ngay phía trên hàm. Test tạo mốc bắt đầu, gọi TimeSlot.Create với thời lượng sai và mong có ArgumentException. Nó kiểm tra quy tắc domain bằng lời gọi hàm, không mở trình duyệt, không gọi gateway, không đụng Redis. Nếu test này pass thì kết luận đúng là domain từ chối hai thời lượng đó; chưa thể kết luận nút đặt lịch hoạt động xuyên hệ thống.

Test Redis kiểm tra tình huống hai người cùng giữ một gia sư:

**Code thật:** [RedisBookingHoldStoreIntegrationTests.cs — dòng 26](<../../tests/Scheduling/TutorMatching.Scheduling.Tests/RedisBookingHoldStoreIntegrationTests.cs>)

```csharp
var attempts = await Task.WhenAll(
    store.TryCreateAsync(Guid.NewGuid(), Guid.NewGuid(), tutorId, tutorUserId, subjectId, start, CancellationToken.None),
    store.TryCreateAsync(Guid.NewGuid(), Guid.NewGuid(), tutorId, tutorUserId, subjectId, start, CancellationToken.None));

Assert.Single(attempts, result => result.Created);
Assert.Single(attempts, result => !result.Created);
```

Hai TryCreateAsync chạy đồng thời với cùng tutor/subject/start, khác học viên. Hai Assert phía sau yêu cầu đúng một thành công và một thất bại. Đây là bằng chứng gần với tranh chấp thật hơn việc chỉ kiểm tra hàm dựng tên key.

Nhưng ở đầu file, nếu thiếu TEST_REDIS_CONNECTION, hàm return ngay. Một báo cáo tổng thể xanh có thể chưa chạy phần Redis. Khi có cấu hình, test dùng FLUSHDB trước khi thử, nên nó cần Redis dành riêng cho kiểm thử. Đây là điều kiện giải thích ý nghĩa test hiện hữu, không phải yêu cầu người đọc tự chạy vào dữ liệu đang dùng.

Các test outbox/recovery kiểm tra lớp khác; test frontend kiểm tra trạng thái UI; script HTTP kiểm tra tuyến giao tiếp. Không có một loại test nào tự thay thế tất cả. Trong lần chỉnh tài liệu này, việc xác minh tập trung vào mã nguồn, liên kết và tính nhất quán của giải thích; không lấy việc đọc file test làm kết quả chạy test.
<!-- project-walkthrough:end -->

## Các tầng kiểm thử bằng chính ví dụ dự án

**Unit test** kiểm quy tắc nhỏ không cần toàn bộ hệ thống. `TimeSlotTests` kiểm độ dài/mốc giờ; `BookingTests` kiểm chuyển trạng thái; `RefreshSessionTests` kiểm rotation. Khi test này xanh, biết hàm đó đáp ứng case đã viết, chưa biết Redis hay SQL constraint chạy đúng.

**Integration test** kiểm nhiều thành phần ghép nhau: API qua test host, EF với database, Redis Lua hoặc worker transaction. Phải nhìn dependency thật được dùng. EF InMemory không thực thi GiST exclusion constraint của PostgreSQL.

**Contract/API test** gửi HTTP và kiểm request/response/quyền. Postman Smoke và Messaging là ví dụ luồng được lưu thành collection. **E2E** dùng browser thao tác từ UI qua API/DB, thường bằng Playwright. **Visual test** kiểm bố cục/ảnh, không thay kiểm tính đúng lịch.

## Các nhóm bằng chứng trong repository

| Nhóm | Ví dụ file | Điều được thiết kế để kiểm |
|---|---|---|
| Identity | IdentityApiTests, EmailVerificationTests, AccountRecoveryTests | Register/login, replay refresh, mã email, reset |
| Domain | TutorProfileTests, StudentProfileTests, BookingTests | Validation và invariant cục bộ |
| Redis | RedisBookingHoldStoreIntegrationTests | Hai hold cùng Tutor/slot, chỉ một chủ |
| Outbox | OutboxRecoveryTests | Claim nhiều worker, rollback/commit booking + outbox |
| Notification | BookingEventProjectorTests, MultiInstanceRecoveryTests | Duplicate/sai thứ tự, nhiều worker chia việc |
| Reminder | ReminderRecipientTests | Không gửi khi recipient không còn hợp lệ hoặc tắt email |
| Gateway | GatewayRoutingTests, SlotComposerTests | Route public/internal và tính slot |
| Frontend | GatewayClient, resilientFetch, browserSession tests | Session, retry và cách gọi API |
| UI | MessagesScreen, AuthRoutes, StudentRoutes tests | Hành vi component với dữ liệu kiểm thử |

## Test “xanh” có thể chưa chạy phần tích hợp thật

Một số test đọc `TEST_REDIS_CONNECTION`, `TEST_SCHEDULING_DB`, `TEST_NOTIFICATION_DB`. Nếu thiếu biến, test `return` sớm. Runner có thể báo thành công dù phần Redis/PostgreSQL không thực hiện.

Vì vậy báo cáo kiểm thử phải nêu biến/dependency đã có và case nào thực sự chạy. Không chỉ chép tổng Passed rồi nói mọi race condition đã được chứng minh.

Test Redis hiện gọi `FLUSHDB`. Đó là xóa dữ liệu Redis database được trỏ tới. Chỉ dùng database/instance test có thể bỏ, không trỏ vào Redis chứa hold/khóa của stack đang phục vụ người dùng.

## Mock và thật khác nhau ở đâu?

Test ReminderWorker dùng `CountingSender` chứng minh nhiều worker không gọi sender trùng trong tình huống test. Nó không chứng minh SMTP thật không gửi trùng khi process chết đúng sau khi máy chủ mail đã nhận thư.

Test API dùng fake email sender chứng minh luồng verification logic không cần gửi thư ra mạng. Nó không xác nhận credential Gmail hoặc STARTTLS thực tế. Những giới hạn này không làm test vô ích; chúng xác định phạm vi bằng chứng đúng.

## Các script kiểm chứng live

Repository có verify-account-features, verify-courses, verify-course-lifecycle, verify-my-courses, verify-schedule-conflicts, verify-tutor-workflow, verify-messaging, verify-ha và verify-database-recovery.

Các script có thể tạo fixture, ghi dữ liệu hoặc dừng replica. `verify-ha` chủ động dừng Scheduling để kiểm failover. Helper recovery tạo proxy loopback tạm và database test. Chúng không phải lệnh chỉ đọc; không cần chạy chúng để tiếp nhận lời giải thích trong giáo trình này.

Helper recovery còn giả định tên network `tutormatching_data`; đổi Compose project name có thể làm giả định sai. Một script nằm trong repo không tự tương thích mọi máy/mọi cách khởi động.

## Một ví dụ thay đổi được giải thích xuyên tầng

Giả sử yêu cầu mới là booking dài 90 phút. Không thể chỉ đổi label “60 minutes” trên UI. Các vị trí liên quan gồm:

1. `TimeSlot.Create` đang bắt 60 phút.
2. Hold metadata và endAt đang AddHours(1).
3. Gateway SlotComposer sinh candidate 60 phút.
4. Tutor availability validation cũng AddHours(1).
5. SQL check constraint đang yêu cầu end bằng start + 60 phút.
6. Các key Redis dựa giả định overlap trên lưới hiện tại.
7. DTO/UX, test và tài liệu phải cùng nói một quy tắc.

Nếu chỉ sửa domain mà quên constraint, API có thể validate được rồi fail khi insert. Nếu chỉ sửa UI, server vẫn từ chối. Đây là lý do kiến thức dự án cần đi từ nghiệp vụ đến data/transport/hiển thị, không chỉ danh sách công nghệ.

## Quy trình phát triển trong bối cảnh mã hiện tại

Thay đổi contract nên xác định producer/consumer. Booking event đổi field cần sửa OutboxMessage và BookingEventProjector; field frontend cần sửa DTO TypeScript và cách render. Schema thay đổi cần migration, không chỉ sửa property C#.

`Directory.Build.props` bật nullable, warnings-as-errors và analyzer. Đây là kiểm tĩnh khi build, giúp phát hiện một lớp vấn đề nhưng không tìm hết lỗi nghiệp vụ.

Không thấy thư mục `.github/workflows` trong worktree căn cứ. Tài liệu cũ nói CI skeleton/contract diff như mục tiêu, nhưng không nên khẳng định pipeline GitHub Actions đã chạy đầy đủ. Có thể có hệ thống CI ngoài repo, song chưa được xác minh ở lần đọc này.

## Verification của chính bộ giáo trình

Kiểm tra `postman status` lúc biên soạn cho thấy CLI 1.80.0 có sẵn nhưng worktree tích hợp chưa được CLI đánh dấu initialized. Các collection local vẫn tồn tại để đọc contract; không tự chạy init, publish, cập nhật skill hoặc collection live trong nhiệm vụ viết giáo trình.

Bộ tài liệu này được kiểm đường dẫn nội bộ, tồn tại file, code fence, thuật ngữ và đối chiếu các tham số quan trọng với source. Không sửa runtime code, không tự chạy mutation API hoặc seed, không tuyên bố bộ test ứng dụng đã xanh trong lần viết tài liệu.

Kiểm chất lượng tài liệu và kiểm chất lượng phần mềm là hai công việc liên quan nhưng khác nhau. Giáo trình trình bày cả cơ chế đã có và giới hạn để người đọc hiểu đúng bằng chứng.
