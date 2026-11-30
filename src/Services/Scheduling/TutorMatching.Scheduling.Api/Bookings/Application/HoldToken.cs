using System.Security.Cryptography;
using System.Text;

namespace TutorMatching.Scheduling.Api.Bookings.Application;

public static class HoldToken
{
    public static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
