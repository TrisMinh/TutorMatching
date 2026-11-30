// Tạo các suất học từ lịch rảnh rồi loại suất giao với khoảng bận; chỉ tính toán, không giữ chỗ.

namespace TutorMatching.Gateway.Search.Domain;

public static class SlotComposer
{
    // Gộp các khoảng bận rồi quét các suất học ứng viên để trả những suất một giờ không giao lịch.
    public static IReadOnlyList<AvailableSlot> Compose(
        IEnumerable<AvailabilityWindowResponse> windows,
        IEnumerable<BookedSlotResponseItem> bookedSlots,
        DateTimeOffset fromUtc,
        DateTimeOffset toUtc)
    {
        var busy = bookedSlots.Where(s => s.EndAtUtc > s.StartAtUtc)
            .OrderBy(s => s.StartAtUtc).ToArray();
        var merged = new List<AvailabilityWindowResponse>();
        foreach (var slot in busy)
        {
            if (merged.Count > 0 && slot.StartAtUtc <= merged[^1].EndAtUtc)
                merged[^1] = merged[^1] with { EndAtUtc = slot.EndAtUtc > merged[^1].EndAtUtc ? slot.EndAtUtc : merged[^1].EndAtUtc };
            else merged.Add(new(slot.StartAtUtc, slot.EndAtUtc));
        }
        var result = new List<AvailableSlot>();
        var index = 0;
        foreach (var start in windows.SelectMany(w => Starts(w, fromUtc, toUtc)).Distinct().Order())
        {
            while (index < merged.Count && merged[index].EndAtUtc <= start) index++;
            if (index == merged.Count || merged[index].StartAtUtc >= start.AddHours(1))
                result.Add(new(start, start.AddHours(1)));
        }
        return result;
    }

    // Sinh giờ bắt đầu cách nhau 30 phút, làm tròn lên mốc 00/30 và giữ toàn bộ buổi trong cửa sổ rảnh.
    private static IEnumerable<DateTimeOffset> Starts(
        AvailabilityWindowResponse window,
        DateTimeOffset fromUtc,
        DateTimeOffset toUtc)
    {
        var start = (window.StartAtUtc < fromUtc ? fromUtc : window.StartAtUtc).ToUniversalTime();
        var minuteRemainder = start.Minute % 30;
        if (minuteRemainder != 0 || start.Second != 0 || start.Ticks % TimeSpan.TicksPerSecond != 0)
        {
            start = new DateTimeOffset(start.Year, start.Month, start.Day, start.Hour, 0, 0, TimeSpan.Zero)
                .AddMinutes(start.Minute < 30 ? 30 : 60);
        }

        var limit = window.EndAtUtc < toUtc ? window.EndAtUtc : toUtc;
        while (start.AddHours(1) <= limit)
        {
            yield return start;
            start = start.AddMinutes(30);
        }
    }
}
