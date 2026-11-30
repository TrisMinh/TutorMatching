# Danh mục file và bản đồ trách nhiệm

[Mục lục](../../README.md)

Chỉ mục lấy từ `git ls-files` của worktree tích hợp tại commit `90a0241`, ngày 28/11/2026: **572 file được Git theo dõi**. Không bao gồm `.env` local hoặc đầu ra ngoài Git.

Các liên kết mở nguồn trên máy hiện tại; khi di chuyển dự án, dùng đường dẫn tương đối ghi ở tên file. Mô tả phân loại trách nhiệm theo loại file, không thay thế phần giảng giải trong các chương. Asset và mã sinh tự động được nhận diện riêng.

| Nhóm | Số file |
|---|---:|
| Cấu hình gốc và triển khai | 22 |
| Tài liệu và sơ đồ có sẵn | 103 |
| Postman và hợp đồng API | 47 |
| Script vận hành và kiểm chứng | 26 |
| Backend — BuildingBlocks | 9 |
| Backend — Gateway | 6 |
| Backend — Identity | 24 |
| Backend — Notification | 19 |
| Backend — Scheduling | 19 |
| Backend — Student | 17 |
| Backend — Tutor | 23 |
| Frontend | 226 |
| Kiểm thử backend | 31 |

## Cấu hình gốc và triển khai

| File nguồn | Trách nhiệm |
|---|---|
| [.dockerignore](<../../../.dockerignore>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [.editorconfig](<../../../.editorconfig>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [.env.example](<../../../.env.example>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [.gitignore](<../../../.gitignore>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [.markdownlint-cli2.jsonc](<../../../.markdownlint-cli2.jsonc>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [AGENTS.md](<../../../AGENTS.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [Directory.Build.props](<../../../Directory.Build.props>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [Directory.Packages.props](<../../../Directory.Packages.props>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [README.md](<../../../README.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [TutorMatching.slnx](<../../../TutorMatching.slnx>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [compose.debug.yaml](<../../../compose.debug.yaml>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [compose.ha.yaml](<../../../compose.ha.yaml>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [compose.yaml](<../../../compose.yaml>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [deploy/Dockerfile](<../../../deploy/Dockerfile>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [deploy/haproxy/replicas.cfg](<../../../deploy/haproxy/replicas.cfg>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [deploy/nginx/ha.conf](<../../../deploy/nginx/ha.conf>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [deploy/pgadmin/servers.json](<../../../deploy/pgadmin/servers.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [dotnet-tools.json](<../../../dotnet-tools.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [global.json](<../../../global.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [rebuild.cmd](<../../../rebuild.cmd>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [seed-data.cmd](<../../../seed-data.cmd>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [setup.cmd](<../../../setup.cmd>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |

## Tài liệu và sơ đồ có sẵn

| File nguồn | Trách nhiệm |
|---|---|
| [docs/99-luu-tru/00-overview/implementation-roadmap.md](<../../99-luu-tru/00-overview/implementation-roadmap.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/00-overview/system-scope.md](<../../99-luu-tru/00-overview/system-scope.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/00-overview/technology-baseline.md](<../../99-luu-tru/00-overview/technology-baseline.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/kien-truc/api-standards.md](<../../02-tra-cuu-ky-thuat/kien-truc/api-standards.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/kien-truc/architecture-decisions.md](<../../02-tra-cuu-ky-thuat/kien-truc/architecture-decisions.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/kien-truc/data-ownership.md](<../../02-tra-cuu-ky-thuat/kien-truc/data-ownership.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/kien-truc/domain-model.md](<../../02-tra-cuu-ky-thuat/kien-truc/domain-model.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/kien-truc/event-catalog.md](<../../02-tra-cuu-ky-thuat/kien-truc/event-catalog.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/kien-truc/service-communication.md](<../../02-tra-cuu-ky-thuat/kien-truc/service-communication.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/kien-truc/system-architecture.md](<../../02-tra-cuu-ky-thuat/kien-truc/system-architecture.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/dich-vu/course-lifecycle.md](<../../02-tra-cuu-ky-thuat/dich-vu/course-lifecycle.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/dich-vu/identity-service.md](<../../02-tra-cuu-ky-thuat/dich-vu/identity-service.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/dich-vu/notification-service.md](<../../02-tra-cuu-ky-thuat/dich-vu/notification-service.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/dich-vu/scheduling-service.md](<../../02-tra-cuu-ky-thuat/dich-vu/scheduling-service.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/dich-vu/student-service.md](<../../02-tra-cuu-ky-thuat/dich-vu/student-service.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/dich-vu/tutor-service.md](<../../02-tra-cuu-ky-thuat/dich-vu/tutor-service.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/nen-tang/api-gateway.md](<../../02-tra-cuu-ky-thuat/nen-tang/api-gateway.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/nen-tang/configuration-reference.md](<../../02-tra-cuu-ky-thuat/nen-tang/configuration-reference.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/nen-tang/docker-compose.md](<../../02-tra-cuu-ky-thuat/nen-tang/docker-compose.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/nen-tang/instances-load-balancing.md](<../../02-tra-cuu-ky-thuat/nen-tang/instances-load-balancing.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/nen-tang/ports-and-networking.md](<../../02-tra-cuu-ky-thuat/nen-tang/ports-and-networking.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/nen-tang/postgresql.md](<../../02-tra-cuu-ky-thuat/nen-tang/postgresql.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/nen-tang/rabbitmq.md](<../../02-tra-cuu-ky-thuat/nen-tang/rabbitmq.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/nen-tang/redis.md](<../../02-tra-cuu-ky-thuat/nen-tang/redis.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/nen-tang/retry-rollback-recovery.md](<../../02-tra-cuu-ky-thuat/nen-tang/retry-rollback-recovery.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/bao-mat/jwt-and-authorization.md](<../../02-tra-cuu-ky-thuat/bao-mat/jwt-and-authorization.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/bao-mat/secrets-and-data-protection.md](<../../02-tra-cuu-ky-thuat/bao-mat/secrets-and-data-protection.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/bao-mat/security-hardening.md](<../../02-tra-cuu-ky-thuat/bao-mat/security-hardening.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/03-chay-va-demo/van-hanh/backup-and-recovery.md](<../../03-chay-va-demo/van-hanh/backup-and-recovery.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/03-chay-va-demo/van-hanh/observability.md](<../../03-chay-va-demo/van-hanh/observability.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/03-chay-va-demo/van-hanh/runbook.md](<../../03-chay-va-demo/van-hanh/runbook.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/03-chay-va-demo/kiem-thu/e2e-scenarios.md](<../../03-chay-va-demo/kiem-thu/e2e-scenarios.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/03-chay-va-demo/kiem-thu/postman-guide.md](<../../03-chay-va-demo/kiem-thu/postman-guide.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/03-chay-va-demo/kiem-thu/test-strategy.md](<../../03-chay-va-demo/kiem-thu/test-strategy.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/07-delivery/definition-of-done.md](<../../99-luu-tru/07-delivery/definition-of-done.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/07-delivery/development-workflow.md](<../../99-luu-tru/07-delivery/development-workflow.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/07-delivery/team-ownership.md](<../../99-luu-tru/07-delivery/team-ownership.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/tai-khoan/cancellation-policy.md](<../../02-tra-cuu-ky-thuat/tai-khoan/cancellation-policy.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/tai-khoan/email-reminders.md](<../../02-tra-cuu-ky-thuat/tai-khoan/email-reminders.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/tai-khoan/email-verification.md](<../../02-tra-cuu-ky-thuat/tai-khoan/email-verification.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/tai-khoan/password-recovery.md](<../../02-tra-cuu-ky-thuat/tai-khoan/password-recovery.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/tai-khoan/settings.md](<../../02-tra-cuu-ky-thuat/tai-khoan/settings.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/tai-khoan/verification.md](../../04-bao-cao-kiem-chung/2026-11-15-tai-khoan.md) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/muc-luc-truoc-sap-xep.md](<../../README.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/bao-cao-goc/TutorMatching_BaoCaoThietKe_HoanThien.docx](<../../99-luu-tru/bao-cao-goc/TutorMatching_BaoCaoThietKe_HoanThien.docx>) | Báo cáo thiết kế lịch sử. |
| [docs/99-luu-tru/coursework/README.md](<../../99-luu-tru/coursework/README.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/coursework/api-composition.md](<../../99-luu-tru/coursework/api-composition.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/coursework/demo-and-verification.md](<../../99-luu-tru/coursework/demo-and-verification.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/coursework/reminder-jobs.md](<../../99-luu-tru/coursework/reminder-jobs.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/coursework/requirements-and-scope.md](<../../99-luu-tru/coursework/requirements-and-scope.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/coursework/scheduling-algorithms.md](<../../99-luu-tru/coursework/scheduling-algorithms.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/hop-dong/data-and-validation.md](<../../02-tra-cuu-ky-thuat/hop-dong/data-and-validation.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/so-do/README.md](<../../02-tra-cuu-ky-thuat/so-do/README.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/so-do/_style.puml](<../../02-tra-cuu-ky-thuat/so-do/_style.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/architecture.md](<../../02-tra-cuu-ky-thuat/so-do/architecture.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/so-do/booking-sequence.puml](<../../02-tra-cuu-ky-thuat/so-do/booking-sequence.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/booking-state.puml](<../../02-tra-cuu-ky-thuat/so-do/booking-state.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/cancel-sequence.puml](<../../02-tra-cuu-ky-thuat/so-do/cancel-sequence.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/container-architecture.puml](<../../02-tra-cuu-ky-thuat/so-do/container-architecture.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/data.md](<../../02-tra-cuu-ky-thuat/so-do/data.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/so-do/database-erd.puml](<../../02-tra-cuu-ky-thuat/so-do/database-erd.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/ddd-context-map.puml](<../../02-tra-cuu-ky-thuat/so-do/ddd-context-map.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/deployment-compose.puml](<../../02-tra-cuu-ky-thuat/so-do/deployment-compose.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/domain.md](<../../02-tra-cuu-ky-thuat/so-do/domain.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/so-do/identity-database-schema.puml](<../../02-tra-cuu-ky-thuat/so-do/identity-database-schema.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/identity-domain.puml](<../../02-tra-cuu-ky-thuat/so-do/identity-domain.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/login-sequence.puml](<../../02-tra-cuu-ky-thuat/so-do/login-sequence.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/notification-database-schema.puml](<../../02-tra-cuu-ky-thuat/so-do/notification-database-schema.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/notification-domain.puml](<../../02-tra-cuu-ky-thuat/so-do/notification-domain.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/notification-sequence.puml](<../../02-tra-cuu-ky-thuat/so-do/notification-sequence.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/rabbitmq-topology.puml](<../../02-tra-cuu-ky-thuat/so-do/rabbitmq-topology.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/redis-hold-flow.puml](<../../02-tra-cuu-ky-thuat/so-do/redis-hold-flow.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/request-tracing.puml](<../../02-tra-cuu-ky-thuat/so-do/request-tracing.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/scheduling-database-schema.puml](<../../02-tra-cuu-ky-thuat/so-do/scheduling-database-schema.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/scheduling-domain.puml](<../../02-tra-cuu-ky-thuat/so-do/scheduling-domain.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/search-sequence.puml](<../../02-tra-cuu-ky-thuat/so-do/search-sequence.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/sequences.md](<../../02-tra-cuu-ky-thuat/so-do/sequences.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/so-do/state-and-infrastructure.md](<../../02-tra-cuu-ky-thuat/so-do/state-and-infrastructure.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/so-do/student-database-schema.puml](<../../02-tra-cuu-ky-thuat/so-do/student-database-schema.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/student-domain.puml](<../../02-tra-cuu-ky-thuat/so-do/student-domain.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/system-context.puml](<../../02-tra-cuu-ky-thuat/so-do/system-context.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/tutor-database-schema.puml](<../../02-tra-cuu-ky-thuat/so-do/tutor-database-schema.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/02-tra-cuu-ky-thuat/so-do/tutor-domain.puml](<../../02-tra-cuu-ky-thuat/so-do/tutor-domain.puml>) | Sơ đồ thiết kế có sẵn; đối chiếu với implementation hiện tại. |
| [docs/03-chay-va-demo/docker-multi-instance.md](<../../03-chay-va-demo/docker-multi-instance.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/images/course-lifecycle.png](<../../images/course-lifecycle.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [docs/images/sign-in.png](<../../images/sign-in.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [docs/images/student-courses.png](<../../images/student-courses.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [docs/images/student-dashboard.png](<../../images/student-dashboard.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [docs/images/tutor-dashboard.png](<../../images/tutor-dashboard.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [docs/images/tutor-settings.png](<../../images/tutor-settings.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [docs/02-tra-cuu-ky-thuat/hop-dong/messaging-contract.md](<../../02-tra-cuu-ky-thuat/hop-dong/messaging-contract.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/03-chay-va-demo/retry-recovery.md](<../../03-chay-va-demo/retry-recovery.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/03-chay-va-demo/setup-windows.md](<../../03-chay-va-demo/setup-windows.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/02-tra-cuu-ky-thuat/hop-dong/student-profile-contract.md](<../../02-tra-cuu-ky-thuat/hop-dong/student-profile-contract.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/superpowers/plans/2026-11-14-complete-technical-documentation.md](<../../99-luu-tru/superpowers/plans/2026-11-14-complete-technical-documentation.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/superpowers/plans/2026-11-14-figma-ui-integration.md](<../../99-luu-tru/superpowers/plans/2026-11-14-figma-ui-integration.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/superpowers/plans/2026-11-14-multi-instance-docker.md](<../../99-luu-tru/superpowers/plans/2026-11-14-multi-instance-docker.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/superpowers/plans/2026-11-14-retry-recovery.md](<../../99-luu-tru/superpowers/plans/2026-11-14-retry-recovery.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/superpowers/plans/2026-11-14-service-implementation.md](<../../99-luu-tru/superpowers/plans/2026-11-14-service-implementation.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/superpowers/plans/2026-11-14-tutor-schedule-audit.md](<../../99-luu-tru/superpowers/plans/2026-11-14-tutor-schedule-audit.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/superpowers/specs/2026-11-14-figma-ui-integration-design.md](<../../99-luu-tru/superpowers/specs/2026-11-14-figma-ui-integration-design.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/99-luu-tru/superpowers/specs/2026-11-14-service-implementation-design.md](<../../99-luu-tru/superpowers/specs/2026-11-14-service-implementation-design.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [docs/03-chay-va-demo/ui-quality-checks.md](<../../03-chay-va-demo/ui-quality-checks.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |

## Postman và hợp đồng API

| File nguồn | Trách nhiệm |
|---|---|
| [postman/README.md](<../../../postman/README.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [postman/account-preferences-contract.md](<../../../postman/account-preferences-contract.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [postman/collections/TutorMatching Messaging/.resources/definition.yaml](<../../../postman/collections/TutorMatching Messaging/.resources/definition.yaml>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [postman/collections/TutorMatching Messaging/01-login-student.request.yaml](<../../../postman/collections/TutorMatching Messaging/01-login-student.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/02-login-tutor.request.yaml](<../../../postman/collections/TutorMatching Messaging/02-login-tutor.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/03-resolve-own-tutor-profile.request.yaml](<../../../postman/collections/TutorMatching Messaging/03-resolve-own-tutor-profile.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/04-start-private-conversation.request.yaml](<../../../postman/collections/TutorMatching Messaging/04-start-private-conversation.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/05-student-sends-message.request.yaml](<../../../postman/collections/TutorMatching Messaging/05-student-sends-message.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/06-retry-does-not-duplicate.request.yaml](<../../../postman/collections/TutorMatching Messaging/06-retry-does-not-duplicate.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/07-tutor-receives-message.request.yaml](<../../../postman/collections/TutorMatching Messaging/07-tutor-receives-message.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/08-tutor-marks-displayed-message-read.request.yaml](<../../../postman/collections/TutorMatching Messaging/08-tutor-marks-displayed-message-read.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/09-read-count-clears.request.yaml](<../../../postman/collections/TutorMatching Messaging/09-read-count-clears.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/10-tutor-replies.request.yaml](<../../../postman/collections/TutorMatching Messaging/10-tutor-replies.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/11-student-receives-reply.request.yaml](<../../../postman/collections/TutorMatching Messaging/11-student-receives-reply.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/12-login-outsider.request.yaml](<../../../postman/collections/TutorMatching Messaging/12-login-outsider.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/13-outsider-cannot-read.request.yaml](<../../../postman/collections/TutorMatching Messaging/13-outsider-cannot-read.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/14-outsider-cannot-send.request.yaml](<../../../postman/collections/TutorMatching Messaging/14-outsider-cannot-send.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/15-anonymous-cannot-read.request.yaml](<../../../postman/collections/TutorMatching Messaging/15-anonymous-cannot-read.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/16-tutor-cannot-forge-a-student-contact.request.yaml](<../../../postman/collections/TutorMatching Messaging/16-tutor-cannot-forge-a-student-contact.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/17-whitespace-message-rejected.request.yaml](<../../../postman/collections/TutorMatching Messaging/17-whitespace-message-rejected.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/18-conflicting-retry-key-rejected.request.yaml](<../../../postman/collections/TutorMatching Messaging/18-conflicting-retry-key-rejected.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/19-student-marks-reply-read.request.yaml](<../../../postman/collections/TutorMatching Messaging/19-student-marks-reply-read.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Messaging/20-nul-text-rejected.request.yaml](<../../../postman/collections/TutorMatching Messaging/20-nul-text-rejected.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/.resources/definition.yaml](<../../../postman/collections/TutorMatching Smoke/.resources/definition.yaml>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [postman/collections/TutorMatching Smoke/01-health.request.yaml](<../../../postman/collections/TutorMatching Smoke/01-health.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/02-register-student.request.yaml](<../../../postman/collections/TutorMatching Smoke/02-register-student.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/02a-read-verification-delivery.request.yaml](<../../../postman/collections/TutorMatching Smoke/02a-read-verification-delivery.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/02b-read-verification-code.request.yaml](<../../../postman/collections/TutorMatching Smoke/02b-read-verification-code.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/02c-verify-email.request.yaml](<../../../postman/collections/TutorMatching Smoke/02c-verify-email.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/03-login-student.request.yaml](<../../../postman/collections/TutorMatching Smoke/03-login-student.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/03a-default-student-profile.request.yaml](<../../../postman/collections/TutorMatching Smoke/03a-default-student-profile.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/04-upsert-student.request.yaml](<../../../postman/collections/TutorMatching Smoke/04-upsert-student.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/05-register-tutor.request.yaml](<../../../postman/collections/TutorMatching Smoke/05-register-tutor.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/05a-read-verification-delivery.request.yaml](<../../../postman/collections/TutorMatching Smoke/05a-read-verification-delivery.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/05b-read-verification-code.request.yaml](<../../../postman/collections/TutorMatching Smoke/05b-read-verification-code.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/05c-verify-email.request.yaml](<../../../postman/collections/TutorMatching Smoke/05c-verify-email.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/06-login-tutor.request.yaml](<../../../postman/collections/TutorMatching Smoke/06-login-tutor.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/07-upsert-tutor.request.yaml](<../../../postman/collections/TutorMatching Smoke/07-upsert-tutor.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/08-list-subjects.request.yaml](<../../../postman/collections/TutorMatching Smoke/08-list-subjects.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/09-set-tutor-subject.request.yaml](<../../../postman/collections/TutorMatching Smoke/09-set-tutor-subject.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/10-set-availability.request.yaml](<../../../postman/collections/TutorMatching Smoke/10-set-availability.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/11-search.request.yaml](<../../../postman/collections/TutorMatching Smoke/11-search.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/12-create-hold.request.yaml](<../../../postman/collections/TutorMatching Smoke/12-create-hold.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/13-confirm-booking.request.yaml](<../../../postman/collections/TutorMatching Smoke/13-confirm-booking.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/collections/TutorMatching Smoke/14-list-notifications.request.yaml](<../../../postman/collections/TutorMatching Smoke/14-list-notifications.request.yaml>) | Request/assertion Postman được lưu để tái sử dụng. |
| [postman/course-lifecycle-contract.md](<../../../postman/course-lifecycle-contract.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [postman/courses-contract.md](<../../../postman/courses-contract.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |

## Script vận hành và kiểm chứng

| File nguồn | Trách nhiệm |
|---|---|
| [scripts/audit-schedule.mjs](<../../../scripts/audit-schedule.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/cleanup-account-fixtures.mjs](<../../../scripts/cleanup-account-fixtures.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/cleanup-lifecycle-ui-fixtures.mjs](<../../../scripts/cleanup-lifecycle-ui-fixtures.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/cleanup-public-test-fixtures.mjs](<../../../scripts/cleanup-public-test-fixtures.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/cleanup-scheduling-audit.mjs](<../../../scripts/cleanup-scheduling-audit.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/initialize-env.ps1](<../../../scripts/initialize-env.ps1>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/replay-outbox.mjs](<../../../scripts/replay-outbox.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/seed-courses.mjs](<../../../scripts/seed-courses.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/seed-data.ps1](<../../../scripts/seed-data.ps1>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/seed-demo-avatars.mjs](<../../../scripts/seed-demo-avatars.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/seed-demo.mjs](<../../../scripts/seed-demo.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/setup-windows.ps1](<../../../scripts/setup-windows.ps1>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/start-ha.ps1](<../../../scripts/start-ha.ps1>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/sync-local-passwords.ps1](<../../../scripts/sync-local-passwords.ps1>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/test-email-config.ps1](<../../../scripts/test-email-config.ps1>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/verify-account-features.mjs](<../../../scripts/verify-account-features.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/verify-course-lifecycle.mjs](<../../../scripts/verify-course-lifecycle.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/verify-courses.mjs](<../../../scripts/verify-courses.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/verify-data-integrity.mjs](<../../../scripts/verify-data-integrity.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/verify-database-recovery.py](<../../../scripts/verify-database-recovery.py>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/verify-demo-email.mjs](<../../../scripts/verify-demo-email.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/verify-ha.mjs](<../../../scripts/verify-ha.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/verify-messaging.mjs](<../../../scripts/verify-messaging.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/verify-my-courses.mjs](<../../../scripts/verify-my-courses.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/verify-schedule-conflicts.mjs](<../../../scripts/verify-schedule-conflicts.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |
| [scripts/verify-tutor-workflow.mjs](<../../../scripts/verify-tutor-workflow.mjs>) | Tự động hóa; phân biệt thao tác đọc với ghi/dừng/xóa dữ liệu. |

## Backend — BuildingBlocks

| File nguồn | Trách nhiệm |
|---|---|
| [src/BuildingBlocks/TutorMatching.BuildingBlocks/Email/SmtpSettings.cs](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Email/SmtpSettings.cs>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/DependencyExceptionHandler.cs](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/DependencyExceptionHandler.cs>) | Pipeline, health, khóa hoặc exception dùng chung. |
| [src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/DependencyReadiness.cs](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/DependencyReadiness.cs>) | Pipeline, health, khóa hoặc exception dùng chung. |
| [src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ScheduleWriteLock.cs](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ScheduleWriteLock.cs>) | Pipeline, health, khóa hoặc exception dùng chung. |
| [src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ServiceDefaultsExtensions.cs](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Hosting/ServiceDefaultsExtensions.cs>) | Pipeline, health, khóa hoặc exception dùng chung. |
| [src/BuildingBlocks/TutorMatching.BuildingBlocks/Messaging/IntegrationEvent.cs](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Messaging/IntegrationEvent.cs>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/BuildingBlocks/TutorMatching.BuildingBlocks/Security/AccountDirectoryClient.cs](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Security/AccountDirectoryClient.cs>) | Xác thực, token hoặc dịch vụ tài khoản. |
| [src/BuildingBlocks/TutorMatching.BuildingBlocks/Security/JwtOptions.cs](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/Security/JwtOptions.cs>) | Xác thực, token hoặc dịch vụ tài khoản. |
| [src/BuildingBlocks/TutorMatching.BuildingBlocks/TutorMatching.BuildingBlocks.csproj](<../../../src/BuildingBlocks/TutorMatching.BuildingBlocks/TutorMatching.BuildingBlocks.csproj>) | Project .NET và dependency references. |

## Backend — Gateway

| File nguồn | Trách nhiệm |
|---|---|
| [src/Gateway/TutorMatching.Gateway/Program.cs](<../../../src/Gateway/TutorMatching.Gateway/Program.cs>) | Khởi động API, DI, middleware, worker và migration. |
| [src/Gateway/TutorMatching.Gateway/Properties/launchSettings.json](<../../../src/Gateway/TutorMatching.Gateway/Properties/launchSettings.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs](<../../../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Gateway/TutorMatching.Gateway/TutorMatching.Gateway.csproj](<../../../src/Gateway/TutorMatching.Gateway/TutorMatching.Gateway.csproj>) | Project .NET và dependency references. |
| [src/Gateway/TutorMatching.Gateway/appsettings.Development.json](<../../../src/Gateway/TutorMatching.Gateway/appsettings.Development.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Gateway/TutorMatching.Gateway/appsettings.json](<../../../src/Gateway/TutorMatching.Gateway/appsettings.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |

## Backend — Identity

| File nguồn | Trách nhiệm |
|---|---|
| [src/Services/Identity/TutorMatching.Identity.Api/Accounts/Domain/AccountSettings.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Domain/AccountSettings.cs>) | Mô hình và quy tắc nghiệp vụ. |
| [src/Services/Identity/TutorMatching.Identity.Api/Verification/Domain/EmailVerification.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Verification/Domain/EmailVerification.cs>) | Mô hình và quy tắc nghiệp vụ. |
| [src/Services/Identity/TutorMatching.Identity.Api/Authentication/Domain/RefreshSession.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Domain/RefreshSession.cs>) | Mô hình và quy tắc nghiệp vụ. |
| [src/Services/Identity/TutorMatching.Identity.Api/Accounts/Domain/UserAccount.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Domain/UserAccount.cs>) | Mô hình và quy tắc nghiệp vụ. |
| [src/Services/Identity/TutorMatching.Identity.Api/Accounts/Api/AccountEndpoints.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Api/AccountEndpoints.cs>) | Route, DTO, quyền, điều phối và response HTTP. |
| [src/Services/Identity/TutorMatching.Identity.Api/Authentication/Api/AuthEndpoints.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Api/AuthEndpoints.cs>) | Route, DTO, quyền, điều phối và response HTTP. |
| [src/Services/Identity/TutorMatching.Identity.Api/Verification/Api/EmailVerificationEndpoints.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Verification/Api/EmailVerificationEndpoints.cs>) | Route, DTO, quyền, điều phối và response HTTP. |
| [src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/IdentityDbContext.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/IdentityDbContext.cs>) | Mapping bảng, quan hệ, index và concurrency. |
| [src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261114040216_InitialIdentity.Designer.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261114040216_InitialIdentity.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261114040216_InitialIdentity.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261114040216_InitialIdentity.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261114164116_AddAccountSettingsAndPasswordRecovery.Designer.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261114164116_AddAccountSettingsAndPasswordRecovery.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261114164116_AddAccountSettingsAndPasswordRecovery.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261114164116_AddAccountSettingsAndPasswordRecovery.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261115021737_RequireEmailVerification.Designer.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261115021737_RequireEmailVerification.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261115021737_RequireEmailVerification.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261115021737_RequireEmailVerification.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261115024331_PersistRegistrationName.Designer.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261115024331_PersistRegistrationName.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261115024331_PersistRegistrationName.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/20261115024331_PersistRegistrationName.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/IdentityDbContextModelSnapshot.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations/IdentityDbContextModelSnapshot.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Identity/TutorMatching.Identity.Api/Program.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Program.cs>) | Khởi động API, DI, middleware, worker và migration. |
| [src/Services/Identity/TutorMatching.Identity.Api/Properties/launchSettings.json](<../../../src/Services/Identity/TutorMatching.Identity.Api/Properties/launchSettings.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Services/Identity/TutorMatching.Identity.Api/Verification/Application/EmailVerificationService.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Verification/Application/EmailVerificationService.cs>) | Xác thực, token hoặc dịch vụ tài khoản. |
| [src/Services/Identity/TutorMatching.Identity.Api/Authentication/Infrastructure/Security/TokenService.cs](<../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Infrastructure/Security/TokenService.cs>) | Xác thực, token hoặc dịch vụ tài khoản. |
| [src/Services/Identity/TutorMatching.Identity.Api/TutorMatching.Identity.Api.csproj](<../../../src/Services/Identity/TutorMatching.Identity.Api/TutorMatching.Identity.Api.csproj>) | Project .NET và dependency references. |
| [src/Services/Identity/TutorMatching.Identity.Api/appsettings.Development.json](<../../../src/Services/Identity/TutorMatching.Identity.Api/appsettings.Development.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Services/Identity/TutorMatching.Identity.Api/appsettings.json](<../../../src/Services/Identity/TutorMatching.Identity.Api/appsettings.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |

## Backend — Notification

| File nguồn | Trách nhiệm |
|---|---|
| [src/Services/Notification/TutorMatching.Notification.Api/Messaging/Domain/Conversation.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Domain/Conversation.cs>) | Mô hình và quy tắc nghiệp vụ. |
| [src/Services/Notification/TutorMatching.Notification.Api/Notifications/Domain/NotificationItem.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Domain/NotificationItem.cs>) | Mô hình và quy tắc nghiệp vụ. |
| [src/Services/Notification/TutorMatching.Notification.Api/Messaging/Api/ConversationEndpoints.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Api/ConversationEndpoints.cs>) | Route, DTO, quyền, điều phối và response HTTP. |
| [src/Services/Notification/TutorMatching.Notification.Api/Notifications/Api/NotificationEndpoints.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Api/NotificationEndpoints.cs>) | Route, DTO, quyền, điều phối và response HTTP. |
| [src/Services/Notification/TutorMatching.Notification.Api/Notifications/Infrastructure/Messaging/BookingEventConsumer.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Infrastructure/Messaging/BookingEventConsumer.cs>) | Hiện thực lưu trữ, dependency hoặc worker. |
| [src/Services/Notification/TutorMatching.Notification.Api/Notifications/Application/BookingEventProjector.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Application/BookingEventProjector.cs>) | Hiện thực lưu trữ, dependency hoặc worker. |
| [src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Workers/CourseReminderSync.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Workers/CourseReminderSync.cs>) | Hiện thực lưu trữ, dependency hoặc worker. |
| [src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/Migrations/20261114044049_InitialNotification.Designer.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/Migrations/20261114044049_InitialNotification.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/Migrations/20261114044049_InitialNotification.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/Migrations/20261114044049_InitialNotification.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/Migrations/20261115043101_AddStudentTutorMessaging.Designer.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/Migrations/20261115043101_AddStudentTutorMessaging.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/Migrations/20261115043101_AddStudentTutorMessaging.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/Migrations/20261115043101_AddStudentTutorMessaging.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/Migrations/NotificationDbContextModelSnapshot.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/Migrations/NotificationDbContextModelSnapshot.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/NotificationDbContext.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/NotificationDbContext.cs>) | Mapping bảng, quan hệ, index và concurrency. |
| [src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Workers/ReminderWorker.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Workers/ReminderWorker.cs>) | Hiện thực lưu trữ, dependency hoặc worker. |
| [src/Services/Notification/TutorMatching.Notification.Api/Program.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Program.cs>) | Khởi động API, DI, middleware, worker và migration. |
| [src/Services/Notification/TutorMatching.Notification.Api/Properties/launchSettings.json](<../../../src/Services/Notification/TutorMatching.Notification.Api/Properties/launchSettings.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Services/Notification/TutorMatching.Notification.Api/TutorMatching.Notification.Api.csproj](<../../../src/Services/Notification/TutorMatching.Notification.Api/TutorMatching.Notification.Api.csproj>) | Project .NET và dependency references. |
| [src/Services/Notification/TutorMatching.Notification.Api/appsettings.Development.json](<../../../src/Services/Notification/TutorMatching.Notification.Api/appsettings.Development.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Services/Notification/TutorMatching.Notification.Api/appsettings.json](<../../../src/Services/Notification/TutorMatching.Notification.Api/appsettings.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |

## Backend — Scheduling

| File nguồn | Trách nhiệm |
|---|---|
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Domain/Booking.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Domain/Booking.cs>) | Mô hình và quy tắc nghiệp vụ. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs>) | Route, DTO, quyền, điều phối và response HTTP. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Http/TutorClient.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Http/TutorClient.cs>) | Hiện thực lưu trữ, dependency hoặc worker. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114041557_InitialScheduling.Designer.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114041557_InitialScheduling.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114041557_InitialScheduling.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114041557_InitialScheduling.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114142515_AddBookingReplayProof.Designer.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114142515_AddBookingReplayProof.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114142515_AddBookingReplayProof.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114142515_AddBookingReplayProof.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114164116_AddCancellationPolicySnapshot.Designer.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114164116_AddCancellationPolicySnapshot.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114164116_AddCancellationPolicySnapshot.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/20261114164116_AddCancellationPolicySnapshot.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/SchedulingDbContextModelSnapshot.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations/SchedulingDbContextModelSnapshot.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxMessage.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxMessage.cs>) | Hiện thực lưu trữ, dependency hoặc worker. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxPublisher.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxPublisher.cs>) | Hiện thực lưu trữ, dependency hoặc worker. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs>) | Hiện thực lưu trữ, dependency hoặc worker. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/SchedulingDbContext.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/SchedulingDbContext.cs>) | Mapping bảng, quan hệ, index và concurrency. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Program.cs](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Program.cs>) | Khởi động API, DI, middleware, worker và migration. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/Properties/launchSettings.json](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Properties/launchSettings.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/TutorMatching.Scheduling.Api.csproj](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/TutorMatching.Scheduling.Api.csproj>) | Project .NET và dependency references. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/appsettings.Development.json](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/appsettings.Development.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Services/Scheduling/TutorMatching.Scheduling.Api/appsettings.json](<../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/appsettings.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |

## Backend — Student

| File nguồn | Trách nhiệm |
|---|---|
| [src/Services/Student/TutorMatching.Student.Api/Profiles/Domain/SavedTutor.cs](<../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Domain/SavedTutor.cs>) | Mô hình và quy tắc nghiệp vụ. |
| [src/Services/Student/TutorMatching.Student.Api/Profiles/Domain/StudentProfile.cs](<../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Domain/StudentProfile.cs>) | Mô hình và quy tắc nghiệp vụ. |
| [src/Services/Student/TutorMatching.Student.Api/Profiles/Api/StudentEndpoints.cs](<../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Api/StudentEndpoints.cs>) | Route, DTO, quyền, điều phối và response HTTP. |
| [src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/20261114040949_InitialStudent.Designer.cs](<../../../src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/20261114040949_InitialStudent.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/20261114040949_InitialStudent.cs](<../../../src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/20261114040949_InitialStudent.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/20261114140757_AddStudentAvatar.Designer.cs](<../../../src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/20261114140757_AddStudentAvatar.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/20261114140757_AddStudentAvatar.cs](<../../../src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/20261114140757_AddStudentAvatar.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/20261115025717_PersistSavedTutors.Designer.cs](<../../../src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/20261115025717_PersistSavedTutors.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/20261115025717_PersistSavedTutors.cs](<../../../src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/20261115025717_PersistSavedTutors.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/StudentDbContextModelSnapshot.cs](<../../../src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations/StudentDbContextModelSnapshot.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/StudentDbContext.cs](<../../../src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/StudentDbContext.cs>) | Mapping bảng, quan hệ, index và concurrency. |
| [src/Services/Student/TutorMatching.Student.Api/Profiles/Application/StudentProfileBootstrap.cs](<../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Application/StudentProfileBootstrap.cs>) | Hiện thực lưu trữ, dependency hoặc worker. |
| [src/Services/Student/TutorMatching.Student.Api/Program.cs](<../../../src/Services/Student/TutorMatching.Student.Api/Program.cs>) | Khởi động API, DI, middleware, worker và migration. |
| [src/Services/Student/TutorMatching.Student.Api/Properties/launchSettings.json](<../../../src/Services/Student/TutorMatching.Student.Api/Properties/launchSettings.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Services/Student/TutorMatching.Student.Api/TutorMatching.Student.Api.csproj](<../../../src/Services/Student/TutorMatching.Student.Api/TutorMatching.Student.Api.csproj>) | Project .NET và dependency references. |
| [src/Services/Student/TutorMatching.Student.Api/appsettings.Development.json](<../../../src/Services/Student/TutorMatching.Student.Api/appsettings.Development.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Services/Student/TutorMatching.Student.Api/appsettings.json](<../../../src/Services/Student/TutorMatching.Student.Api/appsettings.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |

## Backend — Tutor

| File nguồn | Trách nhiệm |
|---|---|
| [src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Domain/Course.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Domain/Course.cs>) | Mô hình và quy tắc nghiệp vụ. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Subjects/Domain/Subject.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Subjects/Domain/Subject.cs>) | Mô hình và quy tắc nghiệp vụ. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Domain/TutorProfile.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Domain/TutorProfile.cs>) | Mô hình và quy tắc nghiệp vụ. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Api/CourseEndpoints.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Api/CourseEndpoints.cs>) | Route, DTO, quyền, điều phối và response HTTP. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Api/CourseLifecycleEndpoints.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Api/CourseLifecycleEndpoints.cs>) | Route, DTO, quyền, điều phối và response HTTP. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Api/TutorEndpoints.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Api/TutorEndpoints.cs>) | Route, DTO, quyền, điều phối và response HTTP. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114040945_InitialTutor.Designer.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114040945_InitialTutor.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114040945_InitialTutor.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114040945_InitialTutor.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114114508_AddCourses.Designer.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114114508_AddCourses.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114114508_AddCourses.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114114508_AddCourses.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114135909_AddEnrollmentNotices.Designer.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114135909_AddEnrollmentNotices.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114135909_AddEnrollmentNotices.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114135909_AddEnrollmentNotices.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114140802_AddEnrollmentNoticeAvatar.Designer.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114140802_AddEnrollmentNoticeAvatar.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114140802_AddEnrollmentNoticeAvatar.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114140802_AddEnrollmentNoticeAvatar.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114171706_AddCourseLifecycle.Designer.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114171706_AddCourseLifecycle.Designer.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114171706_AddCourseLifecycle.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/20261114171706_AddCourseLifecycle.cs>) | Thay đổi schema; đọc theo thứ tự migration. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/TutorDbContextModelSnapshot.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations/TutorDbContextModelSnapshot.cs>) | Metadata/model EF sinh theo migration; đối chiếu schema. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/TutorDbContext.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/TutorDbContext.cs>) | Mapping bảng, quan hệ, index và concurrency. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Program.cs](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Program.cs>) | Khởi động API, DI, middleware, worker và migration. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/Properties/launchSettings.json](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/Properties/launchSettings.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/TutorMatching.Tutor.Api.csproj](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/TutorMatching.Tutor.Api.csproj>) | Project .NET và dependency references. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/appsettings.Development.json](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/appsettings.Development.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Services/Tutor/TutorMatching.Tutor.Api/appsettings.json](<../../../src/Services/Tutor/TutorMatching.Tutor.Api/appsettings.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |

## Frontend

| File nguồn | Trách nhiệm |
|---|---|
| [src/Web/TutorMatching.Web/.dockerignore](<../../../src/Web/TutorMatching.Web/.dockerignore>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/Dockerfile](<../../../src/Web/TutorMatching.Web/Dockerfile>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/README.md](<../../../src/Web/TutorMatching.Web/README.md>) | Tài liệu, hợp đồng hoặc kế hoạch; không tự chứng minh tính năng đã chạy. |
| [src/Web/TutorMatching.Web/index.html](<../../../src/Web/TutorMatching.Web/index.html>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/nginx.conf](<../../../src/Web/TutorMatching.Web/nginx.conf>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/package-lock.json](<../../../src/Web/TutorMatching.Web/package-lock.json>) | Khóa dependency để cài đặt lặp lại. |
| [src/Web/TutorMatching.Web/package.json](<../../../src/Web/TutorMatching.Web/package.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/playwright.config.ts](<../../../src/Web/TutorMatching.Web/playwright.config.ts>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/playwright.live.config.ts](<../../../src/Web/TutorMatching.Web/playwright.live.config.ts>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/public/assets/figma/auth-chevron-muted.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/auth-chevron-muted.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/auth-chevron-white.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/auth-chevron-white.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/auth-icon-04.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/auth-icon-04.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/auth-icon-05.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/auth-icon-05.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/auth-icon-06.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/auth-icon-06.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/auth-icon-07.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/auth-icon-07.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/auth-icon-08.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/auth-icon-08.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/auth-icon-09.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/auth-icon-09.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/auth-icon-10.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/auth-icon-10.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/auth-icon-11.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/auth-icon-11.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/auth-tutor-01.jpg](<../../../src/Web/TutorMatching.Web/public/assets/figma/auth-tutor-01.jpg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/auth-tutor-02.jpg](<../../../src/Web/TutorMatching.Web/public/assets/figma/auth-tutor-02.jpg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/auth-tutor-03.jpg](<../../../src/Web/TutorMatching.Web/public/assets/figma/auth-tutor-03.jpg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/brand-mark.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/brand-mark.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/dashboard-app.png](<../../../src/Web/TutorMatching.Web/public/assets/figma/dashboard-app.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/dashboard-avatar-1.png](<../../../src/Web/TutorMatching.Web/public/assets/figma/dashboard-avatar-1.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/dashboard-avatar-2.png](<../../../src/Web/TutorMatching.Web/public/assets/figma/dashboard-avatar-2.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/dashboard-avatar-3.png](<../../../src/Web/TutorMatching.Web/public/assets/figma/dashboard-avatar-3.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/dashboard-course-camera.png](<../../../src/Web/TutorMatching.Web/public/assets/figma/dashboard-course-camera.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/dashboard-course-ui.png](<../../../src/Web/TutorMatching.Web/public/assets/figma/dashboard-course-ui.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/dashboard-figma.png](<../../../src/Web/TutorMatching.Web/public/assets/figma/dashboard-figma.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/dashboard-research.png](<../../../src/Web/TutorMatching.Web/public/assets/figma/dashboard-research.png>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/dashboard-zoom.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/dashboard-zoom.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/default-avatar.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/default-avatar.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/gilroy-bold.otf](<../../../src/Web/TutorMatching.Web/public/assets/figma/gilroy-bold.otf>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/gilroy-medium.otf](<../../../src/Web/TutorMatching.Web/public/assets/figma/gilroy-medium.otf>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/gilroy-regular.otf](<../../../src/Web/TutorMatching.Web/public/assets/figma/gilroy-regular.otf>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/gilroy-semibold.otf](<../../../src/Web/TutorMatching.Web/public/assets/figma/gilroy-semibold.otf>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/nav-bell.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/nav-bell.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/nav-clock.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/nav-clock.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/nav-dashboard.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/nav-dashboard.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/nav-logout.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/nav-logout.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/nav-profile.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/nav-profile.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/nav-search.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/nav-search.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/nav-settings.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/nav-settings.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/nav-teacher-alt.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/nav-teacher-alt.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/nav-teacher.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/nav-teacher.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/booking-conflict.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/booking-conflict.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/booking-hold.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/booking-hold.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/booking-success.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/booking-success.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/cancel-warning.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/cancel-warning.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/empty-bookings.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/empty-bookings.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/forbidden.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/forbidden.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/loading.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/loading.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/maintenance.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/maintenance.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/no-results.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/no-results.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/not-found.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/not-found.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/offline.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/offline.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/rate-limited.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/rate-limited.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/server-error.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/server-error.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/session-expired.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/session-expired.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/toast-error.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/toast-error.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/toast-info.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/toast-info.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/toast-success.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/toast-success.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/states/toast-warning.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/states/toast-warning.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-01.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-01.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-02.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-02.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-03.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-03.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-04.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-04.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-05.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-05.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-06.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-06.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-07.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-07.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-08.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-08.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-09.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-09.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-10.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-10.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-11.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-11.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-12.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-12.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-13.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-13.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-14.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-14.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-15.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-15.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-16.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-16.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-17.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-17.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-18.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-18.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-19.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-19.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-icon-20.svg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-icon-20.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-tutor-1.jpg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-tutor-1.jpg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-tutor-2.jpg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-tutor-2.jpg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/student-tutor-3.jpg](<../../../src/Web/TutorMatching.Web/public/assets/figma/student-tutor-3.jpg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/tutor-minh-anh.jpg](<../../../src/Web/TutorMatching.Web/public/assets/figma/tutor-minh-anh.jpg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/tutor-quang-huy.jpg](<../../../src/Web/TutorMatching.Web/public/assets/figma/tutor-quang-huy.jpg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/figma/tutor-thu-ha.jpg](<../../../src/Web/TutorMatching.Web/public/assets/figma/tutor-thu-ha.jpg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/assets/illustrations/teddy-reading.webp](<../../../src/Web/TutorMatching.Web/public/assets/illustrations/teddy-reading.webp>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/public/favicon.svg](<../../../src/Web/TutorMatching.Web/public/favicon.svg>) | Asset giao diện hoặc ảnh minh họa, không phải quy tắc backend. |
| [src/Web/TutorMatching.Web/src/api/GatewayClient.test.ts](<../../../src/Web/TutorMatching.Web/src/api/GatewayClient.test.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/api/GatewayClient.ts](<../../../src/Web/TutorMatching.Web/src/api/GatewayClient.ts>) | Client HTTP, kiểu dữ liệu, session hoặc state loading. |
| [src/Web/TutorMatching.Web/src/api/browserSession.test.ts](<../../../src/Web/TutorMatching.Web/src/api/browserSession.test.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/api/browserSession.ts](<../../../src/Web/TutorMatching.Web/src/api/browserSession.ts>) | Client HTTP, kiểu dữ liệu, session hoặc state loading. |
| [src/Web/TutorMatching.Web/src/api/index.ts](<../../../src/Web/TutorMatching.Web/src/api/index.ts>) | Client HTTP, kiểu dữ liệu, session hoặc state loading. |
| [src/Web/TutorMatching.Web/src/api/resilientFetch.test.ts](<../../../src/Web/TutorMatching.Web/src/api/resilientFetch.test.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/api/resilientFetch.ts](<../../../src/Web/TutorMatching.Web/src/api/resilientFetch.ts>) | Client HTTP, kiểu dữ liệu, session hoặc state loading. |
| [src/Web/TutorMatching.Web/src/api/useGatewayResource.test.tsx](<../../../src/Web/TutorMatching.Web/src/api/useGatewayResource.test.tsx>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/api/useGatewayResource.ts](<../../../src/Web/TutorMatching.Web/src/api/useGatewayResource.ts>) | Client HTTP, kiểu dữ liệu, session hoặc state loading. |
| [src/Web/TutorMatching.Web/src/app/App.test.tsx](<../../../src/Web/TutorMatching.Web/src/app/App.test.tsx>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/app/App.tsx](<../../../src/Web/TutorMatching.Web/src/app/App.tsx>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/src/app/routes.tsx](<../../../src/Web/TutorMatching.Web/src/app/routes.tsx>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/src/design-system/BrandMark.tsx](<../../../src/Web/TutorMatching.Web/src/design-system/BrandMark.tsx>) | Component, token hoặc style giao diện dùng chung. |
| [src/Web/TutorMatching.Web/src/design-system/Button.tsx](<../../../src/Web/TutorMatching.Web/src/design-system/Button.tsx>) | Component, token hoặc style giao diện dùng chung. |
| [src/Web/TutorMatching.Web/src/design-system/CourseIcon.tsx](<../../../src/Web/TutorMatching.Web/src/design-system/CourseIcon.tsx>) | Component, token hoặc style giao diện dùng chung. |
| [src/Web/TutorMatching.Web/src/design-system/Select.tsx](<../../../src/Web/TutorMatching.Web/src/design-system/Select.tsx>) | Component, token hoặc style giao diện dùng chung. |
| [src/Web/TutorMatching.Web/src/design-system/StatusBadge.tsx](<../../../src/Web/TutorMatching.Web/src/design-system/StatusBadge.tsx>) | Component, token hoặc style giao diện dùng chung. |
| [src/Web/TutorMatching.Web/src/design-system/Surface.tsx](<../../../src/Web/TutorMatching.Web/src/design-system/Surface.tsx>) | Component, token hoặc style giao diện dùng chung. |
| [src/Web/TutorMatching.Web/src/design-system/TextField.tsx](<../../../src/Web/TutorMatching.Web/src/design-system/TextField.tsx>) | Component, token hoặc style giao diện dùng chung. |
| [src/Web/TutorMatching.Web/src/design-system/base.css](<../../../src/Web/TutorMatching.Web/src/design-system/base.css>) | Component, token hoặc style giao diện dùng chung. |
| [src/Web/TutorMatching.Web/src/design-system/motion.css](<../../../src/Web/TutorMatching.Web/src/design-system/motion.css>) | Component, token hoặc style giao diện dùng chung. |
| [src/Web/TutorMatching.Web/src/design-system/primitives.css](<../../../src/Web/TutorMatching.Web/src/design-system/primitives.css>) | Component, token hoặc style giao diện dùng chung. |
| [src/Web/TutorMatching.Web/src/design-system/primitives.test.tsx](<../../../src/Web/TutorMatching.Web/src/design-system/primitives.test.tsx>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/design-system/select.css](<../../../src/Web/TutorMatching.Web/src/design-system/select.css>) | Component, token hoặc style giao diện dùng chung. |
| [src/Web/TutorMatching.Web/src/design-system/tokens.css](<../../../src/Web/TutorMatching.Web/src/design-system/tokens.css>) | Component, token hoặc style giao diện dùng chung. |
| [src/Web/TutorMatching.Web/src/features/auth/AuthLayout.tsx](<../../../src/Web/TutorMatching.Web/src/features/auth/AuthLayout.tsx>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/auth/AuthRoutes.test.tsx](<../../../src/Web/TutorMatching.Web/src/features/auth/AuthRoutes.test.tsx>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/features/auth/AuthRoutes.tsx](<../../../src/Web/TutorMatching.Web/src/features/auth/AuthRoutes.tsx>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/auth/auth.css](<../../../src/Web/TutorMatching.Web/src/features/auth/auth.css>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/states/StateGallery.test.tsx](<../../../src/Web/TutorMatching.Web/src/features/states/StateGallery.test.tsx>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/features/states/StateGallery.tsx](<../../../src/Web/TutorMatching.Web/src/features/states/StateGallery.tsx>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/states/states.css](<../../../src/Web/TutorMatching.Web/src/features/states/states.css>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/student/BookingFlow.tsx](<../../../src/Web/TutorMatching.Web/src/features/student/BookingFlow.tsx>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/student/CourseCalendar.tsx](<../../../src/Web/TutorMatching.Web/src/features/student/CourseCalendar.tsx>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/student/StudentRoutes.test.tsx](<../../../src/Web/TutorMatching.Web/src/features/student/StudentRoutes.test.tsx>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/features/student/StudentRoutes.tsx](<../../../src/Web/TutorMatching.Web/src/features/student/StudentRoutes.tsx>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/student/StudentSchedule.tsx](<../../../src/Web/TutorMatching.Web/src/features/student/StudentSchedule.tsx>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/student/student.css](<../../../src/Web/TutorMatching.Web/src/features/student/student.css>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/student/tutor-profile.css](<../../../src/Web/TutorMatching.Web/src/features/student/tutor-profile.css>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/tutor/TutorLive.tsx](<../../../src/Web/TutorMatching.Web/src/features/tutor/TutorLive.tsx>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/tutor/TutorRoutes.test.tsx](<../../../src/Web/TutorMatching.Web/src/features/tutor/TutorRoutes.test.tsx>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/features/tutor/TutorRoutes.tsx](<../../../src/Web/TutorMatching.Web/src/features/tutor/TutorRoutes.tsx>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/tutor/tutor-live.css](<../../../src/Web/TutorMatching.Web/src/features/tutor/tutor-live.css>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/features/tutor/tutor.css](<../../../src/Web/TutorMatching.Web/src/features/tutor/tutor.css>) | Màn hình và cách hiển thị theo nhóm chức năng. |
| [src/Web/TutorMatching.Web/src/main.tsx](<../../../src/Web/TutorMatching.Web/src/main.tsx>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/src/shared/AccountSettingsPanel.tsx](<../../../src/Web/TutorMatching.Web/src/shared/AccountSettingsPanel.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/ActionNotifications.test.tsx](<../../../src/Web/TutorMatching.Web/src/shared/ActionNotifications.test.tsx>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/shared/ActionNotifications.tsx](<../../../src/Web/TutorMatching.Web/src/shared/ActionNotifications.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/AppShell.tsx](<../../../src/Web/TutorMatching.Web/src/shared/AppShell.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/BookingCelebration.tsx](<../../../src/Web/TutorMatching.Web/src/shared/BookingCelebration.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/BookingDetailsPanel.tsx](<../../../src/Web/TutorMatching.Web/src/shared/BookingDetailsPanel.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/CourseLifecycleActions.tsx](<../../../src/Web/TutorMatching.Web/src/shared/CourseLifecycleActions.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/CourseTicker.tsx](<../../../src/Web/TutorMatching.Web/src/shared/CourseTicker.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/FriendlyEmptyState.tsx](<../../../src/Web/TutorMatching.Web/src/shared/FriendlyEmptyState.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/GlobalSearch.tsx](<../../../src/Web/TutorMatching.Web/src/shared/GlobalSearch.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/MemberAvatars.tsx](<../../../src/Web/TutorMatching.Web/src/shared/MemberAvatars.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/MessageShortcut.tsx](<../../../src/Web/TutorMatching.Web/src/shared/MessageShortcut.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/MessagesScreen.test.tsx](<../../../src/Web/TutorMatching.Web/src/shared/MessagesScreen.test.tsx>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/shared/MessagesScreen.tsx](<../../../src/Web/TutorMatching.Web/src/shared/MessagesScreen.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/MotionLink.tsx](<../../../src/Web/TutorMatching.Web/src/shared/MotionLink.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/MyCourses.tsx](<../../../src/Web/TutorMatching.Web/src/shared/MyCourses.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/NotificationDropdown.tsx](<../../../src/Web/TutorMatching.Web/src/shared/NotificationDropdown.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/ProfileCompletionGate.test.tsx](<../../../src/Web/TutorMatching.Web/src/shared/ProfileCompletionGate.test.tsx>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/shared/ProfileCompletionGate.tsx](<../../../src/Web/TutorMatching.Web/src/shared/ProfileCompletionGate.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/SettingsCompanion.tsx](<../../../src/Web/TutorMatching.Web/src/shared/SettingsCompanion.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/SettingsViewport.tsx](<../../../src/Web/TutorMatching.Web/src/shared/SettingsViewport.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/TeddyCompanion.tsx](<../../../src/Web/TutorMatching.Web/src/shared/TeddyCompanion.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/Toast.test.tsx](<../../../src/Web/TutorMatching.Web/src/shared/Toast.test.tsx>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/shared/Toast.tsx](<../../../src/Web/TutorMatching.Web/src/shared/Toast.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/account-settings.css](<../../../src/Web/TutorMatching.Web/src/shared/account-settings.css>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/booking-details-panel.css](<../../../src/Web/TutorMatching.Web/src/shared/booking-details-panel.css>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/course-lifecycle.css](<../../../src/Web/TutorMatching.Web/src/shared/course-lifecycle.css>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/course-ticker.css](<../../../src/Web/TutorMatching.Web/src/shared/course-ticker.css>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/courses.ts](<../../../src/Web/TutorMatching.Web/src/shared/courses.ts>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/friendly-empty-state.css](<../../../src/Web/TutorMatching.Web/src/shared/friendly-empty-state.css>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/global-search.css](<../../../src/Web/TutorMatching.Web/src/shared/global-search.css>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/messages.css](<../../../src/Web/TutorMatching.Web/src/shared/messages.css>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/my-courses.css](<../../../src/Web/TutorMatching.Web/src/shared/my-courses.css>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/notification-dropdown.css](<../../../src/Web/TutorMatching.Web/src/shared/notification-dropdown.css>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/notificationEvents.ts](<../../../src/Web/TutorMatching.Web/src/shared/notificationEvents.ts>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/notificationPresentation.test.tsx](<../../../src/Web/TutorMatching.Web/src/shared/notificationPresentation.test.tsx>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/src/shared/notificationPresentation.tsx](<../../../src/Web/TutorMatching.Web/src/shared/notificationPresentation.tsx>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/prepareAvatar.ts](<../../../src/Web/TutorMatching.Web/src/shared/prepareAvatar.ts>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/settings-companion.css](<../../../src/Web/TutorMatching.Web/src/shared/settings-companion.css>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/status-colors.css](<../../../src/Web/TutorMatching.Web/src/shared/status-colors.css>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/teddy-companion.css](<../../../src/Web/TutorMatching.Web/src/shared/teddy-companion.css>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/shared/toast.css](<../../../src/Web/TutorMatching.Web/src/shared/toast.css>) | Thành phần giao diện hoặc logic dùng ở nhiều màn. |
| [src/Web/TutorMatching.Web/src/test/setup.ts](<../../../src/Web/TutorMatching.Web/src/test/setup.ts>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/src/vite-env.d.ts](<../../../src/Web/TutorMatching.Web/src/vite-env.d.ts>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/tests/audit/ui-audit.mjs](<../../../src/Web/TutorMatching.Web/tests/audit/ui-audit.mjs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/account-features.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/account-features.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/auth-flow.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/auth-flow.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/availability-layout.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/availability-layout.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/avatar-upload.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/avatar-upload.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/booking-confirmation-layout.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/booking-confirmation-layout.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/calendar-auto-scroll.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/calendar-auto-scroll.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/calendar-timezone.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/calendar-timezone.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/course-library-layout.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/course-library-layout.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/course-lifecycle.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/course-lifecycle.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/course-ticker.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/course-ticker.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/dashboard-controls-motion.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/dashboard-controls-motion.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/enrollment-notifications.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/enrollment-notifications.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/friendly-empty-states.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/friendly-empty-states.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/global-search.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/global-search.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/messaging.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/messaging.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/my-courses.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/my-courses.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/notification-presentation.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/notification-presentation.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/persisted-platform.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/persisted-platform.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/persistent-navigation.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/persistent-navigation.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/personal-calendar.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/personal-calendar.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/registration-verification.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/registration-verification.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/retry-recovery.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/retry-recovery.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/role-ui-parity.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/role-ui-parity.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/settings-companion.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/settings-companion.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/student-profile-link.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/student-profile-link.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/styled-select.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/styled-select.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/tutor-course-details.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/tutor-course-details.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/tutor-grid.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/tutor-grid.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/tutor-profile-layout.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/tutor-profile-layout.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/tutor-scheduling.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/tutor-scheduling.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/ui-polish.spec.ts](<../../../src/Web/TutorMatching.Web/tests/live/ui-polish.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/live/verifyEmail.ts](<../../../src/Web/TutorMatching.Web/tests/live/verifyEmail.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/visual/calendar-collision.spec.ts](<../../../src/Web/TutorMatching.Web/tests/visual/calendar-collision.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/visual/calendar-navigation.spec.ts](<../../../src/Web/TutorMatching.Web/tests/visual/calendar-navigation.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/visual/calendar-responsive.spec.ts](<../../../src/Web/TutorMatching.Web/tests/visual/calendar-responsive.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/visual/calendar-scroll.spec.ts](<../../../src/Web/TutorMatching.Web/tests/visual/calendar-scroll.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/visual/calendar-slide.spec.ts](<../../../src/Web/TutorMatching.Web/tests/visual/calendar-slide.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/visual/notification-dropdown.spec.ts](<../../../src/Web/TutorMatching.Web/tests/visual/notification-dropdown.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/visual/routes.spec.ts](<../../../src/Web/TutorMatching.Web/tests/visual/routes.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tests/visual/tab-motion.spec.ts](<../../../src/Web/TutorMatching.Web/tests/visual/tab-motion.spec.ts>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [src/Web/TutorMatching.Web/tsconfig.app.json](<../../../src/Web/TutorMatching.Web/tsconfig.app.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/tsconfig.json](<../../../src/Web/TutorMatching.Web/tsconfig.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/tsconfig.node.json](<../../../src/Web/TutorMatching.Web/tsconfig.node.json>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |
| [src/Web/TutorMatching.Web/vite.config.ts](<../../../src/Web/TutorMatching.Web/vite.config.ts>) | Cấu hình, điểm vào hoặc thành phần hỗ trợ theo tên và phạm vi thư mục. |

## Kiểm thử backend

| File nguồn | Trách nhiệm |
|---|---|
| [tests/Architecture/TutorMatching.Architecture.Tests/TutorMatching.Architecture.Tests.csproj](<../../../tests/Architecture/TutorMatching.Architecture.Tests/TutorMatching.Architecture.Tests.csproj>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Architecture/TutorMatching.Architecture.Tests/WorkspaceStructureTests.cs](<../../../tests/Architecture/TutorMatching.Architecture.Tests/WorkspaceStructureTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/BuildingBlocks/TutorMatching.BuildingBlocks.Tests/JwtOptionsTests.cs](<../../../tests/BuildingBlocks/TutorMatching.BuildingBlocks.Tests/JwtOptionsTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/BuildingBlocks/TutorMatching.BuildingBlocks.Tests/SmtpSettingsTests.cs](<../../../tests/BuildingBlocks/TutorMatching.BuildingBlocks.Tests/SmtpSettingsTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/BuildingBlocks/TutorMatching.BuildingBlocks.Tests/TutorMatching.BuildingBlocks.Tests.csproj](<../../../tests/BuildingBlocks/TutorMatching.BuildingBlocks.Tests/TutorMatching.BuildingBlocks.Tests.csproj>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Gateway/TutorMatching.Gateway.Tests/GatewayRoutingTests.cs](<../../../tests/Gateway/TutorMatching.Gateway.Tests/GatewayRoutingTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Gateway/TutorMatching.Gateway.Tests/SlotComposerTests.cs](<../../../tests/Gateway/TutorMatching.Gateway.Tests/SlotComposerTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Gateway/TutorMatching.Gateway.Tests/TutorMatching.Gateway.Tests.csproj](<../../../tests/Gateway/TutorMatching.Gateway.Tests/TutorMatching.Gateway.Tests.csproj>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Identity/TutorMatching.Identity.Tests/AccountRecoveryTests.cs](<../../../tests/Identity/TutorMatching.Identity.Tests/AccountRecoveryTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Identity/TutorMatching.Identity.Tests/EmailVerificationTests.cs](<../../../tests/Identity/TutorMatching.Identity.Tests/EmailVerificationTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Identity/TutorMatching.Identity.Tests/IdentityApiTests.cs](<../../../tests/Identity/TutorMatching.Identity.Tests/IdentityApiTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Identity/TutorMatching.Identity.Tests/RefreshSessionTests.cs](<../../../tests/Identity/TutorMatching.Identity.Tests/RefreshSessionTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Identity/TutorMatching.Identity.Tests/TokenServiceTests.cs](<../../../tests/Identity/TutorMatching.Identity.Tests/TokenServiceTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Identity/TutorMatching.Identity.Tests/TutorMatching.Identity.Tests.csproj](<../../../tests/Identity/TutorMatching.Identity.Tests/TutorMatching.Identity.Tests.csproj>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Identity/TutorMatching.Identity.Tests/UserAccountTests.cs](<../../../tests/Identity/TutorMatching.Identity.Tests/UserAccountTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Notification/TutorMatching.Notification.Tests/BookingEventProjectorTests.cs](<../../../tests/Notification/TutorMatching.Notification.Tests/BookingEventProjectorTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Notification/TutorMatching.Notification.Tests/MultiInstanceRecoveryTests.cs](<../../../tests/Notification/TutorMatching.Notification.Tests/MultiInstanceRecoveryTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Notification/TutorMatching.Notification.Tests/NotificationTests.cs](<../../../tests/Notification/TutorMatching.Notification.Tests/NotificationTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Notification/TutorMatching.Notification.Tests/ReminderRecipientTests.cs](<../../../tests/Notification/TutorMatching.Notification.Tests/ReminderRecipientTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Notification/TutorMatching.Notification.Tests/ReminderScheduleTests.cs](<../../../tests/Notification/TutorMatching.Notification.Tests/ReminderScheduleTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Notification/TutorMatching.Notification.Tests/TutorMatching.Notification.Tests.csproj](<../../../tests/Notification/TutorMatching.Notification.Tests/TutorMatching.Notification.Tests.csproj>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Scheduling/TutorMatching.Scheduling.Tests/BookingTests.cs](<../../../tests/Scheduling/TutorMatching.Scheduling.Tests/BookingTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Scheduling/TutorMatching.Scheduling.Tests/OutboxMessageTests.cs](<../../../tests/Scheduling/TutorMatching.Scheduling.Tests/OutboxMessageTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Scheduling/TutorMatching.Scheduling.Tests/OutboxRecoveryTests.cs](<../../../tests/Scheduling/TutorMatching.Scheduling.Tests/OutboxRecoveryTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Scheduling/TutorMatching.Scheduling.Tests/RedisBookingHoldStoreIntegrationTests.cs](<../../../tests/Scheduling/TutorMatching.Scheduling.Tests/RedisBookingHoldStoreIntegrationTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Scheduling/TutorMatching.Scheduling.Tests/TimeSlotTests.cs](<../../../tests/Scheduling/TutorMatching.Scheduling.Tests/TimeSlotTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Scheduling/TutorMatching.Scheduling.Tests/TutorMatching.Scheduling.Tests.csproj](<../../../tests/Scheduling/TutorMatching.Scheduling.Tests/TutorMatching.Scheduling.Tests.csproj>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Student/TutorMatching.Student.Tests/StudentProfileTests.cs](<../../../tests/Student/TutorMatching.Student.Tests/StudentProfileTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Student/TutorMatching.Student.Tests/TutorMatching.Student.Tests.csproj](<../../../tests/Student/TutorMatching.Student.Tests/TutorMatching.Student.Tests.csproj>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Tutor/TutorMatching.Tutor.Tests/TutorMatching.Tutor.Tests.csproj](<../../../tests/Tutor/TutorMatching.Tutor.Tests/TutorMatching.Tutor.Tests.csproj>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
| [tests/Tutor/TutorMatching.Tutor.Tests/TutorProfileTests.cs](<../../../tests/Tutor/TutorMatching.Tutor.Tests/TutorProfileTests.cs>) | Kiểm thử, fixture hoặc cấu hình test; chưa phải bằng chứng đã chạy đạt. |
