# PostgreSQL, EF Core và các lớp bảo vệ dữ liệu

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Một booking C# được lưu thành những cột nào?

Sau khi ConfirmBooking tạo đối tượng `Booking`, EF dùng cấu hình dưới đây để ghi đối tượng vào PostgreSQL. Đây là nơi nối thuật ngữ ORM với dữ liệu của dự án:

**Code thật:** [SchedulingDbContext.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/SchedulingDbContext.cs>)

```csharp
var bookings = modelBuilder.Entity<Booking>();
bookings.ToTable("bookings", table =>
{
    table.HasCheckConstraint("ck_booking_duration", "end_at_utc = start_at_utc + interval '60 minutes'");
    table.HasCheckConstraint("ck_booking_status", "status IN ('Confirmed', 'Cancelled')");
});
bookings.HasKey(booking => booking.Id);
bookings.Property(booking => booking.Id).HasColumnName("id").ValueGeneratedNever();
bookings.Property(booking => booking.StudentId).HasColumnName("student_id");
bookings.Property(booking => booking.StudentUserId).HasColumnName("student_user_id");
bookings.Property(booking => booking.TutorId).HasColumnName("tutor_id");
bookings.Property(booking => booking.TutorUserId).HasColumnName("tutor_user_id");
bookings.Property(booking => booking.SubjectId).HasColumnName("subject_id");
bookings.Property(booking => booking.StartAtUtc).HasColumnName("start_at_utc");
bookings.Property(booking => booking.EndAtUtc).HasColumnName("end_at_utc");
bookings.Property(booking => booking.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20);
bookings.Property(booking => booking.SourceHoldId).HasColumnName("source_hold_id");
bookings.Property(booking => booking.SourceHoldTokenHash).HasColumnName("source_hold_token_hash").HasMaxLength(64);
```

`Entity<Booking>` chọn lớp cần ánh xạ; `ToTable("bookings")` chọn bảng; `HasKey` xác định khóa chính; `HasColumnName` nối tên thuộc tính C# với tên cột SQL. `StudentId` và `StudentUserId` có hai cột riêng vì hồ sơ và tài khoản khác nhau. `HasConversion<string>()` khiến trạng thái được lưu thành chữ Confirmed/Cancelled.

Hai check constraint kiểm tra ngay tại database: buổi dài đúng 60 phút và trạng thái thuộc danh sách cho phép. Vì vậy nếu một đoạn code mới quên kiểm tra thời lượng, database vẫn có thể từ chối dữ liệu sai. EF không thay thế các quy tắc của database.

**Vì sao gửi lại xác nhận không được tạo booking thứ hai?**

**Code thật:** [SchedulingDbContext.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/SchedulingDbContext.cs>)

```csharp
bookings.Property(booking => booking.SourceHoldId).HasColumnName("source_hold_id");
bookings.Property(booking => booking.SourceHoldTokenHash).HasColumnName("source_hold_token_hash").HasMaxLength(64);
bookings.HasIndex(booking => booking.SourceHoldId).IsUnique();
```

Một hold chỉ được gắn với một booking nhờ unique index. Handler có nhánh đọc lại booking cũ để trả kết quả dễ hiểu; index là hàng rào dữ liệu nếu hai request cùng vượt qua bước đọc trước đó. Đây là hai lớp hỗ trợ nhau.

Cột khoảng thời gian được tạo từ giờ bắt đầu/kết thúc:

**Code thật:** [SchedulingDbContext.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/SchedulingDbContext.cs>)

```csharp
bookings.Property<NpgsqlRange<DateTimeOffset>>("SlotRange")
    .HasColumnName("slot_range")
    .HasColumnType("tstzrange")
    .HasComputedColumnSql("tstzrange(start_at_utc, end_at_utc, '[)')", stored: true);
```

Ký hiệu `[)` nghĩa lấy đầu, bỏ cuối: [19:00,20:00) và [20:00,21:00) không giao nhau. Các exclusion constraint trong migration Scheduling dùng khoảng này để ngăn booking Confirmed trùng gia sư hoặc học viên. Vì vậy “chống trùng” cuối cùng không chỉ dựa vào câu SELECT trước INSERT. Xem chương Redis để thấy vì sao lớp giữ chỗ hiện còn chặn rộng hơn ràng buộc khoảng thời gian này.
<!-- project-walkthrough:end -->

## Bản đồ database

| Database | Các nhóm bảng chính |
|---|---|
| `identity_db` | user_accounts, refresh_sessions, account_settings, password_resets, email_verifications, security_audit_events |
| `tutor_db` | tutor_profiles, subjects, tutor_subjects, availability_windows, courses, course_sessions, course_enrollments, enrollment_notices, course_lifecycle_notices |
| `student_db` | student_profiles, student_subject_interests, saved_tutors |
| `scheduling_db` | bookings, outbox_messages |
| `notification_db` | processed_events, notifications, reminder_schedules, delivery_attempts, conversations, chat_messages |

Tên cột không đồng nhất tuyệt đối: phần cũ cấu hình snake_case rõ, phần chat có cột như `"Id"`. PostgreSQL phân biệt identifier đặt trong dấu ngoặc kép, nên SQL thủ công cần theo mapping thật thay vì đoán.

## Primary key, foreign key, unique và check

**Primary key** xác định một hàng: Booking.Id. **Foreign key** đảm bảo tham chiếu tồn tại trong database: ChatMessage.ConversationId phải trỏ tới Conversation. **Unique** cấm hai hàng trùng tổ hợp: conversation của cùng Student/Tutor không được tạo đôi. **Check constraint** kiểm điều kiện của hàng: booking phải dài 60 phút.

Foreign key không được tạo xuyên database nghiệp vụ trong thiết kế này. `Booking.TutorId` là tham chiếu logic tới Tutor; không có FK PostgreSQL trực tiếp sang tutor_db. Service phải xác minh qua API hoặc xử lý khi dữ liệu bên kia không còn sẵn sàng.

## Index giúp tìm nhanh, nhưng cũng có chi phí

Index giống mục lục có thứ tự giúp database tìm hàng mà không phải đọc toàn bộ bảng. Index trên `(tutor_id, status, start_at_utc)` phục vụ truy vấn lịch theo Tutor/trạng thái/thời gian.

Unique index vừa tăng khả năng tìm vừa cưỡng chế không trùng. Tuy nhiên thêm nhiều index khiến insert/update phải cập nhật nhiều cấu trúc và tăng dung lượng. Không thể giải mọi vấn đề hiệu năng bằng “index tất cả cột”.

## Transaction và ACID

**Transaction** là một đơn vị thay đổi dữ liệu có điểm commit/rollback. ACID thường được giải thích bằng bốn thuộc tính:

- Atomicity: hoặc toàn bộ thay đổi được xác nhận, hoặc không có phần dang dở.
- Consistency: dữ liệu sau commit thỏa các ràng buộc được khai báo và logic đúng của ứng dụng.
- Isolation: kiểm soát các transaction đồng thời nhìn và ảnh hưởng nhau.
- Durability: dữ liệu commit được lưu bền vững theo bảo đảm/cấu hình của database.

Consistency không có nghĩa database tự biết mọi quy tắc dạy học. Nếu không khai báo ràng buộc hoặc code kiểm sai, database không đoán được ý định nghiệp vụ.

## Vì sao “có transaction” vẫn chưa đủ chống trùng?

Request A kiểm 19:00 trống. Request B cũng kiểm trước khi A commit nên thấy trống. A insert, B insert. Ở mức cô lập thông thường, hai transaction có thể đều hoàn tất nếu không có constraint thích hợp.

Do đó `SELECT không có booking → INSERT` chưa phải thuật toán chống race. Cần ràng buộc xung đột ở database, khóa phù hợp hoặc isolation/serialization được thiết kế đúng. Scheduling dùng exclusion constraints cho phần booking–booking.

## Khoảng thời gian PostgreSQL

`tstzrange` là kiểu khoảng cho timestamp có timezone. Cột tính toán:

```sql
tstzrange(start_at_utc, end_at_utc, '[)')
```

`[)` là nhận đầu, không nhận cuối. `[19:00,20:00)` và `[20:00,21:00)` không giao nhau. Toán tử `&&` kiểm hai khoảng có giao nhau không.

Constraint Tutor trong migration:

```sql
EXCLUDE USING gist (tutor_id WITH =, slot_range WITH &&)
WHERE (status = 'Confirmed')
```

Nó cấm tồn tại hai hàng mà **Tutor bằng nhau và khoảng giao nhau**, chỉ xét Confirmed. Một constraint tương tự dùng Student ID. `btree_gist` cung cấp hỗ trợ cần thiết để kết hợp phép so bằng với GiST range trong cấu trúc này. Đây là tính năng phù hợp cho lịch đặt chỗ, như [tài liệu PostgreSQL về range và exclusion](https://www.postgresql.org/docs/17/rangetypes.html) giải thích.

Unique `(tutor_id, start_at_utc)` không thay được constraint trên: 19:00 và 19:30 khác start nhưng hai buổi 60 phút vẫn trùng.

## Optimistic và pessimistic concurrency

**Optimistic** dùng version: người dùng gửi version cũ thì nhận conflict, không ghi đè. Settings và course status có cơ chế này.

**Pessimistic** lấy khóa trước: `FOR UPDATE` khóa hàng cho transaction để bên khác không sửa đồng thời theo cách xung đột. Identity dùng khi xử lý refresh/reset; chat khóa conversation trước khi tạo message.

**Serializable** là mức isolation nhằm tạo kết quả tương đương một thứ tự thực hiện tuần tự trong database. Database có thể hủy một transaction bằng lỗi serialization thay vì cho mọi transaction “thành công bằng mọi giá”. Tutor bắt một số lỗi này và trả 409.

## SKIP LOCKED dành cho chia việc

Outbox/reminder worker cần lấy một việc chưa ai làm. `FOR UPDATE SKIP LOCKED` nói “khóa hàng được chọn; nếu worker khác đã khóa thì bỏ qua nó để lấy hàng khác”. Không phải bỏ qua kiểm quyền; đây là điều phối công việc giữa các transaction.

Khóa hàng gắn với transaction/session DB. Nếu tiến trình chết và connection được đóng, database giải phóng khóa. Việc chưa commit có thể được worker khác nhận. Không cần giữ một biến `isProcessing` chỉ trong RAM của một replica.

## Migration và model snapshot

Migration là mã thay đổi schema theo phiên bản: tạo bảng, thêm cột, index, constraint. Snapshot mô tả model EF tại một thời điểm để tính migration tiếp theo. Snapshot không thay thế các SQL constraint thủ công cần có trong migration.

Code hiện chạy `MigrateAsync` khi service khởi động, khác tài liệu đầu khuyến nghị migration job tách riêng. Trong triển khai thực tế nhiều replica, cần xem kỹ chiến lược migration, quyền DDL và tương thích schema trước khi dùng tự động khởi động như demo.

## Dữ liệu bền vững không có nghĩa không cần backup

Volume giữ dữ liệu khi container thay thế. Nhưng volume bị xóa, ổ đĩa hỏng hoặc câu lệnh cập nhật sai vẫn có thể làm mất dữ liệu. Backup là bản sao phục hồi theo một thời điểm; phải diễn tập restore để biết bản sao dùng được.

Khi restore năm database ở các mốc khác nhau, inbox/outbox/course và booking có thể lệch. Vì không có transaction toàn hệ thống, phục hồi cần đối chiếu nghiệp vụ, không chỉ thấy PostgreSQL khởi động là kết luận dữ liệu nhất quán.
