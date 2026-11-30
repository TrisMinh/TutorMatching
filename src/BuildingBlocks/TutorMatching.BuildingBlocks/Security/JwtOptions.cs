using System.Text;

namespace TutorMatching.BuildingBlocks.Security;

// Cấu hình dùng chung cho việc cấp/kiểm tra JWT: issuer, audience, khóa ký và thời hạn token.
public sealed record JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string SigningKey { get; init; } = string.Empty;
    public int AccessTokenMinutes { get; init; } = 15;
    public int RefreshTokenDays { get; init; } = 7;
    public int ClockSkewSeconds { get; init; } = 30;

    // Chặn cấu hình JWT thiếu issuer/audience, khóa dưới 32 byte hoặc thời hạn không hợp lệ.
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Issuer))
        {
            throw new InvalidOperationException("JWT issuer is required.");
        }

        if (string.IsNullOrWhiteSpace(Audience))
        {
            throw new InvalidOperationException("JWT audience is required.");
        }

        if (Encoding.UTF8.GetByteCount(SigningKey) < 32)
        {
            throw new InvalidOperationException("JWT signing key must be at least 32 bytes.");
        }

        if (AccessTokenMinutes <= 0 || RefreshTokenDays <= 0 || ClockSkewSeconds < 0)
        {
            throw new InvalidOperationException("JWT lifetimes must be positive and clock skew cannot be negative.");
        }
    }
}

