using TutorMatching.Scheduling.Api.Bookings.Application.Ports;
using TutorMatching.Scheduling.Api.Bookings.Infrastructure.Redis;
using TutorMatching.Tests;
using StackExchange.Redis;

namespace TutorMatching.Scheduling.Tests;

public sealed class RedisBookingHoldStoreIntegrationTests
{
    [IntegrationTheory("TEST_REDIS_CONNECTION")]
    [InlineData(-60, true, true)]
    [InlineData(-30, true, false)]
    [InlineData(0, true, false)]
    [InlineData(30, true, false)]
    [InlineData(60, true, true)]
    [InlineData(-60, false, true)]
    [InlineData(-30, false, false)]
    [InlineData(0, false, false)]
    [InlineData(30, false, false)]
    [InlineData(60, false, true)]
    public async Task HoldsBlockOnlyOverlappingBuckets(int offsetMinutes, bool sameTutor, bool expectedCreated)
    {
        var connectionString = IntegrationDependencies.Require("TEST_REDIS_CONNECTION");

        await using var connection = await ConnectionMultiplexer.ConnectAsync(connectionString);
        var store = new RedisBookingHoldStore(connection, TimeProvider.System);
        var student = Guid.NewGuid();
        var tutor = Guid.NewGuid();
        var subject = Guid.NewGuid();
        var start = new DateTimeOffset(DateTime.UtcNow.Date.AddDays(1), TimeSpan.Zero).AddHours(12);
        var first = await store.TryCreateAsync(student, Guid.NewGuid(), tutor, Guid.NewGuid(), subject, start, CancellationToken.None);
        Assert.True(first.Created);
        HoldCreationResult? second = null;
        try
        {
            second = await store.TryCreateAsync(sameTutor ? Guid.NewGuid() : student, Guid.NewGuid(),
                sameTutor ? tutor : Guid.NewGuid(), Guid.NewGuid(), subject, start.AddMinutes(offsetMinutes), CancellationToken.None);
            Assert.Equal(expectedCreated, second.Created);
            await store.ReleaseAsync(first.Hold!, CancellationToken.None);
            Assert.Null(await store.GetAsync(first.Hold!.HoldId, CancellationToken.None));
            if (second.Created)
            {
                // Releasing one adjacent hold must not remove the other owner's locks.
                Assert.NotNull(await store.GetAsync(second.Hold!.HoldId, CancellationToken.None));
                var collision = await store.TryCreateAsync(second.Hold.StudentId, second.Hold.StudentUserId,
                    second.Hold.TutorId, second.Hold.TutorUserId, subject, second.Hold.StartAtUtc, CancellationToken.None);
                if (collision.Created) await store.ReleaseAsync(collision.Hold!, CancellationToken.None);
                Assert.False(collision.Created);
            }
        }
        finally
        {
            await store.ReleaseAsync(first.Hold!, CancellationToken.None);
            if (second?.Hold is not null) await store.ReleaseAsync(second.Hold, CancellationToken.None);
        }
    }

    [IntegrationFact("TEST_REDIS_CONNECTION")]
    public async Task ConcurrentHoldForSameTutorAndSlotAllowsExactlyOneOwner()
    {
        var connectionString = IntegrationDependencies.Require("TEST_REDIS_CONNECTION");

        await using var connection = await ConnectionMultiplexer.ConnectAsync(connectionString);
        var store = new RedisBookingHoldStore(connection, TimeProvider.System);
        var tutorId = Guid.NewGuid();
        var tutorUserId = Guid.NewGuid();
        var subjectId = Guid.NewGuid();
        var start = DateTimeOffset.UtcNow.AddDays(1);
        start = new DateTimeOffset(start.Year, start.Month, start.Day, start.Hour, 0, 0, TimeSpan.Zero);

        var attempts = await Task.WhenAll(
            store.TryCreateAsync(Guid.NewGuid(), Guid.NewGuid(), tutorId, tutorUserId, subjectId, start, CancellationToken.None),
            store.TryCreateAsync(Guid.NewGuid(), Guid.NewGuid(), tutorId, tutorUserId, subjectId, start, CancellationToken.None));

        Assert.Single(attempts, result => result.Created);
        Assert.Single(attempts, result => !result.Created);

        var winner = attempts.Single(result => result.Created);
        Assert.NotNull(winner.Hold);
        Assert.NotNull(await store.GetAsync(winner.Hold.HoldId, CancellationToken.None));
        await store.ReleaseAsync(winner.Hold, CancellationToken.None);
    }
}

