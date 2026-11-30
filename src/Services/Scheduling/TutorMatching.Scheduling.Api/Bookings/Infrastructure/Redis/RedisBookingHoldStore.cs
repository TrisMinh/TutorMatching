// Lưu hold 5 phút trong Redis; Lua kiểm tra/tạo khóa cho cả gia sư và học sinh trong một thao tác.

using TutorMatching.Scheduling.Api.Bookings.Application.Ports;
using TutorMatching.Scheduling.Api.Bookings.Application;
using System.Security.Cryptography;
using System.Text.Json;
using StackExchange.Redis;

namespace TutorMatching.Scheduling.Api.Bookings.Infrastructure.Redis;

public sealed class RedisBookingHoldStore(
    IConnectionMultiplexer connection,
    TimeProvider timeProvider) : IBookingHoldStore
{
    private const int HoldSeconds = 300;
    private const string CreateScript =
        "for i=1,#KEYS-1 do if redis.call('exists',KEYS[i])==1 then return 0 end end "
        + "for i=1,#KEYS-1 do redis.call('set',KEYS[i],ARGV[1],'PX',ARGV[3]) end "
        + "redis.call('set',KEYS[#KEYS],ARGV[2],'PX',ARGV[3]); return 1";
    private const string ReleaseScript =
        "for i=1,#KEYS-1 do if redis.call('get',KEYS[i])==ARGV[1] then redis.call('del',KEYS[i]) end end "
        + "redis.call('del',KEYS[#KEYS]); return 1";

    // Tạo token giữ chỗ và chạy Lua để kiểm tra/đặt đồng thời các khóa, tất cả có TTL 5 phút.
    public async Task<HoldCreationResult> TryCreateAsync(
        Guid studentId,
        Guid studentUserId,
        Guid tutorId,
        Guid tutorUserId,
        Guid subjectId,
        DateTimeOffset startAtUtc,
        CancellationToken cancellationToken, int cancellationNoticeHours = 12)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var database = connection.GetDatabase();
        var holdId = Guid.NewGuid();
        var token = Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var tokenHash = HashToken(token);
        var expiry = timeProvider.GetUtcNow().AddSeconds(HoldSeconds);
        var lockKeys = BuildLockKeys(tutorId, studentId, startAtUtc);
        var hold = new BookingHold(
            holdId,
            studentId,
            studentUserId,
            tutorId,
            tutorUserId,
            subjectId,
            startAtUtc,
            startAtUtc.AddHours(1),
            tokenHash,
            expiry,
            lockKeys, cancellationNoticeHours);
        var keys = lockKeys.Select(key => (RedisKey)key).Append((RedisKey)MetadataKey(holdId)).ToArray();
        var result = (long)await database.ScriptEvaluateAsync(
            CreateScript,
            keys,
            [(RedisValue)holdId.ToString(), JsonSerializer.Serialize(hold), HoldSeconds * 1000]);
        return result == 1 ? new HoldCreationResult(true, hold, token) : new HoldCreationResult(false, null, null);
    }

    // Đọc metadata hold; trả null nếu chưa có hoặc đã hết TTL.
    public async Task<BookingHold?> GetAsync(Guid holdId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var value = await connection.GetDatabase().StringGetAsync(MetadataKey(holdId));
        return value.IsNullOrEmpty ? null : JsonSerializer.Deserialize<BookingHold>((string)value!);
    }

    // Dùng Lua giải phóng các khóa còn thuộc hold này và xóa metadata.
    public async Task ReleaseAsync(BookingHold hold, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var keys = hold.LockKeys.Select(key => (RedisKey)key).Append((RedisKey)MetadataKey(hold.HoldId)).ToArray();
        await connection.GetDatabase().ScriptEvaluateAsync(ReleaseScript, keys, [(RedisValue)hold.HoldId.ToString()]);
    }

    public static string HashToken(string token) =>
        HoldToken.Hash(token);

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static string MetadataKey(Guid holdId) => $"booking:hold:{holdId:N}";

    // Chia buổi một giờ thành hai mốc 30 phút, tạo khóa cho cả Tutor và Student để phát hiện chồng giờ.
    private static string[] BuildLockKeys(Guid tutorId, Guid studentId, DateTimeOffset start)
    {
        // A one-hour slot occupies two half-hour buckets: [start, end).
        // Including the preceding bucket incorrectly blocks adjacent lessons.
        var starts = new[] { start, start.AddMinutes(30) };
        return starts.Select(value => $"booking:lock:tutor:{tutorId:N}:{value.ToUnixTimeSeconds()}")
            .Concat(starts.Select(value => $"booking:lock:student:{studentId:N}:{value.ToUnixTimeSeconds()}"))
            .ToArray();
    }
}
