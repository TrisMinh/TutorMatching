// Lấy UserId từ claim sub của token để các thao tác hồ sơ dùng đúng tài khoản gia sư.

using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;

namespace TutorMatching.Tutor.Api.Profiles.Application;
public static partial class TutorHandlers
{
    private static Guid GetUserId(ClaimsPrincipal principal) => Guid.TryParse(principal.FindFirstValue("sub"), out var userId) ? userId : throw new InvalidOperationException("Authenticated token does not contain a valid subject.");
}
