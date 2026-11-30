namespace TutorMatching.Tutor.Api.Courses.Application;
public sealed record CourseStatusInput(string Status, string? Reason, int Version);
