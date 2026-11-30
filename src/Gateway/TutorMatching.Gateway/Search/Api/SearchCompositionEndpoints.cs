using TutorMatching.Gateway.Search.Application;

namespace TutorMatching.Gateway.Search.Api;

public static class SearchCompositionEndpoints
{
    // Đăng ký nhóm endpoint SearchComposition: đường dẫn HTTP, dữ liệu đầu vào và yêu cầu quyền truy cập.
    // Endpoint chuyển việc xử lý cho Application và đổi kết quả thành HTTP response.
    public static IEndpointRouteBuilder MapAvailableTutorSearch(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/v1/search/available-tutors", async (
            Guid? subjectId,
            DateOnly date,
            string timezone,
            int page,
            int pageSize,
            Guid? tutorId,
            string? query,
            string? sort,
            HttpContext context,
            SearchCompositionService service,
            CancellationToken cancellationToken) =>
        {
            if (query?.Length > 200 || (sort is not null && sort is not ("name" or "earliest")))
                return Results.BadRequest(new { error = "Query must be at most 200 characters; sort must be name or earliest." });
            try
            {
                var result = await service.SearchAsync(
                    subjectId,
                    date,
                    timezone,
                    page,
                    pageSize,
                    context.Request.Headers.Authorization.ToString(),
                    cancellationToken, tutorId, query, sort);
                return Results.Ok(result);
            }
            catch (ArgumentOutOfRangeException)
            {
                return Results.BadRequest(new { error = "Date is outside the supported range." });
            }
            catch (TimeZoneNotFoundException)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["timezone"] = ["Timezone must be a valid IANA or system timezone identifier."],
                });
            }
            catch (InvalidTimeZoneException)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["timezone"] = ["Timezone data is invalid on this host."],
                });
            }
            catch (HttpRequestException)
            {
                return Results.Problem(
                    title: "A search dependency is unavailable.",
                    type: "https://tutormatching.local/problems/dependency-unavailable",
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }
        })
        .RequireAuthorization(policy => policy.RequireRole("Student"))
        .WithTags("Search");
        return endpoints;
    }
}
