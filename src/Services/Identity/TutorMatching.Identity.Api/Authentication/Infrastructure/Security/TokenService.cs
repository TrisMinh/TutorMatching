// Cấp access JWT có chữ ký và refresh token ngẫu nhiên; tạo hash refresh token để lưu DB.

using TutorMatching.Identity.Api.Accounts.Domain;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TutorMatching.BuildingBlocks.Security;

namespace TutorMatching.Identity.Api.Authentication.Infrastructure.Security;

public sealed class TokenService(JwtOptions options, TimeProvider timeProvider)
{
    // Tạo access JWT mang sub/role/session và refresh token ngẫu nhiên; hash refresh dùng để lưu phiên an toàn.
    public TokenPair Issue(UserAccount account, Guid? sessionId = null)
    {
        ArgumentNullException.ThrowIfNull(account);
        options.Validate();

        var now = timeProvider.GetUtcNow();
        var accessExpiry = now.AddMinutes(options.AccessTokenMinutes);
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey)), SecurityAlgorithms.HmacSha256);
        var family = sessionId ?? Guid.NewGuid();
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, account.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, account.Email),
            new Claim("role", account.Role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("sid", family.ToString()),
        };
        var jwt = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: accessExpiry.UtcDateTime,
            signingCredentials: credentials);

        var refreshToken = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(32));
        var refreshHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));

        return new TokenPair(
            new JwtSecurityTokenHandler().WriteToken(jwt),
            accessExpiry,
            refreshToken,
            refreshHash,
            now.AddDays(options.RefreshTokenDays), family);
    }

    // Băm refresh token để tra cứu/đối chiếu với database, không lưu refresh token thô.
    public static string HashRefreshToken(string rawToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rawToken);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));
    }
}
