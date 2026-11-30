// Tùy chọn riêng của tài khoản, gồm nhận thông báo, hiển thị hồ sơ và chính sách hủy.

namespace TutorMatching.Identity.Api.Accounts.Domain;

public sealed class AccountSettings
{
    public Guid UserId { get; set; }
    public bool EmailReminders { get; set; } = true;
    public bool InAppNotifications { get; set; } = true;
    public bool EnrollmentAlerts { get; set; } = true;
    public bool ProfileVisible { get; set; } = true;
    public int CancellationNoticeHours { get; set; } = 12;
    public int Version { get; set; }
}
