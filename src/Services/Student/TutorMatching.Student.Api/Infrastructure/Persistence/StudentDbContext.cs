// Ánh xạ dữ liệu của Student vào PostgreSQL qua EF Core; service khác không đọc/ghi DB này trực tiếp.

using TutorMatching.Student.Api.BusyTimes.Domain;
using TutorMatching.Student.Api.Profiles.Domain;
using Microsoft.EntityFrameworkCore;

namespace TutorMatching.Student.Api.Infrastructure.Persistence;

public sealed class StudentDbContext(DbContextOptions<StudentDbContext> options) : DbContext(options)
{
    public DbSet<StudentBusyTime> BusyTimes => Set<StudentBusyTime>();
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<SavedTutor> SavedTutors => Set<SavedTutor>();
    public DbSet<SubjectInterest> SubjectInterests => Set<SubjectInterest>();

    // Khai báo bảng/cột, khóa, quan hệ và các ràng buộc/chỉ mục cho mô hình EF Core.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var busy = modelBuilder.Entity<StudentBusyTime>();
        busy.ToTable("student_busy_times"); busy.HasKey(b => b.Id);
        busy.Property(b => b.Label).HasMaxLength(120);
        busy.HasIndex(b => b.UserId);
        var saved = modelBuilder.Entity<SavedTutor>();
        saved.ToTable("saved_tutors"); saved.HasKey(s => new {s.StudentId,s.TutorId});
        saved.HasOne<StudentProfile>().WithMany().HasForeignKey(s => s.StudentId).OnDelete(DeleteBehavior.Cascade);
        var profiles = modelBuilder.Entity<StudentProfile>();
        profiles.ToTable("student_profiles", table =>
            table.HasCheckConstraint("ck_student_status", "status IN ('Active', 'Suspended')"));
        profiles.HasKey(profile => profile.Id);
        profiles.Property(profile => profile.Id).HasColumnName("id").ValueGeneratedNever();
        profiles.Property(profile => profile.UserId).HasColumnName("user_id");
        profiles.HasIndex(profile => profile.UserId).IsUnique();
        profiles.Property(profile => profile.DisplayName).HasColumnName("display_name").HasMaxLength(100);
        profiles.Property(profile => profile.AvatarUrl).HasColumnName("avatar_url").HasMaxLength(2000000);
        profiles.Property(profile => profile.EducationLevel).HasColumnName("education_level").HasConversion<string>().HasMaxLength(30);
        profiles.Property(profile => profile.LearningGoal).HasColumnName("learning_goal").HasMaxLength(2000);
        profiles.Property(profile => profile.Timezone).HasColumnName("timezone").HasMaxLength(100);
        profiles.Property(profile => profile.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20);
        profiles.Property(profile => profile.CreatedAtUtc).HasColumnName("created_at_utc");
        profiles.Property(profile => profile.UpdatedAtUtc).HasColumnName("updated_at_utc");
        profiles.Property(profile => profile.Version).HasColumnName("version").IsConcurrencyToken();
        profiles.HasMany(profile => profile.Interests).WithOne().HasForeignKey(interest => interest.StudentId);
        profiles.Navigation(profile => profile.Interests).UsePropertyAccessMode(PropertyAccessMode.Field);

        var interests = modelBuilder.Entity<SubjectInterest>();
        interests.ToTable("student_subject_interests", table =>
            table.HasCheckConstraint("ck_interest_priority", "priority BETWEEN 1 AND 5"));
        interests.HasKey(interest => new { interest.StudentId, interest.SubjectId });
        interests.Property(interest => interest.StudentId).HasColumnName("student_id");
        interests.Property(interest => interest.SubjectId).HasColumnName("subject_id");
        interests.Property(interest => interest.Priority).HasColumnName("priority");
        interests.Property(interest => interest.CreatedAtUtc).HasColumnName("created_at_utc");
    }
}
