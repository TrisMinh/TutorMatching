// Hàm chung để lấy UserId, kiểm tra khoảng thời gian/số tuần lặp và áp dụng dữ liệu lịch bận.

using TutorMatching.Student.Api.BusyTimes.Domain;
using System.Security.Claims;

namespace TutorMatching.Student.Api.BusyTimes.Application;
public static partial class BusyScheduleHandlers
{
    private static Guid UserId(ClaimsPrincipal user) => Guid.Parse(user.FindFirstValue("sub")!);
    // Kiểm tra nhãn, khoảng UTC không quá 7 ngày và số tuần lặp trong giới hạn.
    private static bool Valid(BusyTimeInput input) => !string.IsNullOrWhiteSpace(input.Label) && input.Label.Trim().Length <= 120 && input.StartAtUtc.Offset == TimeSpan.Zero && input.EndAtUtc.Offset == TimeSpan.Zero && input.StartAtUtc.Year is >= 2000 and <= 2098 && input.EndAtUtc.Year <= 2098 && input.EndAtUtc > input.StartAtUtc && input.EndAtUtc - input.StartAtUtc <= TimeSpan.FromDays(7) && input.RepeatWeeks is >= 1 and <= 52;
    // Chuẩn hóa nhãn và chép dữ liệu lịch bận hợp lệ vào bản ghi cần lưu.
    private static void Apply(StudentBusyTime row, BusyTimeInput input)
    {
        row.Label = input.Label.Trim();
        row.StartAtUtc = input.StartAtUtc;
        row.EndAtUtc = input.EndAtUtc;
        row.RepeatWeeks = input.RepeatWeeks;
    }
}
