# Dự án làm gì và vì sao bài toán không chỉ là lưu lịch?

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Bắt đầu từ đúng nút bạn nhìn thấy trên website

Trên hồ sơ Tutor có nút **Book a lesson**. Nó chưa tạo lịch học. Nó dẫn đến màn chọn giờ trong `BookingFlow.tsx`. Sau khi chọn một slot, nút **Continue** chạy hàm `hold()` dưới đây.


**Code thật:** [BookingFlow.tsx — dòng 73](<../../../src/Web/TutorMatching.Web/src/features/student/BookingFlow.tsx>)

```tsx
const hold = await gatewayClient.createBookingHold({tutorId, subjectId, startAtUtc: selectedStart});
const details: HeldLesson = {...hold, tutorId, tutorName: data.tutor.displayName, subjectId, subjectName: data.subjects.find(s => s.id === subjectId)?.name ?? 'Tutoring', startAtUtc: selectedStart, endAtUtc: new Date(Date.parse(selectedStart) + 3600000).toISOString()};
sessionStorage.setItem('tutormatching.booking.hold', JSON.stringify(details));
notifyAction('Time slot held. Review your lesson before confirming.');
navigate('/student/book/review');
```

Đọc đoạn này theo thứ tự: `createBookingHold` gọi server xin giữ giờ; `details` ghép kết quả server với tên Tutor/môn để màn sau hiển thị; `sessionStorage.setItem` giữ bản dữ liệu cho tab browser; `navigate` chuyển sang trang Review. Vì thế dòng **Time slot held** nghĩa là giữ tạm, chưa phải booking đã được ghi.

Đến màn Review, nút **Confirm booking** mới chạy đoạn khác:


**Code thật:** [BookingFlow.tsx — dòng 110](<../../../src/Web/TutorMatching.Web/src/features/student/BookingFlow.tsx>)

```tsx
const booking = await gatewayClient.confirmBooking({holdId: hold.holdId, holdToken: hold.holdToken});
sessionStorage.removeItem('tutormatching.booking.hold');
sessionStorage.setItem('tutormatching.booking.confirmed', JSON.stringify(booking));
notifyAction('Your lesson is confirmed and saved to your schedule.');
navigate('/student/book/confirmed?bookingId=' + booking.id, {replace: true});
```

Server trả booking thành công rồi frontend mới xóa dữ liệu hold của tab và chuyển sang trang xác nhận bằng Booking ID. Hai nút tương ứng hai nghiệp vụ khác nhau, dù đều thuộc một trải nghiệm “đặt lịch”. Nếu đóng tab ở Review và đợi quá 5 phút, Redis hold hết hạn; chưa có booking nào để hủy.

**Liên hệ với dự án:** khi các chương sau nói “hold”, hãy nghĩ đến đoạn giữa Continue và Confirm booking; khi nói “booking”, hãy nghĩ đến lịch thật sau khi server confirm thành công. Hai giá trị trong sessionStorage chỉ hỗ trợ giao diện, không phải nguồn quyết định cuối cùng của server.

Phần bên dưới giải thích đầy đủ các khái niệm xuất hiện trong luồng này.
<!-- project-walkthrough:end -->

## Hãy bắt đầu bằng một tình huống đời thường

Lan là học sinh muốn học Toán tối thứ Bảy. Minh là gia sư, rảnh từ 19:00 đến 22:00. Lan mở website, tìm gia sư dạy Toán, chọn 19:00–20:00, giữ chỗ trong lúc xem lại và xác nhận. Sau đó cả hai nhìn thấy lịch; hệ thống tạo thông báo và nhắc trước buổi học.

Nếu chỉ có một người sử dụng, thao tác này có vẻ là “thêm một hàng vào bảng lịch”. Nhưng khi Huy cũng chọn Minh lúc 19:30–20:30, hệ thống phải nhận ra hai buổi chồng lấn. Nếu Lan đã đăng ký một khóa khác từ 19:00–21:00, Lan cũng không thể đặt thêm buổi học với bất kỳ gia sư nào trong khoảng đó.

Đó là bài toán cốt lõi của TutorMatching: **tìm khả năng phù hợp và giữ cho quyết định đặt lịch đúng khi nhiều người cùng thao tác**.

## Những người sử dụng

**Student** là học sinh: đăng ký tài khoản, cập nhật hồ sơ, tìm/lưu gia sư, đặt buổi học, đăng ký khóa, xem lịch, nhắn tin và quản lý thông báo.

**Tutor** là gia sư: đăng ký tài khoản, khai báo môn dạy và thời gian rảnh, quản lý khóa học, xem booking và hồ sơ học sinh liên quan, hủy lịch theo quyền và nhắn tin với học sinh.

Mã backend còn định nghĩa **Admin**, nhưng form đăng ký chỉ cho Student/Tutor. Có tên role Admin không có nghĩa đã có đầy đủ trang quản trị hay bộ API quản trị.

**Worker** là chương trình nền, không phải người dùng bấm nút. Nó kiểm tra công việc cần làm và thực hiện, chẳng hạn phát sự kiện hoặc gửi email đến hạn.

## Phân biệt năm khái niệm dễ nhầm

| Khái niệm | Giải thích | Ví dụ |
|---|---|---|
| Availability | Khoảng gia sư khai báo có thể dạy | 19:00–22:00 |
| Slot | Một khoảng học cụ thể có thể được chọn | 19:30–20:30 |
| Hold | Giữ tạm một lựa chọn, có hạn sử dụng | Giữ slot 300 giây |
| Booking | Buổi học 1–1 đã được xác nhận hoặc đã hủy | Lan học Minh lúc 19:30 |
| Course | Khóa học gồm một hoặc nhiều session, có nhiều người đăng ký | Khóa Toán gồm 8 buổi |

Availability không phải lời hứa rằng mọi thời điểm bên trong đều còn trống. Một phần có thể đã bị booking hoặc course chiếm. Slot xuất hiện trên màn hình cũng không phải một booking: giữa lúc tải màn hình và lúc bấm xác nhận, dữ liệu có thể thay đổi.

Hold chỉ sống tạm trong Redis. Bỏ trang hoặc hết thời gian giữ chỗ thì hold mất hiệu lực; không cần xóa một booking vì booking chưa được tạo. Booking đã xác nhận nằm trong PostgreSQL, không mất chỉ vì Redis khởi động lại.

## Quy tắc booking đang áp dụng

Buổi học dài đúng **60 phút**, bắt đầu tại phút **00 hoặc 30**, dùng thời gian UTC ở API. Lúc tạo hold, giờ bắt đầu phải ở tương lai và trong 90 ngày. Hold có TTL **300 giây**. Student xác nhận hợp lệ thì booking trở thành `Confirmed` ngay, không chờ Tutor duyệt.

Hai booking `Confirmed` không được chồng nhau nếu cùng Tutor hoặc cùng Student. Một Student không thể “tránh kiểm tra” bằng cách đặt hai gia sư khác nhau cùng giờ: ràng buộc theo Student vẫn chặn.

Booking chỉ có hai trạng thái lưu trong domain: `Confirmed` và `Cancelled`. “Buổi học đã qua” có thể được giao diện suy ra từ giờ kết thúc; đó không phải một trạng thái `Completed` được lưu trong enum booking hiện tại.

Khi hủy, hệ thống giữ hàng dữ liệu và ghi người hủy, thời điểm, lý do. Nhờ vậy người dùng và người vận hành còn lịch sử để hiểu chuyện gì xảy ra.

## Chính sách hủy là một thỏa thuận tại thời điểm đặt

Tutor chọn mức báo trước 0, 6, 12, 24 hoặc 48 giờ. Giá trị được chụp vào hold rồi booking. Nếu Lan đặt khi chính sách là 12 giờ, Minh đổi thành 24 giờ sau đó thì booking của Lan vẫn dùng 12 giờ.

Ví dụ booking bắt đầu 19:00, báo trước 12 giờ: hạn hủy là 07:00 cùng ngày. Mã hiện tại chặn Student khi thời gian hiện tại **lớn hơn** hạn hủy, và chặn hủy booking còn `Confirmed` khi buổi học đã bắt đầu. Tutor không đi qua cùng điều kiện báo trước của Student nhưng vẫn bị điều kiện buổi đã bắt đầu.

Đây là **snapshot**: giữ lại giá trị áp dụng cho một giao dịch lịch sử, thay vì luôn đọc cài đặt mới nhất rồi áp ngược về quá khứ.

## Khóa học có quy tắc riêng

Course có `Open`, `Closed`, `Cancelled`. `Closed` nghĩa là ngừng nhận thêm người, không phải hủy buổi học đã có. `Cancelled` giải phóng xung đột theo các truy vấn loại khóa hủy và tạo thông báo vòng đời. Student được rút đăng ký trước buổi đầu; hàng enrollment được đánh dấu rút, không xóa mất lịch sử.

Một course có thể có session dài khác 60 phút: điều kiện cố định 60 phút thuộc booking 1–1. Không nên áp mọi quy tắc của Booking sang Course chỉ vì cả hai đều xuất hiện trên lịch.

## Phạm vi hiện tại rộng hơn báo cáo đầu tiên

Báo cáo cũ tập trung vào ghép cặp và đặt lịch. Mã tích hợp đã có thêm course/enrollment, tài khoản cần xác minh email, quên mật khẩu, settings, saved tutors và hội thoại riêng. Nhắn tin được đặt trong Notification Service nên vẫn có **năm service nghiệp vụ**.

Không thấy triển khai thanh toán, gọi video, AI gợi ý hoặc Kubernetes trong bản căn cứ. Nhắn tin dùng polling HTTP, chưa phải WebSocket. Ba replica Scheduling không biến toàn bộ hệ thống thành nền tảng không có điểm lỗi đơn.

Nguồn mã: `Booking.cs`, `BookingEndpoints.cs`, `CourseEndpoints.cs`, `CourseLifecycleEndpoints.cs`, `ConversationEndpoints.cs` trong `src/Services`.
