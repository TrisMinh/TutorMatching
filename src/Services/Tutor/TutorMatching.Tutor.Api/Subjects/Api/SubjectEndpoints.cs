using TutorMatching.Tutor.Api.Subjects.Application;
using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.Tutor.Api.Subjects.Api;

public static class SubjectEndpoints
{
    // Đăng ký nhóm endpoint Subject: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
    public static void MapSubjectEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/v1/subjects", async (
            TutorDbContext dbContext,
            CancellationToken cancellationToken) =>
            (await SubjectHandlers.ListSubjects(dbContext, cancellationToken)).ToHttpResult()).AllowAnonymous().WithTags("Subjects");
    }
}
