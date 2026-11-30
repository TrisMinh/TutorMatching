// Gói token trả từ bộ cấp token, gồm thời hạn và hash refresh phục vụ lưu phiên.

using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace TutorMatching.Identity.Api.Authentication.Infrastructure.Security;

public sealed record TokenPair(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    string RefreshToken,
    string RefreshTokenHash,
    DateTimeOffset RefreshTokenExpiresAtUtc,
    Guid SessionId);
