namespace TutorMatching.BuildingBlocks.Application;

/// <summary>Framework-independent outcome of a use case. HTTP mapping belongs to the API adapter.</summary>
public sealed record ApplicationResult(string Kind, object? Value = null, int? Code = null,
    string? Location = null, string? Title = null, string? Type = null)
{
    public static ApplicationResult Ok(object? value = null) => new("Ok", value);
    public static ApplicationResult Created(string uri, object? value = null) => new("Created", value, Location: uri);
    public static ApplicationResult Accepted(string? uri = null, object? value = null) => new("Accepted", value, Location: uri);
    public static ApplicationResult NoContent() => new("NoContent");
    public static ApplicationResult NotFound(object? value = null) => new("NotFound", value);
    public static ApplicationResult BadRequest(object? value = null) => new("BadRequest", value);
    public static ApplicationResult Conflict(object? value = null) => new("Conflict", value);
    public static ApplicationResult Unauthorized() => new("Unauthorized");
    public static ApplicationResult Forbid() => new("Forbid");
    public static ApplicationResult StatusCode(int statusCode) => new("StatusCode", Code: statusCode);
    public static ApplicationResult Json(object? data, int? statusCode = null) => new("Json", data, statusCode);
    public static ApplicationResult Problem(string? title = null, string? type = null, int? statusCode = null) => new("Problem", Code: statusCode, Title: title, Type: type);
    public static ApplicationResult ValidationProblem(IDictionary<string, string[]> errors) => new("ValidationProblem", errors);
}

public sealed record CallerContext(string Authorization, string? CorrelationId);

public sealed class ApplicationProblem
{
    public string? Title { get; init; }
    public int? Status { get; init; }
    public string? Type { get; init; }
}
