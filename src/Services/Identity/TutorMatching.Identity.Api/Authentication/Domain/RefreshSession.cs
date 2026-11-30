// Phiên refresh lưu hash token và family; hỗ trợ xoay token và thu hồi phiên.

namespace TutorMatching.Identity.Api.Authentication.Domain;

public sealed class RefreshSession
{
    private RefreshSession()
    {
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public Guid FamilyId { get; private set; }
    public DateTimeOffset ExpiresAtUtc { get; private set; }
    public DateTimeOffset? RevokedAtUtc { get; private set; }
    public Guid? ReplacedByTokenId { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    // Tạo phiên lưu hash token, thời hạn và family để theo dõi chuỗi refresh.
    public static RefreshSession Create(
        Guid userId,
        string tokenHash,
        DateTimeOffset createdAtUtc,
        DateTimeOffset expiresAtUtc,
        Guid? familyId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        if (expiresAtUtc <= createdAtUtc)
        {
            throw new ArgumentOutOfRangeException(nameof(expiresAtUtc), "Expiry must be after creation.");
        }

        return new RefreshSession
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = tokenHash,
            FamilyId = familyId ?? Guid.NewGuid(),
            CreatedAtUtc = createdAtUtc,
            ExpiresAtUtc = expiresAtUtc,
        };
    }

    // Phiên còn dùng được khi chưa bị thu hồi và chưa hết hạn.
    public bool IsActive(DateTimeOffset now) => RevokedAtUtc is null && ExpiresAtUtc > now;

    // Thu hồi phiên hiện tại và tạo phiên thay thế trong cùng family.
    public RefreshSession Rotate(string newTokenHash, DateTimeOffset now, DateTimeOffset newExpiry)
    {
        if (!IsActive(now))
        {
            throw new InvalidOperationException("Only an active refresh session can be rotated.");
        }

        var replacement = Create(UserId, newTokenHash, now, newExpiry, FamilyId);
        RevokedAtUtc = now;
        ReplacedByTokenId = replacement.Id;
        return replacement;
    }

    // Đánh dấu phiên đã thu hồi tại thời điểm chỉ định.
    public void Revoke(DateTimeOffset now)
    {
        RevokedAtUtc ??= now;
    }
}
