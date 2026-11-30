using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.Student.Api.Domain;
using TutorMatching.Student.Api.Infrastructure;

namespace TutorMatching.Student.Api.Endpoints;

public static class BusyScheduleEndpoints
{
    public static IEndpointRouteBuilder MapBusySchedule(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/students/me").RequireAuthorization(p => p.RequireRole("Student"));
        group.MapGet("/busy-times", async (ClaimsPrincipal user, StudentDbContext db, CancellationToken ct) =>
            await db.BusyTimes.AsNoTracking().Where(b => b.UserId == UserId(user)).OrderBy(b => b.StartAtUtc).ToArrayAsync(ct));
        group.MapPost("/busy-times", async (BusyTimeInput input, ClaimsPrincipal user, StudentDbContext db, CancellationToken ct) =>
        {
            if (!Valid(input)) return Results.BadRequest(new { error = "Label (1–120 characters), valid UTC dates, a duration up to 7 days and 1–52 weekly occurrences are required." });
            if (await db.BusyTimes.CountAsync(b => b.UserId == UserId(user), ct) >= 200)
                return Results.BadRequest(new { error = "You can save up to 200 busy schedules. Remove old entries first." });
            var row = new StudentBusyTime { Id = Guid.NewGuid(), UserId = UserId(user) }; Apply(row, input);
            db.BusyTimes.Add(row); await db.SaveChangesAsync(ct);
            return Results.Created($"/api/v1/students/me/busy-times/{row.Id}", row);
        });
        group.MapPut("/busy-times/{id:guid}", async (Guid id, BusyTimeInput input, ClaimsPrincipal user, StudentDbContext db, CancellationToken ct) =>
        {
            if (!Valid(input)) return Results.BadRequest(new { error = "Provide a label, valid UTC dates and 1–52 weekly occurrences." });
            var row = await db.BusyTimes.SingleOrDefaultAsync(b => b.Id == id && b.UserId == UserId(user), ct);
            if (row is null) return Results.NotFound();
            Apply(row, input); await db.SaveChangesAsync(ct); return Results.Ok(row);
        });
        group.MapDelete("/busy-times/{id:guid}", async (Guid id, ClaimsPrincipal user, StudentDbContext db, CancellationToken ct) =>
        {
            var row = await db.BusyTimes.SingleOrDefaultAsync(b => b.Id == id && b.UserId == UserId(user), ct);
            if (row is null) return Results.NotFound();
            db.BusyTimes.Remove(row); await db.SaveChangesAsync(ct); return Results.NoContent();
        });
        group.MapGet("/busy-slots", async (DateTimeOffset fromUtc, DateTimeOffset toUtc, ClaimsPrincipal user, StudentDbContext db, CancellationToken ct) =>
        {
            if (toUtc <= fromUtc || toUtc - fromUtc > TimeSpan.FromDays(370))
                return Results.BadRequest(new { error = "A positive range up to 370 days is required." });
            var rows = await db.BusyTimes.AsNoTracking().Where(b => b.UserId == UserId(user) && b.StartAtUtc < toUtc).ToArrayAsync(ct);
            var slots = rows.SelectMany(b => Enumerable.Range(0, b.RepeatWeeks).Select(i => new {
                startAtUtc = b.StartAtUtc.AddDays(i * 7), endAtUtc = b.EndAtUtc.AddDays(i * 7)
            })).Where(s => s.startAtUtc < toUtc && fromUtc < s.endAtUtc).OrderBy(s => s.startAtUtc);
            return Results.Ok(slots);
        });
        return endpoints;
    }
    private static Guid UserId(ClaimsPrincipal user) => Guid.Parse(user.FindFirstValue("sub")!);
    private static bool Valid(BusyTimeInput input) => !string.IsNullOrWhiteSpace(input.Label) && input.Label.Trim().Length <= 120
        && input.StartAtUtc.Offset == TimeSpan.Zero && input.EndAtUtc.Offset == TimeSpan.Zero
        && input.StartAtUtc.Year is >= 2000 and <= 2098 && input.EndAtUtc.Year <= 2098
        && input.EndAtUtc > input.StartAtUtc && input.EndAtUtc - input.StartAtUtc <= TimeSpan.FromDays(7)
        && input.RepeatWeeks is >= 1 and <= 52;
    private static void Apply(StudentBusyTime row, BusyTimeInput input)
    { row.Label = input.Label.Trim(); row.StartAtUtc = input.StartAtUtc; row.EndAtUtc = input.EndAtUtc; row.RepeatWeeks = input.RepeatWeeks; }
}
public sealed record BusyTimeInput(string Label, DateTimeOffset StartAtUtc, DateTimeOffset EndAtUtc, int RepeatWeeks = 1);
