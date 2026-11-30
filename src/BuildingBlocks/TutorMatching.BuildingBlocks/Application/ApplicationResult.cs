namespace TutorMatching.BuildingBlocks.Application;

/// <summary>Framework-independent outcome of a use case. HTTP mapping belongs to the API adapter.</summary>
// Khuôn mẫu kết quả nghiệp vụ: Kind là loại kết quả, Value là dữ liệu đi kèm.
// Chưa phải HTTP response; ToHttpResult ở lớp Hosting sẽ thực hiện chuyển đổi.
public sealed record ApplicationResult(string Kind, object? Value = null, int? Code = null,
    string? Location = null, string? Title = null, string? Type = null)
{
    // Các hàm dưới đây tạo nhanh từng loại kết quả. Ví dụ Ok(account) đặt Kind = "Ok", Value = account.
    // Những hàm cùng nhóm chỉ khác loại kết quả và thông tin bổ sung; không tự gửi response.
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

// Gom header xác thực và mã theo dõi để truyền giữa các hàm mà không mang cả HttpContext.
// Kiểu dữ liệu này không tự kiểm tra token hay thực hiện lời gọi HTTP.
public sealed record CallerContext(string Authorization, string? CorrelationId);

// Dữ liệu mô tả lỗi: tiêu đề, mã trạng thái và định danh loại lỗi.
// Các thuộc tính init chỉ được gán khi khởi tạo đối tượng.
public sealed class ApplicationProblem
{
    public string? Title { get; init; }
    public int? Status { get; init; }
    public string? Type { get; init; }
}
