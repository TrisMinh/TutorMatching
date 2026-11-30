using TutorMatching.Student.Api.Infrastructure.Persistence;
using TutorMatching.Student.Api.Profiles.Domain;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Student.Api.Profiles.Application;
public static partial class StudentHandlers
{
    // Lưu một gia sư vào danh sách yêu thích của học sinh hiện tại.
    public static async Task<ApplicationResult> SaveTutor(Guid tutorId, ClaimsPrincipal user, StudentDbContext db, StudentProfileBootstrap bootstrap, IHttpClientFactory clients, IConfiguration config, CancellationToken ct)
    {
        var uid = GetUserId(user);
        var profile = await bootstrap.EnsureAsync(uid, ct);
        if (profile is null)
            return ApplicationResult.Problem(statusCode: 422, title: "Your student account could not be loaded.");
        if (await db.SavedTutors.AnyAsync(s => s.StudentId == profile.Id && s.TutorId == tutorId, ct))
            return ApplicationResult.NoContent();
        using var response = await clients.CreateClient().GetAsync((config["Services:Tutor"] ?? "http://tutor-service:8080") + "/api/v1/tutors/" + tutorId, ct);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return ApplicationResult.NotFound();
        if (!response.IsSuccessStatusCode)
            return ApplicationResult.Problem(statusCode: 503, title: "Unable to check this tutor.");
        db.SavedTutors.Add(new SavedTutor { StudentId = profile.Id, TutorId = tutorId, CreatedAtUtc = DateTimeOffset.UtcNow });
        await db.SaveChangesAsync(ct);
        return ApplicationResult.NoContent();
    }
}
