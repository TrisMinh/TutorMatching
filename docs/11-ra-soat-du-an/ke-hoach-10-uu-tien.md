# Kế hoạch thực hiện 10 ưu tiên

Yêu cầu đã được người dùng cho phép thực hiện, sau khi đưa bản hiện tại lên Docker. Tiếp tục dùng .NET/EF/PostgreSQL, Redis và React hiện có; không thay kiến trúc hoặc tạo bộ docs thứ hai.

- [x] Kiểm chứng hai bản sửa trạng thái thông báo và bucket giữ chỗ; thêm kiểm thử hợp đồng HTTP/frontend.
- [x] Đồng bộ bio 2.000 ký tự và validation lỗi đầu vào thành 400/422, thêm test hồi quy.
- [x] Thêm lịch bận học viên: nhãn, bắt đầu/kết thúc, số lần lặp tuần 1–52, lưu PostgreSQL và thao tác tạo/sửa/xóa trên lịch. UI nhập theo giờ Việt Nam hiện có; lặp tuần theo UTC tương đương giờ Việt Nam (không hỗ trợ DST/nhập calendar bên ngoài trong đợt này).
- [x] Đọc lịch bận qua API chỉ cho chính học viên; ghép vào search, kiểm tra lại ở hold/confirm và course enrollment; khi dependency lỗi không coi học viên là rảnh.
- [x] Form tạo/sửa khóa học: trường nội dung, sức chứa, danh sách phiên, validation và chống form cũ ghi đè bằng version.
- [x] GlobalSearch truy vấn server bằng từ khóa; lịch cá nhân mở ở tuần hiện tại.
- [x] Nội bộ student profile dùng service role/scope; giữ quyền owner/member tại các endpoint public.
- [x] Chat hiển thị tên hiện tại từ profile, không dùng tên cũ trong Identity/hội thoại.
- [x] Chạy các test hồi quy, toàn bộ suite liên quan, build và kiểm tra API thật trong môi trường riêng.
- [x] Cập nhật báo cáo kết quả, giới hạn và trạng thái Docker. Bản Docker dùng kiểm tra hiện tại giữ nguyên cho tới đợt cập nhật được thông báo rõ.

Phân chia file: worker khóa học sở hữu CourseEndpoints/MyCourses/CourseEditor và validation Tutor; worker bảo mật/chat sở hữu DependencyClients/ConversationEndpoints/internal Student route/Identity login; worker search/calendar sở hữu GlobalSearch/CourseCalendar. Root sở hữu lịch bận, GatewayClient, BookingEndpoints, Gateway composition và kiểm chứng tích hợp. Không reset thay đổi trước đó.

Mỗi phần bắt đầu bằng case tái hiện hoặc test thất bại, sau đó sửa và chạy lại. Kịch bản bắt buộc cho lịch bận: khoảng tiếp giáp không trùng, chồng lấn một phần, lặp tuần, quyền học viên khác, dependency failure, sửa lịch giữa hold và confirm. Lịch bận mới có thể giao với booking đã tồn tại (không tự hủy booking); chỉ chặn thao tác đặt mới, UI nói rõ điều này.

Kết quả cụ thể và giới hạn xem [tiến độ](tien-do-sua-loi.md). Dấu hoàn tất áp dụng cho phạm vi 10 ưu tiên, không bao gồm tự động cập nhật Docker hoặc toàn bộ 30 mục audit.
