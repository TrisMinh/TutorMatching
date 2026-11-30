# Tra cứu kỹ thuật

[Mục lục chung](../README.md)

Dùng nhóm này để tìm hợp đồng, cấu hình và chi tiết triển khai. Nếu chưa hiểu khái niệm, đọc [giáo trình](../01-hoc-du-an/README.md) trước. Các mô tả thiết kế phải đối chiếu với code hiện tại khi có khác biệt.

## Bảo mật

- [JWT và phân quyền](bao-mat/jwt-and-authorization.md).
- [Secret và bảo vệ dữ liệu](bao-mat/secrets-and-data-protection.md).
- [Security hardening](bao-mat/security-hardening.md).

## Các service

- [Vòng đời khóa học](dich-vu/course-lifecycle.md).
- [Identity Service](dich-vu/identity-service.md).
- [Notification Service](dich-vu/notification-service.md).
- [Scheduling Service](dich-vu/scheduling-service.md).
- [Student Service](dich-vu/student-service.md).
- [Tutor Service](dich-vu/tutor-service.md).

## Hợp đồng dữ liệu

- [Dữ liệu lưu thật và kiểm chứng liên kết](hop-dong/data-and-validation.md).
- [Student–Tutor messaging (five services)](hop-dong/messaging-contract.md).
- [Optional student learning profile](hop-dong/student-profile-contract.md).

## Kiến trúc

- [Tiêu chuẩn REST API](kien-truc/api-standards.md).
- [Nhật ký quyết định kiến trúc](kien-truc/architecture-decisions.md).
- [Quyền sở hữu dữ liệu](kien-truc/data-ownership.md).
- [Mô hình miền và ubiquitous language](kien-truc/domain-model.md).
- [Danh mục integration event](kien-truc/event-catalog.md).
- [Giao tiếp giữa các service](kien-truc/service-communication.md).
- [Kiến trúc hệ thống](kien-truc/system-architecture.md).

## Nền tảng và cấu hình

- [YARP API Gateway](nen-tang/api-gateway.md).
- [Tham chiếu cấu hình](nen-tang/configuration-reference.md).
- [Docker Compose](nen-tang/docker-compose.md).
- [Instance và thuật toán điều phối Scheduling](nen-tang/instances-load-balancing.md).
- [Personal schedule contract](nen-tang/personal-schedule-api.md).
- [Cổng và networking](nen-tang/ports-and-networking.md).
- [PostgreSQL](nen-tang/postgresql.md).
- [RabbitMQ](nen-tang/rabbitmq.md).
- [Redis](nen-tang/redis.md).
- [Retry, rollback và phục hồi tiến trình](nen-tang/retry-rollback-recovery.md).
- [Schedule-aware matching contract](nen-tang/schedule-aware-matching.md).

## Sơ đồ

- [Sơ đồ kiến trúc](so-do/architecture.md).
- [Sơ đồ dữ liệu](so-do/data.md).
- [Sơ đồ domain](so-do/domain.md).
- [Sơ đồ kiến trúc và kỹ thuật](so-do/README.md).
- [Sơ đồ tuần tự](so-do/sequences.md).
- [Sơ đồ trạng thái và hạ tầng](so-do/state-and-infrastructure.md).

## Tài khoản

- [Chính sách hủy booking](tai-khoan/cancellation-policy.md).
- [Email reminder cho booking và course](tai-khoan/email-reminders.md).
- [Đăng ký và xác minh email](tai-khoan/email-verification.md).
- [Quên và đặt lại mật khẩu](tai-khoan/password-recovery.md).
- [Settings có lưu và áp dụng nghiệp vụ](tai-khoan/settings.md).
