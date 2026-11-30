// Băm token giữ chỗ để kiểm chứng token mà không cần lưu giá trị bí mật thô.

using System.Security.Cryptography;
using System.Text;

namespace TutorMatching.Scheduling.Api.Bookings.Application;

public static class HoldToken
{
    public static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
