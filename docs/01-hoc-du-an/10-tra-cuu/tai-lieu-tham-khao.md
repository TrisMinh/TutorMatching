# Nguồn tham khảo và cách đối chiếu

[Mục lục](../../README.md)

## Nguồn sự thật của dự án

Cấu trúc được đối chiếu với mã nguồn đã chuyển theo feature tại commit `f5f92e1` ngày 30/11/2026. Migration và cấu hình trong cùng checkout là căn cứ khi đọc implementation. [Bản đồ nguồn](../00-nhap-mon/nguon-va-ban-do.md) giải thích vị trí worktree; [danh mục file](danh-muc-file.md) liên kết tới các file trên máy.

Báo cáo `docs/99-luu-tru/bao-cao-goc/TutorMatching_BaoCaoThietKe_HoanThien.docx` là nguồn thiết kế lịch sử. Các thư mục `docs/00-overview`, `01-architecture`, `02-services`, `03-platform`, `04-security`, `coursework`, `08-account-experience` và các contract bổ sung cung cấp bối cảnh quyết định. Khi khác code, giáo trình ghi rõ hiện trạng, không dùng tài liệu cũ để khẳng định code đã làm.

## Tài liệu chính thức đã đối chiếu

| Chủ đề | Nguồn | Phần dùng để làm rõ |
|---|---|---|
| PostgreSQL range | [PostgreSQL 17 — Range Types](https://www.postgresql.org/docs/17/rangetypes.html) | Khoảng `[)`, overlap, exclusion và btree_gist |
| RabbitMQ confirm/ACK | [Consumer Acknowledgements and Publisher Confirms](https://www.rabbitmq.com/docs/confirms) | Broker nhận message khác consumer xử lý xong |
| Redis locks | [Distributed Locks with Redis](https://redis.io/docs/latest/develop/clients/patterns/distributed-locks/) | Token chủ khóa, release đúng chủ và giới hạn lease |
| ASP.NET JWT | [Configure JWT bearer authentication](https://learn.microsoft.com/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0) | Kiểm chữ ký, issuer, audience, lifetime |
| Browser storage | [OWASP HTML5 Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/HTML5_Security_Cheat_Sheet.html) | XSS và giới hạn bảo vệ của local/session storage |

Các nguồn ngoài giải thích khái niệm nền, không chứng minh repository đã triển khai mọi hướng dẫn của nhà cung cấp. Ví dụ trang Redis có nhiều mô hình lock; mã dự án dùng một Redis và khóa cụ thể của mình, không vì dẫn trang đó mà trở thành Redlock nhiều node.

Phiên bản công nghệ trong giáo trình lấy từ file pin của repository, không lấy phiên bản mới nhất của website tài liệu để thay đổi baseline.
