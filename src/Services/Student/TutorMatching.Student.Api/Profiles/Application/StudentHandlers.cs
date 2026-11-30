// Lấy UserId từ claim sub của token để các thao tác hồ sơ dùng đúng tài khoản đang đăng nhập.

using System.Security.Claims;

namespace TutorMatching.Student.Api.Profiles.Application;
public static partial class StudentHandlers
{
    private static Guid GetUserId(ClaimsPrincipal principal) => Guid.TryParse(principal.FindFirstValue("sub"), out var userId) ? userId : throw new InvalidOperationException("Authenticated token does not contain a valid subject.");
}
