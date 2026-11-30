// Tài khoản đăng nhập: email, hash mật khẩu, vai trò, trạng thái và các thao tác đổi trạng thái.

using System.Net.Mail;

namespace TutorMatching.Identity.Api.Accounts.Domain;

public sealed class UserAccount
{
    private UserAccount()
    {
    }

    public Guid Id { get; private set; }
    public string DisplayName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string NormalizedEmail { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public AccountRole Role { get; private set; }
    public AccountStatus Status { get; private set; }
    public DateTimeOffset? LastLoginAtUtc { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public int Version { get; private set; }
    public bool CanAuthenticate => Status == AccountStatus.Active;

    // Tạo đối tượng tài khoản từ email và mật khẩu đã hash; luồng đăng ký public còn gọi RequireEmailVerification sau đó.
    public static UserAccount Register(
        string email,
        string passwordHash,
        AccountRole role,
        DateTimeOffset now)
    {
        var trimmedEmail = email?.Trim() ?? string.Empty;
        if (trimmedEmail.Length is 0 or > 320 || !IsValidEmail(trimmedEmail))
        {
            throw new ArgumentException("A valid email address is required.", nameof(email));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        return new UserAccount
        {
            Id = Guid.NewGuid(),
            Email = trimmedEmail,
            NormalizedEmail = trimmedEmail.ToUpperInvariant(),
            PasswordHash = passwordHash,
            Role = role,
            Status = AccountStatus.Active,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            Version = 1,
        };
    }

    // Chuẩn hóa và giới hạn độ dài tên hiển thị.
    public void SetDisplayName(string? displayName)
    {
        if (displayName?.Trim().Length > 100) throw new ArgumentException("Name must be at most 100 characters.", nameof(displayName));
        DisplayName = displayName?.Trim() ?? string.Empty;
    }

    // Chuyển tài khoản sang chờ xác minh và tăng version.
    public void RequireEmailVerification(DateTimeOffset now)
    {
        Status = AccountStatus.PendingVerification;
        UpdatedAtUtc = now;
        Version++;
    }

    // Chỉ kích hoạt tài khoản đang chờ xác minh.
    public void VerifyEmail(DateTimeOffset now)
    {
        if (Status != AccountStatus.PendingVerification)
            throw new InvalidOperationException("Account is not awaiting email verification.");
        Status = AccountStatus.Active;
        UpdatedAtUtc = now;
        Version++;
    }

    // Ghi lần đăng nhập thành công nếu tài khoản được phép xác thực.
    public void RecordLogin(DateTimeOffset now)
    {
        if (!CanAuthenticate)
        {
            throw new InvalidOperationException("Disabled accounts cannot authenticate.");
        }

        LastLoginAtUtc = now;
        UpdatedAtUtc = now;
        Version++;
    }

    // Thay hash mật khẩu; việc kiểm token reset và thu hồi phiên nằm ở Application.
    public void ChangePassword(string hash, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hash);
        PasswordHash = hash; UpdatedAtUtc = now; Version++;
    }

    // Vô hiệu hóa tài khoản và cập nhật thời gian/phiên bản.
    public void Disable(DateTimeOffset now)
    {
        Status = AccountStatus.Disabled;
        UpdatedAtUtc = now;
        Version++;
    }

    // Kiểm tra định dạng email trước khi tạo tài khoản.
    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);
            return string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase)
                && email.Contains('.', StringComparison.Ordinal);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
