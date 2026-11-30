// Các trạng thái tài khoản, dùng để quyết định có được đăng nhập hay chưa.

namespace TutorMatching.Identity.Api.Accounts.Domain;

public enum AccountStatus
{
    Active,
    Disabled,
    PendingVerification,
}
