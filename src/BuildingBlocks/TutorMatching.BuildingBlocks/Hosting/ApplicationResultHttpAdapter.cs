using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.BuildingBlocks.Hosting;

public static class ApplicationResultHttpAdapter
{
    public static CallerContext ToCallerContext(this HttpContext context) =>
        new(context.Request.Headers.Authorization.ToString(), context.Request.Headers["X-Correlation-ID"].ToString());

    public static IResult ToHttpResult(this ApplicationResult result)
    {
        object? value = result.Value is ApplicationProblem problem
            ? new ProblemDetails {Title = problem.Title, Status = problem.Status, Type = problem.Type}
            : result.Value;
        return result.Kind switch
        {
            "Ok" => Results.Ok(value),
            "Created" => Results.Created(result.Location!, value),
            "Accepted" => Results.Accepted(result.Location, value),
            "NoContent" => Results.NoContent(),
            "NotFound" => Results.NotFound(value),
            "BadRequest" => Results.BadRequest(value),
            "Conflict" => Results.Conflict(value),
            "Unauthorized" => Results.Unauthorized(),
            "Forbid" => Results.Forbid(),
            "StatusCode" => Results.StatusCode(result.Code!.Value),
            "Json" => Results.Json(value, statusCode: result.Code),
            "Problem" => Results.Problem(title: result.Title, type: result.Type, statusCode: result.Code),
            "ValidationProblem" => Results.ValidationProblem((IDictionary<string,string[]>)value!),
            _ => throw new InvalidOperationException($"Unknown application outcome {result.Kind}.")
        };
    }
}
