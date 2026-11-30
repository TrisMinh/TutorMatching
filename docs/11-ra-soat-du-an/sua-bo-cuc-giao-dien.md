# Sửa bố cục sau phản hồi ảnh chụp — 29/11/2026

## Nguyên nhân và thay đổi

- Trang Find tutors dùng flex một hàng cho cả ô tìm, hai nhóm lọc và đoạn hướng dẫn. Khi thêm lọc lịch, đoạn hướng dẫn chiếm chiều rộng khiến select bị ép tới mức chỉ còn vài ký tự. Đã dùng grid chia hàng rõ ràng, hướng dẫn có hàng riêng, ô ngày được định dạng thống nhất và phân trang có khoảng cách.
- Giữ nút Search hiển thị trên điện thoại (CSS cũ ẩn nút này); bổ sung tên truy cập cho ô tìm kiếm.
- Select dùng chung tính vị trí dựa vào chiều rộng nút, nhưng menu lại có chiều rộng tối thiểu 210px. Khi nút sát mép phải, menu có thể vượt màn hình. Đã tính vị trí theo chiều rộng menu thực tế.
- CSS `.legacy-date button` vô tình áp dụng cả nút Today và Select múi giờ. Đã giới hạn style của nút mũi tên, trả lại kích thước và font phù hợp cho các control khác.
- Lịch tuần dưới 1200px trước đây ẩn phần chữ của sự kiện và ép bảy ngày vào chiều rộng quá nhỏ. Đã giữ chiều rộng các cột và cho cuộn ngang bên trong khung lịch, hiển thị lại tên/giờ thay vì chỉ ảnh.

## Kiểm chứng

- Rà 69 lượt trang ở 1920/768/390px, bao gồm Student và Tutor: profile/onboarding, dashboard, tutor search/detail, chọn giờ, booking/list/detail, course/list/detail, notifications, settings, availability và môn dạy. Không ghi nhận tràn ngang toàn trang, JavaScript exception hoặc API5xx trong lượt rà này. Đây là kiểm tra các trang/liên kết đã có dữ liệu, không khẳng định mọi thao tác của dự án đều không có lỗi.
- Kiểm tra riêng filter, mép menu dropdown, nút Today và khung lịch ở 1920/1280/768/390/320px bằng Playwright và xem screenshot. Lịch cuộn ngang bên trong container là chủ đích, không phải tràn ngang trang.
- 123/123 frontend test đạt; TypeScript/Vite build đạt. Không đổi backend/database trong đợt sửa bố cục.
- Script tái sử dụng: `tests/audit/ui-audit.mjs`, `tests/audit/find-tutors-layout.mjs` trong frontend. Screenshot nằm trong `.logs/ui-audit` của worktree và `.logs/layout` của frontend (gitignore).
- Dùng API qua localhost:3000 thay vì 8080 cho script audit vì tại lúc bắt đầu, BlueStacks chiếm cổng 8080. Không dừng tiến trình của BlueStacks.
