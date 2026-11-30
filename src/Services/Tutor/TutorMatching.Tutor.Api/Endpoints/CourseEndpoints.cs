using TutorMatching.BuildingBlocks.Scheduling;
using TutorMatching.BuildingBlocks.Security;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TutorMatching.Tutor.Api.Domain;
using TutorMatching.Tutor.Api.Infrastructure;

namespace TutorMatching.Tutor.Api.Endpoints;
public static class CourseEndpoints
{
    public static void MapCourseEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapCourseLifecycle();
        var reminderGroup = endpoints.MapGroup("/internal/v1/course-reminders").RequireAuthorization(p=>p.RequireRole("Service").RequireClaim("scope","reminders.read"));
        reminderGroup.MapGet("/",async(DateTimeOffset from,DateTimeOffset to,TutorDbContext db,CancellationToken ct)=>{
            if(to<=from||to-from>TimeSpan.FromHours(2))return Results.BadRequest();
            var rows=await db.CourseSessions.AsNoTracking().Where(s=>s.StartAtUtc>from&&s.StartAtUtc<=to&&db.Courses.Any(c=>c.Id==s.CourseId&&c.Status!="Cancelled")).OrderBy(s=>s.StartAtUtc).Take(1000)
                .Select(s=>new{s.Id,s.CourseId,s.StartAtUtc}).ToListAsync(ct);
            var ids=rows.Select(s=>s.CourseId).Distinct().ToArray();
            var recipients=await db.CourseEnrollments.Where(e=>ids.Contains(e.CourseId)&&e.WithdrawnAtUtc==null).Select(e=>new{e.CourseId,UserId=e.StudentUserId}).ToListAsync(ct);
            var teachers=await db.Courses.Where(c=>ids.Contains(c.Id)).Select(c=>new{CourseId=c.Id,UserId=db.TutorProfiles.Where(t=>t.Id==c.TutorId).Select(t=>t.UserId).Single()}).ToListAsync(ct);
            return Results.Ok(rows.SelectMany(s=>recipients.Concat(teachers).Where(r=>r.CourseId==s.CourseId).Select(r=>new{SessionId=s.Id,r.UserId,s.StartAtUtc})));
        });
        reminderGroup.MapGet("/{id:guid}",async(Guid id,Guid recipient,TutorDbContext db,CancellationToken ct)=>{
            var session=await db.CourseSessions.Where(s=>s.Id==id).Select(s=>new{s.CourseId,s.StartAtUtc,s.EndAtUtc,
                Title=db.Courses.Where(c=>c.Id==s.CourseId).Select(c=>c.Title).Single(),
                Teacher=db.Courses.Any(c=>c.Id==s.CourseId&&c.Status!="Cancelled"&&db.TutorProfiles.Any(t=>t.Id==c.TutorId&&t.UserId==recipient)),
                Enrolled=db.CourseEnrollments.Any(e=>e.CourseId==s.CourseId&&e.StudentUserId==recipient&&e.WithdrawnAtUtc==null&&db.Courses.Any(c=>c.Id==s.CourseId&&c.Status!="Cancelled"))}).SingleOrDefaultAsync(ct);
            return session is null?Results.NotFound():Results.Ok(new{session.Title,session.StartAtUtc,session.EndAtUtc,active=session.Teacher||session.Enrolled,session.CourseId});
        });
        var group = endpoints.MapGroup("/api/v1/courses").WithTags("Courses");
        group.MapGet("/enrollment-notifications",async(ClaimsPrincipal user,TutorDbContext db,AccountDirectoryClient directory,CancellationToken ct)=>{
            var uid=Guid.Parse(user.FindFirstValue("sub")!);
            var settings=await directory.GetAsync(uid,ct);
            if(settings is null||!settings.Settings.InAppNotifications||!settings.Settings.EnrollmentAlerts)return Results.Ok(Array.Empty<object>());
            return Results.Ok(await db.EnrollmentNotices.AsNoTracking().Where(n=>n.TutorUserId==uid).OrderByDescending(n=>n.CreatedAtUtc).Take(100).Select(n=>new {
                Id="enrollment:"+n.Id,Type="CourseEnrolled",Title="New student enrolled",n.CourseId,n.StudentName,
                ActorName=n.StudentName,n.AvatarUrl,
                ClassName=db.Courses.Where(c=>c.Id==n.CourseId).Select(c=>c.Title).First(),
                StartAtUtc=db.CourseSessions.Where(s=>s.CourseId==n.CourseId).OrderBy(s=>s.StartAtUtc).Select(s=>(DateTimeOffset?)s.StartAtUtc).FirstOrDefault(),
                Body=n.StudentName+" enrolled in "+db.Courses.Where(c=>c.Id==n.CourseId).Select(c=>c.Title).First()+".",
                Status=n.ReadAtUtc==null?"Unread":"Read",n.CreatedAtUtc,n.ReadAtUtc
            }).ToListAsync(ct));
        }).RequireAuthorization(p=>p.RequireRole("Tutor"));
        group.MapPut("/enrollment-notifications/{noticeId:guid}/read",async(Guid noticeId,ClaimsPrincipal user,TutorDbContext db,CancellationToken ct)=>{
            var uid=Guid.Parse(user.FindFirstValue("sub")!);
            var notice=await db.EnrollmentNotices.SingleOrDefaultAsync(n=>n.Id==noticeId&&n.TutorUserId==uid,ct);
            if(notice is null)return Results.NotFound();
            if(notice.ReadAtUtc is null){notice.ReadAtUtc=DateTimeOffset.UtcNow;await db.SaveChangesAsync(ct);}
            return Results.NoContent();
        }).RequireAuthorization(p=>p.RequireRole("Tutor"));
        group.MapGet("/mine", async (ClaimsPrincipal user,TutorDbContext db,CancellationToken ct) => {
            var uid=Guid.Parse(user.FindFirstValue("sub")!);
            var courses=db.Courses.AsNoTracking().Where(c=>user.IsInRole("Tutor")
                ? db.TutorProfiles.Any(t=>t.Id==c.TutorId&&t.UserId==uid)
                : c.Enrollments.Any(e=>e.StudentUserId==uid&&e.WithdrawnAtUtc==null));
            return Results.Ok(await courses.Select(c=>new {
                c.Id,c.Title,c.TutorId,c.Image,c.Category,c.Description,c.Capacity,c.Status,c.Version,c.CancellationReason,c.CancelledAtUtc,
                Instructor=db.TutorProfiles.Where(t=>t.Id==c.TutorId).Select(t=>t.DisplayName).First(),
                Enrolled=c.Enrollments.Count(e=>e.WithdrawnAtUtc==null),IsEnrolled=c.Enrollments.Any(e=>e.StudentUserId==uid&&e.WithdrawnAtUtc==null),
                Sessions=c.Sessions.OrderBy(s=>s.StartAtUtc).Select(s=>new{s.Id,s.StartAtUtc,s.EndAtUtc})
            }).ToListAsync(ct));
        }).RequireAuthorization(p=>p.RequireRole("Student","Tutor"));
        group.MapGet("/", async (TutorDbContext db, AccountDirectoryClient directory, CancellationToken ct) =>
        {
            var hidden = await directory.HiddenTutorsAsync(ct);
            var now = DateTimeOffset.UtcNow;
            return Results.Ok(await db.Courses.AsNoTracking()
                .Where(c => c.Status != "Cancelled" && c.Sessions.Any(s => s.EndAtUtc > now)
                    && db.TutorProfiles.Any(t => t.Id == c.TutorId && !hidden.Contains(t.UserId)))
                .Select(c => new {
                    c.Id,c.Title,c.TutorId,c.Image,c.Category,c.Description,c.Capacity,c.Status,c.Version,c.CancellationReason,c.CancelledAtUtc,
                    Instructor=db.TutorProfiles.Where(t=>t.Id==c.TutorId).Select(t=>t.DisplayName).First(),
                    Enrolled=c.Enrollments.Count(e=>e.WithdrawnAtUtc==null),
                    Sessions=c.Sessions.OrderBy(s=>s.StartAtUtc).Select(s=>new{s.Id,s.StartAtUtc,s.EndAtUtc})
                }).ToListAsync(ct));
        }).AllowAnonymous();
        group.MapGet("/{id}", async (string id,TutorDbContext db,CancellationToken ct) => {
            var course=await db.Courses.AsNoTracking().Include(c=>c.Sessions).Include(c=>c.Enrollments).SingleOrDefaultAsync(c=>c.Id==id,ct);
            if(course is null) return Results.NotFound();
            var instructor=await db.TutorProfiles.Where(t=>t.Id==course.TutorId).Select(t=>t.DisplayName).SingleAsync(ct);
            return Results.Ok(new {course.Id,course.Title,course.TutorId,course.Image,course.Category,course.Description,course.Capacity,course.Status,course.Version,course.CancellationReason,course.CancelledAtUtc,Instructor=instructor,Enrolled=course.Enrollments.Count(e=>e.WithdrawnAtUtc==null),course.Sessions});
        }).AllowAnonymous();
        group.MapPut("/{id}", async (string id,CourseInput input,ClaimsPrincipal user,TutorDbContext db,HttpContext context,IHttpClientFactory clients,CancellationToken ct) => {
            var validationError=ValidateInput(id,input,DateTimeOffset.UtcNow);
            if(validationError is not null)return Results.BadRequest(new{error=validationError});
            await using var transaction=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable,ct);
            var uid=Guid.Parse(user.FindFirstValue("sub")!);
            var tutor=await db.TutorProfiles.SingleOrDefaultAsync(t=>t.UserId==uid,ct);
            if(tutor is null) return Results.NotFound();
            var ordered=input.Sessions.OrderBy(s=>s.StartAtUtc).ToArray();
            if(ordered.Skip(1).Where((s,i)=>s.StartAtUtc<ordered[i].EndAtUtc).Any()) return Results.BadRequest(new{error="Sessions overlap."});
            var course=await db.Courses.Include(c=>c.Sessions).Include(c=>c.Enrollments).SingleOrDefaultAsync(c=>c.Id==id,ct);
            if(course is not null && course.TutorId!=tutor.Id) return Results.Forbid();
            if(course is not null && input.Version!=course.Version)return Results.Conflict(new{error="This course changed. Reload it before saving your edits."});
            if(course is not null && course.Status=="Cancelled")return Results.Conflict(new{error="A cancelled course cannot be edited."});
            if(course is not null && course.Sessions.Any(s=>s.StartAtUtc<=DateTimeOffset.UtcNow))return Results.Conflict(new{error="A started course cannot be edited."});
            if(course is not null && course.Enrollments.Count(e=>e.WithdrawnAtUtc==null)>input.Capacity) return Results.Conflict();
            var teacherSessions=await db.CourseSessions.Where(s=>s.CourseId!=id&&db.Courses.Any(c=>c.Id==s.CourseId&&c.TutorId==tutor.Id&&c.Status!="Cancelled")).ToListAsync(ct);
            if(ordered.Any(s=>teacherSessions.Any(o=>s.StartAtUtc<o.EndAtUtc&&o.StartAtUtc<s.EndAtUtc)))return Results.Conflict(new{error="Instructor already teaches at this time."});
            if(course is not null&&course.Enrollments.Any(e=>e.WithdrawnAtUtc==null)&&!course.Sessions.OrderBy(s=>s.StartAtUtc).Select(s=>(s.StartAtUtc,s.EndAtUtc)).SequenceEqual(ordered.Select(s=>(s.StartAtUtc,s.EndAtUtc))))return Results.Conflict(new{error="An enrolled course cannot be rescheduled without resolving existing enrollments."});
            if(await ConflictsWithBookings(ordered,context,clients,ct))return Results.Conflict(new{error="Session overlaps a confirmed booking."});
            var isNew=course is null;
            if(course is null) {course=new Course{Id=id,TutorId=tutor.Id};db.Courses.Add(course);}
            course.Title=input.Title.Trim();course.Image=input.Image;course.Description=input.Description;course.Category=input.Category;course.Capacity=input.Capacity;course.Version=isNew?1:course.Version+1;
            if(!course.Sessions.OrderBy(s=>s.StartAtUtc).Select(s=>(s.StartAtUtc,s.EndAtUtc)).SequenceEqual(ordered.Select(s=>(s.StartAtUtc,s.EndAtUtc)))){
                db.CourseSessions.RemoveRange(course.Sessions);
                course.Sessions=ordered.Select(s=>new CourseSession{Id=Guid.NewGuid(),CourseId=id,StartAtUtc=s.StartAtUtc,EndAtUtc=s.EndAtUtc}).ToList();
                db.CourseSessions.AddRange(course.Sessions);
            }
            await db.SaveChangesAsync(ct);await transaction.CommitAsync(ct);return Results.Ok(new{course.Id});
        }).RequireAuthorization(p=>p.RequireRole("Tutor"));
        group.MapPost("/{id}/enrollments", async(string id,ClaimsPrincipal user,TutorDbContext db,HttpContext context,IHttpClientFactory clients,StudentBusyClient busyClient,CancellationToken ct)=>{
            var uid=Guid.Parse(user.FindFirstValue("sub")!);
            await using var transaction=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable,ct);
            var course=await db.Courses.Include(c=>c.Enrollments).SingleOrDefaultAsync(c=>c.Id==id,ct);
            if(course is null)return Results.NotFound();
            if(course.Status=="Cancelled")return Results.Conflict(new{error="This course has been cancelled."});
            if(course.Enrollments.Any(e=>e.StudentUserId==uid&&e.WithdrawnAtUtc==null))return Results.Ok(new{enrolled=true});
            if(course.Status!="Open")return Results.Conflict(new{error="Registration is closed."});
            if(course.Enrollments.Count(e=>e.WithdrawnAtUtc==null)>=course.Capacity)return Results.Conflict(new{error="Course is full."});
            var sessions=await db.CourseSessions.Where(s=>s.CourseId==id).ToListAsync(ct);
            if(sessions.Count==0||sessions.Any(s=>s.StartAtUtc<=DateTimeOffset.UtcNow))return Results.Conflict(new{error="Registration is closed because the course has already started."});
            try {
                var busy=await busyClient.GetSlotsAsync(sessions.Min(s=>s.StartAtUtc),sessions.Max(s=>s.EndAtUtc),context.Request.Headers.Authorization.ToString(),ct);
                if(sessions.Any(s=>busy.Any(b=>s.StartAtUtc<b.EndAtUtc&&b.StartAtUtc<s.EndAtUtc)))return Results.Conflict(new{error="A session overlaps your personal busy time."});
            }catch(HttpRequestException){return Results.Json(new{error="Your schedule could not be checked. Please try again."},statusCode:503);}
            catch(OperationCanceledException) when(!ct.IsCancellationRequested){return Results.Json(new{error="Your schedule could not be checked. Please try again."},statusCode:503);}
            var otherSessions=await db.CourseSessions.Where(s=>db.CourseEnrollments.Any(e=>e.CourseId==s.CourseId&&e.StudentUserId==uid&&e.WithdrawnAtUtc==null&&db.Courses.Any(c=>c.Id==s.CourseId&&c.Status!="Cancelled"))).ToListAsync(ct);
            if(sessions.Any(s=>otherSessions.Any(o=>s.StartAtUtc<o.EndAtUtc&&o.StartAtUtc<s.EndAtUtc)))return Results.Conflict(new{error="A session overlaps an enrolled course."});
            if(await ConflictsWithBookings(sessions.Select(s=>new CourseSessionInput(s.StartAtUtc,s.EndAtUtc)),context,clients,ct))return Results.Conflict(new{error="A session overlaps a confirmed booking."});
            var enrollment=course.Enrollments.SingleOrDefault(e=>e.StudentUserId==uid);
            if(enrollment is null)course.Enrollments.Add(new CourseEnrollment{CourseId=id,StudentUserId=uid,EnrolledAtUtc=DateTimeOffset.UtcNow});
            else {enrollment.WithdrawnAtUtc=null;enrollment.EnrolledAtUtc=DateTimeOffset.UtcNow;}
            course.Version++;
            var tutorUid=await db.TutorProfiles.Where(t=>t.Id==course.TutorId).Select(t=>t.UserId).SingleAsync(ct);
            var studentName="A student";
            string? avatarUrl=null;
            using(var nameRequest=new HttpRequestMessage(HttpMethod.Get,"/api/v1/students/me")){
                nameRequest.Headers.TryAddWithoutValidation("Authorization",context.Request.Headers.Authorization.ToString());
                using var timeout=CancellationTokenSource.CreateLinkedTokenSource(ct);timeout.CancelAfter(TimeSpan.FromSeconds(3));
                try{using var response=await clients.CreateClient("student").SendAsync(nameRequest,timeout.Token);if(response.IsSuccessStatusCode){var profile=await response.Content.ReadFromJsonAsync<EnrollmentStudent>(timeout.Token);if(!string.IsNullOrWhiteSpace(profile?.DisplayName))studentName=profile.DisplayName;avatarUrl=profile?.AvatarUrl;}}
                catch(HttpRequestException){}catch(OperationCanceledException) when(!ct.IsCancellationRequested){}
            }
            var notice=await db.EnrollmentNotices.SingleOrDefaultAsync(n=>n.CourseId==id&&n.StudentUserId==uid,ct);
            if(notice is null){notice=new EnrollmentNotice{Id=Guid.NewGuid(),CourseId=id,StudentUserId=uid,TutorUserId=tutorUid};db.EnrollmentNotices.Add(notice);}
            notice.StudentName=studentName.Length>160?studentName[..160]:studentName;notice.AvatarUrl=avatarUrl;notice.CreatedAtUtc=DateTimeOffset.UtcNow;notice.ReadAtUtc=null;
            await db.SaveChangesAsync(ct);await transaction.CommitAsync(ct);return Results.Ok(new{enrolled=true});
        }).RequireAuthorization(p=>p.RequireRole("Student"));
    }
    public static string? ValidateInput(string id, CourseInput input, DateTimeOffset now)
    {
        if(string.IsNullOrWhiteSpace(id)||id.Length>100)return "Course ID must be between 1 and 100 characters.";
        if(string.IsNullOrWhiteSpace(input.Title)||input.Title.Trim().Length>160)return "Title is required and cannot exceed 160 characters.";
        if(input.Image is null||input.Category is null||input.Description is null)return "Image, category and description must be strings.";
        if(input.Capacity<1)return "Capacity must be at least 1.";
        if(input.Sessions is null||input.Sessions.Count==0||input.Sessions.Any(s=>s is null))return "At least one valid session is required.";
        if(input.Sessions.Any(s=>s.StartAtUtc<=now||s.EndAtUtc<=s.StartAtUtc))return "Sessions must start in the future and end after their start.";
        var ordered=input.Sessions.OrderBy(s=>s.StartAtUtc).ToArray();
        if(ordered.Skip(1).Where((s,i)=>s.StartAtUtc<ordered[i].EndAtUtc).Any())return "Sessions overlap.";
        return null;
    }
    private static async Task<bool> ConflictsWithBookings(IEnumerable<CourseSessionInput> sessions,HttpContext context,IHttpClientFactory clients,CancellationToken ct){
        using var request=new HttpRequestMessage(HttpMethod.Get,"/api/v1/bookings");
        request.Headers.TryAddWithoutValidation("Authorization",context.Request.Headers.Authorization.ToString());
        using var response=await clients.CreateClient("scheduling").SendAsync(request,ct);
        response.EnsureSuccessStatusCode();
        var bookings=await response.Content.ReadFromJsonAsync<List<BookingSlot>>(ct)??[];
        return sessions.Any(s=>bookings.Any(b=>b.Status=="Confirmed"&&s.StartAtUtc<b.EndAtUtc&&b.StartAtUtc<s.EndAtUtc));
    }
}
public sealed record BookingSlot(string Status,DateTimeOffset StartAtUtc,DateTimeOffset EndAtUtc);
public sealed record EnrollmentStudent(string DisplayName,string? AvatarUrl=null);
public sealed record CourseInput(string Title,string Image,string Category,string Description,int Capacity,List<CourseSessionInput> Sessions,int? Version=null);
public sealed record CourseSessionInput(DateTimeOffset StartAtUtc,DateTimeOffset EndAtUtc);
