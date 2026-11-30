using TutorMatching.Gateway.Search.Domain;

using TutorMatching.Gateway;

namespace TutorMatching.Gateway.Tests;

public sealed class SlotComposerTests
{
    [Fact]
    public void ComposeUsesThirtyMinuteGridAndRemovesOverlappingBookings()
    {
        var tutorId = Guid.NewGuid();
        var from = new DateTimeOffset(2026, 11, 15, 0, 0, 0, TimeSpan.Zero);
        var windows = new[] { new AvailabilityWindowResponse(from.AddMinutes(15), from.AddHours(3)) };
        var booked = new[] { new BookedSlotResponseItem(tutorId, from.AddHours(1), from.AddHours(2)) };

        var result = SlotComposer.Compose(windows, booked, from, from.AddDays(1));

        Assert.Equal(
            [from.AddHours(2)],
            result.Select(slot => slot.StartAtUtc));
    }

    [Fact]
    public void ComposeClipsAvailabilityToRequestedUtcDay()
    {
        var from = new DateTimeOffset(2026, 11, 15, 0, 0, 0, TimeSpan.Zero);
        var windows = new[] { new AvailabilityWindowResponse(from.AddHours(-1), from.AddHours(1)) };

        var result = SlotComposer.Compose(windows, [], from, from.AddDays(1));

        Assert.Single(result);
        Assert.Equal(from, result[0].StartAtUtc);
    }
    [Fact]
    public void AdjacentLessonsAreAllowedButPartialOverlapIsNot()
    {
        var day = DateTimeOffset.Parse("2026-12-05T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);
        var slots = SlotComposer.Compose([new(day.AddHours(8), day.AddHours(12))],
            [new(Guid.Empty, day.AddHours(9), day.AddHours(10))], day, day.AddDays(1));
        Assert.Equal([day.AddHours(8), day.AddHours(10), day.AddHours(10.5), day.AddHours(11)], slots.Select(s => s.StartAtUtc));
    }

    [Fact]
    public void PersonalAndTutorConflictsAreMergedWithoutDuplicateSlots()
    {
        var day = DateTimeOffset.Parse("2026-12-05T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);
        var window = new AvailabilityWindowResponse(day.AddHours(8), day.AddHours(13));
        var slots = SlotComposer.Compose([window, window],
            [new(Guid.NewGuid(), day.AddHours(9), day.AddHours(10)),
             new(Guid.Empty, day.AddHours(9.5), day.AddHours(11)),
             new(Guid.Empty, day.AddHours(10), day.AddHours(10.5))], day, day.AddDays(1));
        Assert.Equal([day.AddHours(8), day.AddHours(11), day.AddHours(11.5), day.AddHours(12)], slots.Select(s => s.StartAtUtc));
    }

    [Fact]
    public void ClipsPastTimesAndNormalizesOffsetsBeforeRounding()
    {
        var day = DateTimeOffset.Parse("2026-12-05T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);
        var slots = SlotComposer.Compose([new(day.ToOffset(TimeSpan.FromHours(7)), day.AddHours(3))], [], day.AddMinutes(30).AddTicks(1), day.AddDays(1));
        Assert.Equal(day.AddHours(1), slots[0].StartAtUtc);
        Assert.All(slots, s => Assert.Equal(TimeSpan.Zero, s.StartAtUtc.Offset));
    }

    [Fact]
    public void SweepMatchesBruteForceForRandomOverlappingSchedules()
    {
        var random = new Random(19);
        var day = DateTimeOffset.Parse("2026-12-05T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);
        for (var trial = 0; trial < 100; trial++)
        {
            var busy = Enumerable.Range(0, 30).Select(_ => {
                var start = day.AddMinutes(random.Next(1440));
                return new BookedSlotResponseItem(Guid.Empty, start, start.AddMinutes(random.Next(1, 180)));
            }).ToArray();
            var actual = SlotComposer.Compose([new(day, day.AddDays(1))], busy, day, day.AddDays(1));
            var expected = Enumerable.Range(0, 47).Select(i => day.AddMinutes(i * 30))
                .Where(start => !busy.Any(b => start < b.EndAtUtc && b.StartAtUtc < start.AddHours(1)));
            Assert.Equal(expected, actual.Select(s => s.StartAtUtc));
        }
    }
}
