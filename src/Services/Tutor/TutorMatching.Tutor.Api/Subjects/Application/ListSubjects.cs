using TutorMatching.Tutor.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using TutorMatching.BuildingBlocks.Application;

namespace TutorMatching.Tutor.Api.Subjects.Application;
public static class SubjectHandlers
{
    // Đọc danh mục môn học để Web hiển thị và chọn môn.
    public static async Task<ApplicationResult> ListSubjects(TutorDbContext dbContext, CancellationToken cancellationToken)
    {
        return ApplicationResult.Ok(await dbContext.Subjects.AsNoTracking().Where(subject => subject.IsActive).OrderBy(subject => subject.Name).Select(subject => new { subject.Id, subject.Code, subject.Name }).ToListAsync(cancellationToken));
    }
}
