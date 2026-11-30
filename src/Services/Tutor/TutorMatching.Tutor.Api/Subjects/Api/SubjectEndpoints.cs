using TutorMatching.Tutor.Api.Subjects.Application;
using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.Tutor.Api.Subjects.Api;

public static class SubjectEndpoints
{
    public static void MapSubjectEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/v1/subjects", async (
            TutorDbContext dbContext,
            CancellationToken cancellationToken) =>
            (await SubjectHandlers.ListSubjects(dbContext, cancellationToken)).ToHttpResult()).AllowAnonymous().WithTags("Subjects");
    }
}
