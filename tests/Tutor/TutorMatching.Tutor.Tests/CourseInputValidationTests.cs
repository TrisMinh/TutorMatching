using TutorMatching.Tutor.Api.Courses.Application;
namespace TutorMatching.Tutor.Tests;
public class CourseInputValidationTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;
    private static CourseInput Valid() => new("Math", "", "Math", "Learn", 10, [new(Now.AddDays(1), Now.AddDays(1).AddHours(1))]);
    [Fact] public void RejectsLongTitle() => Assert.NotNull(CourseHandlers.ValidateInput("course", Valid() with {Title=new string('a',200)}, Now));
    [Fact] public void RejectsNullSessions() => Assert.NotNull(CourseHandlers.ValidateInput("course", Valid() with {Sessions=null!}, Now));
    [Fact] public void RejectsNullSession() => Assert.NotNull(CourseHandlers.ValidateInput("course", Valid() with {Sessions=[null!]}, Now));
    [Fact] public void RejectsPastSession() => Assert.NotNull(CourseHandlers.ValidateInput("course", Valid() with {Sessions=[new(Now.AddHours(-2),Now.AddHours(-1))]}, Now));
    [Fact] public void AllowsAdjacentSessions() => Assert.Null(CourseHandlers.ValidateInput("course", Valid() with {Sessions=[new(Now.AddDays(1),Now.AddDays(1).AddHours(1)),new(Now.AddDays(1).AddHours(1),Now.AddDays(1).AddHours(2))]}, Now));
    [Fact] public void RejectsOverlappingSessions() => Assert.NotNull(CourseHandlers.ValidateInput("course", Valid() with {Sessions=[new(Now.AddDays(1),Now.AddDays(1).AddHours(2)),new(Now.AddDays(1).AddHours(1),Now.AddDays(1).AddHours(3))]}, Now));
}
