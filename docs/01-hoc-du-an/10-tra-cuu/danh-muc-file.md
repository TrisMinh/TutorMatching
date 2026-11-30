# Bản đồ file theo cấu trúc hiện tại

[Mục lục học](../README.md)

Đối chiếu cấu trúc feature tại commit `f5f92e1` ngày 30/11/2026. Bản đồ này tập trung vào code cần đọc; không liệt kê từng ảnh, file build hay dependency. Không dùng số lượng file của phiên bản cũ để mô tả bản hiện tại.

## Đọc một chức năng theo thứ tự nào?

1. **Api**: URL, input, policy và lời gọi Application.
2. **Application**: thao tác thực hiện, kiểm tra, query/transaction và gọi dependency.
3. **Domain**: mô hình cùng quy tắc trạng thái/giá trị.
4. **Infrastructure**: hiện thực HTTP, Redis, SMTP, messaging.
5. **Infrastructure/Persistence ở gốc service**: DbContext và migration dùng chung của service.

Application hiện vẫn dùng EF Core và một số client kỹ thuật trực tiếp; cách tổ chức này không phải Hexagonal thuần. `*Handlers.cs` chứa hàm hỗ trợ dùng chung, các file use case khác là những phần của cùng lớp partial.

## TutorMatching.Gateway

Điểm khởi động: [Program.cs](../../../src/Gateway/TutorMatching.Gateway/Program.cs).

### Schedule

| File | Trách nhiệm theo vị trí |
|---|---|
| [ScheduleCompositionEndpoints.cs](../../../src/Gateway/TutorMatching.Gateway/Schedule/Api/ScheduleCompositionEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [ScheduleBooking.cs](../../../src/Gateway/TutorMatching.Gateway/Schedule/Application/ScheduleBooking.cs) | Hợp đồng hoặc thao tác điều phối của Schedule |
| [ScheduleCompositionService.cs](../../../src/Gateway/TutorMatching.Gateway/Schedule/Application/ScheduleCompositionService.cs) | Hợp đồng hoặc thao tác điều phối của Schedule |
| [ScheduleCourse.cs](../../../src/Gateway/TutorMatching.Gateway/Schedule/Application/ScheduleCourse.cs) | Hợp đồng hoặc thao tác điều phối của Schedule |
| [ScheduleSession.cs](../../../src/Gateway/TutorMatching.Gateway/Schedule/Application/ScheduleSession.cs) | Hợp đồng hoặc thao tác điều phối của Schedule |
| [ScheduleSubject.cs](../../../src/Gateway/TutorMatching.Gateway/Schedule/Application/ScheduleSubject.cs) | Hợp đồng hoặc thao tác điều phối của Schedule |
| [ScheduleTutor.cs](../../../src/Gateway/TutorMatching.Gateway/Schedule/Application/ScheduleTutor.cs) | Hợp đồng hoặc thao tác điều phối của Schedule |

### Search

| File | Trách nhiệm theo vị trí |
|---|---|
| [SearchCompositionEndpoints.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Api/SearchCompositionEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [AvailableTutor.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Application/AvailableTutor.cs) | Hợp đồng hoặc thao tác điều phối của Search |
| [AvailableTutorSearchResponse.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Application/AvailableTutorSearchResponse.cs) | Hợp đồng hoặc thao tác điều phối của Search |
| [BookedSlotResponse.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Application/BookedSlotResponse.cs) | Hợp đồng hoặc thao tác điều phối của Search |
| [SearchCompositionService.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Application/SearchCompositionService.cs) | Hợp đồng hoặc thao tác điều phối của Search |
| [TutorSearchItem.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Application/TutorSearchItem.cs) | Hợp đồng hoặc thao tác điều phối của Search |
| [TutorSearchResponse.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Application/TutorSearchResponse.cs) | Hợp đồng hoặc thao tác điều phối của Search |
| [TutorSubjectResponse.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Application/TutorSubjectResponse.cs) | Hợp đồng hoặc thao tác điều phối của Search |
| [AvailabilityWindowResponse.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Domain/AvailabilityWindowResponse.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [AvailableSlot.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Domain/AvailableSlot.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [BookedSlotResponseItem.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Domain/BookedSlotResponseItem.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [SlotComposer.cs](../../../src/Gateway/TutorMatching.Gateway/Search/Domain/SlotComposer.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |

## TutorMatching.Identity.Api

Điểm khởi động: [Program.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Program.cs).

### Accounts

| File | Trách nhiệm theo vị trí |
|---|---|
| [AccountEndpoints.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Api/AccountEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [AccountContracts.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Application/AccountContracts.cs) | Hợp đồng hoặc thao tác điều phối của Accounts |
| [AccountHandlers.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Application/AccountHandlers.cs) | Hợp đồng hoặc thao tác điều phối của Accounts |
| [ForgotPassword.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Application/ForgotPassword.cs) | Hợp đồng hoặc thao tác điều phối của Accounts |
| [GetDeliveryPreferences.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Application/GetDeliveryPreferences.cs) | Hợp đồng hoặc thao tác điều phối của Accounts |
| [GetMySettings.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Application/GetMySettings.cs) | Hợp đồng hoặc thao tác điều phối của Accounts |
| [ListHiddenTutors.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Application/ListHiddenTutors.cs) | Hợp đồng hoặc thao tác điều phối của Accounts |
| [ResetPassword.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Application/ResetPassword.cs) | Hợp đồng hoặc thao tác điều phối của Accounts |
| [SaveSettings.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Application/SaveSettings.cs) | Hợp đồng hoặc thao tác điều phối của Accounts |
| [AccountRole.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Domain/AccountRole.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [AccountSettings.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Domain/AccountSettings.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [AccountStatus.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Domain/AccountStatus.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [PasswordReset.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Domain/PasswordReset.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [UserAccount.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Accounts/Domain/UserAccount.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |

### Authentication

| File | Trách nhiệm theo vị trí |
|---|---|
| [AuthEndpoints.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Api/AuthEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [AuthContracts.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Application/AuthContracts.cs) | Hợp đồng hoặc thao tác điều phối của Authentication |
| [AuthHandlers.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Application/AuthHandlers.cs) | Hợp đồng hoặc thao tác điều phối của Authentication |
| [GetCurrentAccount.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Application/GetCurrentAccount.cs) | Hợp đồng hoặc thao tác điều phối của Authentication |
| [LoginAsync.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Application/LoginAsync.cs) | Hợp đồng hoặc thao tác điều phối của Authentication |
| [RefreshAsync.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Application/RefreshAsync.cs) | Hợp đồng hoặc thao tác điều phối của Authentication |
| [RegisterAsync.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Application/RegisterAsync.cs) | Hợp đồng hoặc thao tác điều phối của Authentication |
| [RevokeAsync.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Application/RevokeAsync.cs) | Hợp đồng hoặc thao tác điều phối của Authentication |
| [RefreshSession.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Domain/RefreshSession.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [TokenPair.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Infrastructure/Security/TokenPair.cs) | Adapter kỹ thuật của module |
| [TokenService.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Authentication/Infrastructure/Security/TokenService.cs) | Adapter kỹ thuật của module |

### Infrastructure

| File | Trách nhiệm theo vị trí |
|---|---|
| [IdentityDbContext.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/IdentityDbContext.cs) | Ánh xạ và lưu dữ liệu trong database của service |
| [SecurityAuditEvent.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/SecurityAuditEvent.cs) | Ánh xạ và lưu dữ liệu trong database của service |

Lịch sử schema: [Migrations](../../../src/Services/Identity/TutorMatching.Identity.Api/Infrastructure/Persistence/Migrations).

### Verification

| File | Trách nhiệm theo vị trí |
|---|---|
| [EmailVerificationEndpoints.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Verification/Api/EmailVerificationEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [EmailVerificationHandlers.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Verification/Application/EmailVerificationHandlers.cs) | Hợp đồng hoặc thao tác điều phối của Verification |
| [EmailVerificationService.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Verification/Application/EmailVerificationService.cs) | Hợp đồng hoặc thao tác điều phối của Verification |
| [IVerificationEmailSender.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Verification/Application/IVerificationEmailSender.cs) | Hợp đồng hoặc thao tác điều phối của Verification |
| [ResendAsync.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Verification/Application/ResendAsync.cs) | Hợp đồng hoặc thao tác điều phối của Verification |
| [VerifyAsync.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Verification/Application/VerifyAsync.cs) | Hợp đồng hoặc thao tác điều phối của Verification |
| [EmailVerification.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Verification/Domain/EmailVerification.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [VerificationEmailSender.cs](../../../src/Services/Identity/TutorMatching.Identity.Api/Verification/Infrastructure/Email/VerificationEmailSender.cs) | Gửi thư qua SMTP |

## TutorMatching.Notification.Api

Điểm khởi động: [Program.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Program.cs).

### Infrastructure

| File | Trách nhiệm theo vị trí |
|---|---|
| [DeliveryAttempt.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/DeliveryAttempt.cs) | Ánh xạ và lưu dữ liệu trong database của service |
| [NotificationDbContext.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/NotificationDbContext.cs) | Ánh xạ và lưu dữ liệu trong database của service |
| [ProcessedEvent.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/ProcessedEvent.cs) | Ánh xạ và lưu dữ liệu trong database của service |

Lịch sử schema: [Migrations](../../../src/Services/Notification/TutorMatching.Notification.Api/Infrastructure/Persistence/Migrations).

### Messaging

| File | Trách nhiệm theo vị trí |
|---|---|
| [ConversationEndpoints.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Api/ConversationEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [ConversationContracts.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Application/ConversationContracts.cs) | Hợp đồng hoặc thao tác điều phối của Messaging |
| [ConversationHandlers.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Application/ConversationHandlers.cs) | Hợp đồng hoặc thao tác điều phối của Messaging |
| [GetById.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Application/GetById.cs) | Hợp đồng hoặc thao tác điều phối của Messaging |
| [GetUnread.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Application/GetUnread.cs) | Hợp đồng hoặc thao tác điều phối của Messaging |
| [List.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Application/List.cs) | Hợp đồng hoặc thao tác điều phối của Messaging |
| [Messages.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Application/Messages.cs) | Hợp đồng hoặc thao tác điều phối của Messaging |
| [Read.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Application/Read.cs) | Hợp đồng hoặc thao tác điều phối của Messaging |
| [Send.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Application/Send.cs) | Hợp đồng hoặc thao tác điều phối của Messaging |
| [Start.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Application/Start.cs) | Hợp đồng hoặc thao tác điều phối của Messaging |
| [ChatMessage.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Domain/ChatMessage.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [Conversation.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Domain/Conversation.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |

### Notifications

| File | Trách nhiệm theo vị trí |
|---|---|
| [NotificationEndpoints.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Api/NotificationEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [BookingEventProjector.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Application/BookingEventProjector.cs) | Hợp đồng hoặc thao tác điều phối của Notifications |
| [ListAsync.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Application/ListAsync.cs) | Hợp đồng hoặc thao tác điều phối của Notifications |
| [MarkReadAsync.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Application/MarkReadAsync.cs) | Hợp đồng hoặc thao tác điều phối của Notifications |
| [NotificationHandlers.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Application/NotificationHandlers.cs) | Hợp đồng hoặc thao tác điều phối của Notifications |
| [NotificationItem.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Domain/NotificationItem.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [ReadStatus.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Domain/ReadStatus.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [BookingEventConsumer.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Notifications/Infrastructure/Messaging/BookingEventConsumer.cs) | Adapter kỹ thuật của module |

### Reminders

| File | Trách nhiệm theo vị trí |
|---|---|
| [IEmailSender.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Application/IEmailSender.cs) | Hợp đồng hoặc thao tác điều phối của Reminders |
| [ProcessDueReminders.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Application/ProcessDueReminders.cs) | Hợp đồng hoặc thao tác điều phối của Reminders |
| [ReminderDetails.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Application/ReminderDetails.cs) | Hợp đồng hoặc thao tác điều phối của Reminders |
| [ReminderSuppressedException.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Application/ReminderSuppressedException.cs) | Hợp đồng hoặc thao tác điều phối của Reminders |
| [DeliveryStatus.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Domain/DeliveryStatus.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [ReminderSchedule.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Domain/ReminderSchedule.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [SmtpEmailSender.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Email/SmtpEmailSender.cs) | Gửi thư qua SMTP |
| [CourseReminderRow.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Workers/CourseReminderRow.cs) | Tác vụ chạy nền theo vòng đời host |
| [CourseReminderSync.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Workers/CourseReminderSync.cs) | Tác vụ chạy nền theo vòng đời host |
| [ReminderWorker.cs](../../../src/Services/Notification/TutorMatching.Notification.Api/Reminders/Infrastructure/Workers/ReminderWorker.cs) | Tác vụ chạy nền theo vòng đời host |

## TutorMatching.Scheduling.Api

Điểm khởi động: [Program.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Program.cs).

### Bookings

| File | Trách nhiệm theo vị trí |
|---|---|
| [BookingEndpoints.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Api/BookingEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [BookingContracts.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/BookingContracts.cs) | Hợp đồng hoặc thao tác điều phối của Bookings |
| [BookingHandlers.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/BookingHandlers.cs) | Hợp đồng hoặc thao tác điều phối của Bookings |
| [CancelAsync.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/CancelAsync.cs) | Hợp đồng hoặc thao tác điều phối của Bookings |
| [ConfirmAsync.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ConfirmAsync.cs) | Hợp đồng hoặc thao tác điều phối của Bookings |
| [CreateHoldAsync.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/CreateHoldAsync.cs) | Hợp đồng hoặc thao tác điều phối của Bookings |
| [GetBooking.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/GetBooking.cs) | Hợp đồng hoặc thao tác điều phối của Bookings |
| [GetBookingReminder.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/GetBookingReminder.cs) | Hợp đồng hoặc thao tác điều phối của Bookings |
| [GetBookingStudentProfile.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/GetBookingStudentProfile.cs) | Hợp đồng hoặc thao tác điều phối của Bookings |
| [HoldToken.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/HoldToken.cs) | Hợp đồng hoặc thao tác điều phối của Bookings |
| [ListAsync.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ListAsync.cs) | Hợp đồng hoặc thao tác điều phối của Bookings |
| [BookingHold.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/Ports/BookingHold.cs) | Hợp đồng/kiểu dữ liệu Application dùng với dependency |
| [HoldCreationResult.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/Ports/HoldCreationResult.cs) | Hợp đồng/kiểu dữ liệu Application dùng với dependency |
| [IBookingHoldStore.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/Ports/IBookingHoldStore.cs) | Hợp đồng/kiểu dữ liệu Application dùng với dependency |
| [IStudentClient.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/Ports/IStudentClient.cs) | Hợp đồng/kiểu dữ liệu Application dùng với dependency |
| [ITutorClient.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/Ports/ITutorClient.cs) | Hợp đồng/kiểu dữ liệu Application dùng với dependency |
| [StudentResult.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/Ports/StudentResult.cs) | Hợp đồng/kiểu dữ liệu Application dùng với dependency |
| [TutorAvailabilityResult.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/Ports/TutorAvailabilityResult.cs) | Hợp đồng/kiểu dữ liệu Application dùng với dependency |
| [QueryBookedSlotsAsync.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/QueryBookedSlotsAsync.cs) | Hợp đồng hoặc thao tác điều phối của Bookings |
| [ReleaseHoldAsync.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Application/ReleaseHoldAsync.cs) | Hợp đồng hoặc thao tác điều phối của Bookings |
| [Booking.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Domain/Booking.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [BookingStatus.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Domain/BookingStatus.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [TimeSlot.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Domain/TimeSlot.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [StudentClient.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Http/StudentClient.cs) | Gọi HTTP tới service khác |
| [TutorClient.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Http/TutorClient.cs) | Gọi HTTP tới service khác |
| [OutboxMessage.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxMessage.cs) | Adapter kỹ thuật của module |
| [OutboxPublisher.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Messaging/OutboxPublisher.cs) | Adapter kỹ thuật của module |
| [RedisBookingHoldStore.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Bookings/Infrastructure/Redis/RedisBookingHoldStore.cs) | Hiện thực kho giữ chỗ Redis |

### Infrastructure

| File | Trách nhiệm theo vị trí |
|---|---|
| [SchedulingDbContext.cs](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/SchedulingDbContext.cs) | Ánh xạ và lưu dữ liệu trong database của service |

Lịch sử schema: [Migrations](../../../src/Services/Scheduling/TutorMatching.Scheduling.Api/Infrastructure/Persistence/Migrations).

## TutorMatching.Student.Api

Điểm khởi động: [Program.cs](../../../src/Services/Student/TutorMatching.Student.Api/Program.cs).

### BusyTimes

| File | Trách nhiệm theo vị trí |
|---|---|
| [BusyScheduleEndpoints.cs](../../../src/Services/Student/TutorMatching.Student.Api/BusyTimes/Api/BusyScheduleEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [BusyScheduleContracts.cs](../../../src/Services/Student/TutorMatching.Student.Api/BusyTimes/Application/BusyScheduleContracts.cs) | Hợp đồng hoặc thao tác điều phối của BusyTimes |
| [BusyScheduleHandlers.cs](../../../src/Services/Student/TutorMatching.Student.Api/BusyTimes/Application/BusyScheduleHandlers.cs) | Hợp đồng hoặc thao tác điều phối của BusyTimes |
| [CreateBusyTime.cs](../../../src/Services/Student/TutorMatching.Student.Api/BusyTimes/Application/CreateBusyTime.cs) | Hợp đồng hoặc thao tác điều phối của BusyTimes |
| [DeleteBusyTime.cs](../../../src/Services/Student/TutorMatching.Student.Api/BusyTimes/Application/DeleteBusyTime.cs) | Hợp đồng hoặc thao tác điều phối của BusyTimes |
| [ListBusyTimes.cs](../../../src/Services/Student/TutorMatching.Student.Api/BusyTimes/Application/ListBusyTimes.cs) | Hợp đồng hoặc thao tác điều phối của BusyTimes |
| [QueryBusySlots.cs](../../../src/Services/Student/TutorMatching.Student.Api/BusyTimes/Application/QueryBusySlots.cs) | Hợp đồng hoặc thao tác điều phối của BusyTimes |
| [UpdateBusyTime.cs](../../../src/Services/Student/TutorMatching.Student.Api/BusyTimes/Application/UpdateBusyTime.cs) | Hợp đồng hoặc thao tác điều phối của BusyTimes |
| [StudentBusyTime.cs](../../../src/Services/Student/TutorMatching.Student.Api/BusyTimes/Domain/StudentBusyTime.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |

### Infrastructure

| File | Trách nhiệm theo vị trí |
|---|---|
| [StudentDbContext.cs](../../../src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/StudentDbContext.cs) | Ánh xạ và lưu dữ liệu trong database của service |

Lịch sử schema: [Migrations](../../../src/Services/Student/TutorMatching.Student.Api/Infrastructure/Persistence/Migrations).

### Profiles

| File | Trách nhiệm theo vị trí |
|---|---|
| [StudentEndpoints.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Api/StudentEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [GetByUserIdAsync.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Application/GetByUserIdAsync.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [GetMeAsync.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Application/GetMeAsync.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [ListSavedTutors.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Application/ListSavedTutors.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [ReplaceInterestsAsync.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Application/ReplaceInterestsAsync.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [SaveTutor.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Application/SaveTutor.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [StudentContracts.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Application/StudentContracts.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [StudentHandlers.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Application/StudentHandlers.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [StudentProfileBootstrap.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Application/StudentProfileBootstrap.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [UnsaveTutor.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Application/UnsaveTutor.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [UpsertAsync.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Application/UpsertAsync.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [EducationLevel.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Domain/EducationLevel.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [SavedTutor.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Domain/SavedTutor.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [StudentProfile.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Domain/StudentProfile.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [StudentStatus.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Domain/StudentStatus.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [SubjectInterest.cs](../../../src/Services/Student/TutorMatching.Student.Api/Profiles/Domain/SubjectInterest.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |

## TutorMatching.Tutor.Api

Điểm khởi động: [Program.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Program.cs).

### Courses

| File | Trách nhiệm theo vị trí |
|---|---|
| [CourseEndpoints.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Api/CourseEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [CourseLifecycleEndpoints.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Api/CourseLifecycleEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [ChangeStatus.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/ChangeStatus.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [CourseContracts.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/CourseContracts.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [CourseHandlers.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/CourseHandlers.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [CourseLifecycleContracts.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/CourseLifecycleContracts.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [CourseSlotQuery.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/CourseSlotQuery.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [EnrollInCourse.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/EnrollInCourse.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [GetById.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/GetById.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [GetCourse.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/GetCourse.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [GetEnrollmentNotifications.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/GetEnrollmentNotifications.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [GetLifecycleNotifications.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/GetLifecycleNotifications.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [GetMine.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/GetMine.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [List.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/List.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [ListCourses.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/ListCourses.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [QueryCourseSlots.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/QueryCourseSlots.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [ReadEnrollmentNotice.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/ReadEnrollmentNotice.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [ReadLifecycleNotice.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/ReadLifecycleNotice.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [SaveCourse.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/SaveCourse.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [Withdraw.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Application/Withdraw.cs) | Hợp đồng hoặc thao tác điều phối của Courses |
| [Course.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Domain/Course.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [CourseEnrollment.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Domain/CourseEnrollment.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [CourseLifecycleNotice.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Domain/CourseLifecycleNotice.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [CourseSession.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Domain/CourseSession.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [EnrollmentNotice.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Courses/Domain/EnrollmentNotice.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |

### Infrastructure

| File | Trách nhiệm theo vị trí |
|---|---|
| [TutorDbContext.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/TutorDbContext.cs) | Ánh xạ và lưu dữ liệu trong database của service |

Lịch sử schema: [Migrations](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Infrastructure/Persistence/Migrations).

### Profiles

| File | Trách nhiệm theo vị trí |
|---|---|
| [TutorEndpoints.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Api/TutorEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [GetByIdAsync.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Application/GetByIdAsync.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [GetMe.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Application/GetMe.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [GetTutorContact.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Application/GetTutorContact.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [ReplaceAvailabilityAsync.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Application/ReplaceAvailabilityAsync.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [ReplaceSubjectsAsync.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Application/ReplaceSubjectsAsync.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [SearchAsync.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Application/SearchAsync.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [TutorContracts.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Application/TutorContracts.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [TutorHandlers.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Application/TutorHandlers.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [UpsertProfileAsync.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Application/UpsertProfileAsync.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [ValidateAvailabilityAsync.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Application/ValidateAvailabilityAsync.cs) | Hợp đồng hoặc thao tác điều phối của Profiles |
| [AvailabilityWindow.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Domain/AvailabilityWindow.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [ProficiencyLevel.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Domain/ProficiencyLevel.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [TutorProfile.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Domain/TutorProfile.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [TutorStatus.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Domain/TutorStatus.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |
| [TutorSubject.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Profiles/Domain/TutorSubject.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |

### Subjects

| File | Trách nhiệm theo vị trí |
|---|---|
| [SubjectEndpoints.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Subjects/Api/SubjectEndpoints.cs) | Nhận request, gắn quyền và chuyển kết quả HTTP |
| [ListSubjects.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Subjects/Application/ListSubjects.cs) | Hợp đồng hoặc thao tác điều phối của Subjects |
| [Subject.cs](../../../src/Services/Tutor/TutorMatching.Tutor.Api/Subjects/Domain/Subject.cs) | Mô hình, trạng thái hoặc quy tắc nghiệp vụ |

## Các phần dùng chung và frontend

- [BuildingBlocks](../../../src/BuildingBlocks/TutorMatching.BuildingBlocks): cơ chế dùng chung; `Application/ApplicationResult.cs` định nghĩa kết quả và `Hosting/ApplicationResultHttpAdapter.cs` đổi kết quả thành HTTP.
- [Frontend features](../../../src/Web/TutorMatching.Web/src/features): màn hình theo chức năng; cấu trúc frontend không đổi trong lần refactor backend.
- [API client frontend](../../../src/Web/TutorMatching.Web/src/api): request/response và quản lý phiên phía trình duyệt.
- [Tests](../../../tests): kiểm thử từng service và ranh giới cấu trúc.
- [Scripts](../../../scripts): chạy kiểm chứng, vận hành và đóng gói.

`bin`/`obj` là đầu ra build, không phải các module nghiệp vụ. `Properties` chứa cấu hình công cụ chạy cục bộ. `appsettings*.json` là cấu hình ứng dụng; vẫn cần thiết dù code được chia theo feature.
