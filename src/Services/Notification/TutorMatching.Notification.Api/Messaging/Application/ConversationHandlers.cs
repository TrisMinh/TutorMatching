// Hàm chung lọc hội thoại theo thành viên, tính unread và tra tên người đối thoại.

using TutorMatching.Notification.Api.Infrastructure.Persistence;
using TutorMatching.Notification.Api.Messaging.Domain;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TutorMatching.BuildingBlocks.Security;

namespace TutorMatching.Notification.Api.Messaging.Application;
public static partial class ConversationHandlers
{
    private static Guid Uid(ClaimsPrincipal user) => Guid.Parse(user.FindFirstValue("sub")!);
    // Chỉ chọn hội thoại mà người gọi là học sinh hoặc gia sư tham gia.
    private static IQueryable<Conversation> Own(NotificationDbContext db, Guid uid) => db.Conversations.Where(c => c.StudentUserId == uid || c.TutorUserId == uid);
    // Tạo dữ liệu danh sách hội thoại gồm người đối thoại, tin gần nhất và số tin chưa đọc.
    private static IQueryable<ConversationRow> Rows(NotificationDbContext db, Guid uid) => Own(db, uid).Select(c => new ConversationRow { Id = c.Id, PeerName = c.StudentUserId == uid ? c.TutorName : c.StudentName, PeerRole = c.StudentUserId == uid ? "Tutor" : "Student", TutorId = c.TutorId, UpdatedAtUtc = c.UpdatedAtUtc, LastMessage = db.ChatMessages.Where(m => m.ConversationId == c.Id).OrderByDescending(m => m.Id).Select(m => m.Body).FirstOrDefault(), UnreadCount = db.ChatMessages.Count(m => m.ConversationId == c.Id && m.SenderUserId != uid && m.Id > (c.StudentUserId == uid ? c.StudentReadThrough : c.TutorReadThrough)) });
    // Bổ sung tên hiện tại từ hồ sơ các thành viên, tái sử dụng kết quả trong cùng lần xử lý.
    private static async Task ResolveNames(ConversationRow[] rows, Guid uid, NotificationDbContext db, IHttpClientFactory clients, IConfiguration configuration, CancellationToken ct)
    {
        if (rows.Length == 0)
            return;
        var ids = rows.Select(r => r.Id).ToArray();
        var members = await Own(db, uid).AsNoTracking().Where(c => ids.Contains(c.Id)).ToDictionaryAsync(c => c.Id, ct);
        var names = new Dictionary<(Guid, bool), string>();
        foreach (var row in rows)
        {
            var conversation = members[row.Id];
            var student = conversation.TutorUserId == uid;
            var key = (student ? conversation.StudentUserId : conversation.TutorId, student);
            if (!names.TryGetValue(key, out var name))
            {
                name = await ProfileName(key.Item1, student, clients, configuration, ct);
                names[key] = name;
            }

            row.PeerName = name;
        }
    }

    // Gọi API hồ sơ bằng token Service phù hợp và yêu cầu tên hiển thị hợp lệ.
    private static async Task<string> ProfileName(Guid id, bool student, IHttpClientFactory clients, IConfiguration configuration, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, student ? $"/internal/v1/students/by-user/{id}" : $"/internal/v1/tutors/{id}/contact");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AccountDirectoryClient.CreateToken(configuration, student ? "student.profile" : "identity.directory"));
        using var response = await clients.CreateClient(student ? "student-profiles" : "tutor-reminders").SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        try
        {
            var profile = await response.Content.ReadFromJsonAsync<ProfileDisplayName>(ct);
            if (string.IsNullOrWhiteSpace(profile?.DisplayName))
                throw new HttpRequestException("Profile name is unavailable.");
            return profile.DisplayName;
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new HttpRequestException("Profile response is invalid.", ex);
        }
    }

    private sealed record ProfileDisplayName(string DisplayName);
    // Đổi tin nhắn lưu trong DB thành dữ liệu trả về, đánh dấu isMine theo người gọi.
    private static MessageRow Dto(ChatMessage m, Guid uid) => new(m.Id, m.ConversationId, m.ClientMessageId, m.Body, m.CreatedAtUtc, m.SenderUserId == uid);
}
