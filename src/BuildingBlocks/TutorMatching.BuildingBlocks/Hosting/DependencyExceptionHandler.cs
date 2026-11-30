using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace TutorMatching.BuildingBlocks.Hosting;

public sealed class DependencyExceptionHandler : IExceptionHandler
{
    // Chuyển lỗi gọi HTTP hoặc timeout phù hợp thành 503 và gợi ý thử lại sau 2 giây.
    // Không tự retry; bỏ qua trường hợp client đã hủy request và các loại ngoại lệ khác.
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (httpContext.RequestAborted.IsCancellationRequested || exception is not (HttpRequestException or TaskCanceledException)) return false;
        httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        httpContext.Response.Headers.RetryAfter = "2";
        await Results.Problem(statusCode: 503, title: "A required service is temporarily unavailable. Please try again shortly.")
            .ExecuteAsync(httpContext);
        return true;
    }
}

