using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Data;

public sealed class LmsDbContext : DbContext
{
    public LmsDbContext(DbContextOptions<LmsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureSemester(modelBuilder);
        ConfigureCourse(modelBuilder);
        ConfigureSubject(modelBuilder);
        ConfigureStudent(modelBuilder);
        ConfigureEnrollment(modelBuilder);
        ConfigureApplicationUser(modelBuilder);
        ConfigureRefreshToken(modelBuilder);

        modelBuilder.Entity<Semester>().HasData(BuildSemesters());
        modelBuilder.Entity<Subject>().HasData(BuildSubjects());
        modelBuilder.Entity<Course>().HasData(BuildCourses());
        modelBuilder.Entity<Student>().HasData(BuildStudents());
        modelBuilder.Entity<Enrollment>().HasData(BuildEnrollments());
    }

    private static void ConfigureSemester(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Semester>(entity =>
        {
            entity.ToTable("Semester");
            entity.HasKey(x => x.SemesterId);
            entity.Property(x => x.SemesterName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.StartDate).HasColumnType("datetime").IsRequired();
            entity.Property(x => x.EndDate).HasColumnType("datetime").IsRequired();
        });
    }

    private static void ConfigureCourse(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("Course");
            entity.HasKey(x => x.CourseId);
            entity.Property(x => x.CourseName).HasMaxLength(100).IsRequired();
            entity.HasOne(x => x.Semester)
                .WithMany(x => x.Courses)
                .HasForeignKey(x => x.SemesterId);
        });
    }

    private static void ConfigureSubject(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Subject>(entity =>
        {
            entity.ToTable("Subject");
            entity.HasKey(x => x.SubjectId);
            entity.Property(x => x.SubjectCode).HasMaxLength(20).IsUnicode(false).IsRequired();
            entity.Property(x => x.SubjectName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Credit).IsRequired();
        });
    }

    private static void ConfigureStudent(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Student");
            entity.HasKey(x => x.StudentId);
            entity.Property(x => x.StudentCode).HasMaxLength(20).IsUnicode(false).IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(100).IsUnicode(false).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(20).IsUnicode(false).IsRequired();
            entity.Property(x => x.DateOfBirth).HasColumnType("datetime").IsRequired();
            entity.HasIndex(x => x.StudentCode).IsUnique();
            entity.HasIndex(x => x.Email).IsUnique();
        });
    }

    private static void ConfigureEnrollment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.ToTable("Enrollment");
            entity.HasKey(x => x.EnrollmentId);
            entity.Property(x => x.EnrollDate).HasColumnType("datetime").IsRequired();
            entity.Property(x => x.Status).HasMaxLength(20).IsUnicode(false).IsRequired();
            entity.HasOne(x => x.Student)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.StudentId);
            entity.HasOne(x => x.Course)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.CourseId);
        });
    }

    private static void ConfigureApplicationUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("User");
            entity.HasKey(x => x.UserId);
            entity.Property(x => x.Username).HasMaxLength(50).IsUnicode(false).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(255).IsUnicode(false).IsRequired();
            entity.Property(x => x.Role).HasMaxLength(20).IsUnicode(false).IsRequired();
            entity.HasIndex(x => x.Username).IsUnique();
        });
    }

    private static void ConfigureRefreshToken(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("RefreshToken");
            entity.HasKey(x => x.RefreshTokenId);
            entity.Property(x => x.TokenHash).HasMaxLength(64).IsUnicode(false).IsRequired();
            entity.Property(x => x.ReplacedByTokenHash).HasMaxLength(64).IsUnicode(false);
            entity.Property(x => x.CreatedAtUtc).HasColumnType("datetime2").IsRequired();
            entity.Property(x => x.ExpiresAtUtc).HasColumnType("datetime2").IsRequired();
            entity.Property(x => x.RevokedAtUtc).HasColumnType("datetime2");
            entity.HasIndex(x => x.TokenHash).IsUnique();
            entity.HasOne(x => x.User)
                .WithMany(x => x.RefreshTokens)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static IEnumerable<Semester> BuildSemesters()
    {
        return
        [
            new Semester { SemesterId = 1, SemesterName = "Spring 2024", StartDate = new DateTime(2024, 1, 8), EndDate = new DateTime(2024, 4, 28) },
            new Semester { SemesterId = 2, SemesterName = "Summer 2024", StartDate = new DateTime(2024, 5, 6), EndDate = new DateTime(2024, 8, 18) },
            new Semester { SemesterId = 3, SemesterName = "Fall 2024", StartDate = new DateTime(2024, 9, 3), EndDate = new DateTime(2024, 12, 22) },
            new Semester { SemesterId = 4, SemesterName = "Spring 2025", StartDate = new DateTime(2025, 1, 6), EndDate = new DateTime(2025, 4, 27) },
            new Semester { SemesterId = 5, SemesterName = "Summer 2025", StartDate = new DateTime(2025, 5, 5), EndDate = new DateTime(2025, 8, 17) }
        ];
    }

    private static IEnumerable<Subject> BuildSubjects()
    {
        return
        [
            new Subject { SubjectId = 1, SubjectCode = "PRN232", SubjectName = "Advanced Cross-Platform Application Programming With .NET", Credit = 3 },
            new Subject { SubjectId = 2, SubjectCode = "PRM392", SubjectName = "Mobile Programming", Credit = 3 },
            new Subject { SubjectId = 3, SubjectCode = "SWR302", SubjectName = "Software Requirement", Credit = 3 },
            new Subject { SubjectId = 4, SubjectCode = "SWT301", SubjectName = "Software Testing", Credit = 3 },
            new Subject { SubjectId = 5, SubjectCode = "DBI202", SubjectName = "Introduction to Databases", Credit = 3 },
            new Subject { SubjectId = 6, SubjectCode = "CSD201", SubjectName = "Data Structures and Algorithms", Credit = 3 },
            new Subject { SubjectId = 7, SubjectCode = "PRO192", SubjectName = "Object-Oriented Programming", Credit = 3 },
            new Subject { SubjectId = 8, SubjectCode = "WDP301", SubjectName = "Web Application Development", Credit = 3 },
            new Subject { SubjectId = 9, SubjectCode = "PRJ301", SubjectName = "Java Web Application Development", Credit = 3 },
            new Subject { SubjectId = 10, SubjectCode = "MAS291", SubjectName = "Statistics and Probability", Credit = 3 }
        ];
    }

    private static IEnumerable<Course> BuildCourses()
    {
        var courseNames = new[]
        {
            "PRN232 REST API Basics",
            "PRN232 API Deployment",
            "PRM392 Android Fundamentals",
            "PRM392 Mobile UI",
            "SWR302 Requirement Workshop",
            "SWR302 Analysis Practice",
            "SWT301 Manual Testing",
            "SWT301 Automation Testing",
            "DBI202 SQL Fundamentals",
            "DBI202 Database Design",
            "CSD201 Algorithm Practice",
            "CSD201 Data Structures",
            "PRO192 C# Foundations",
            "PRO192 OOP Practice",
            "WDP301 ASP.NET Core MVC",
            "WDP301 Frontend Integration",
            "PRJ301 Servlet Basics",
            "PRJ301 Spring Boot Basics",
            "MAS291 Statistics Lab",
            "MAS291 Probability Lab"
        };

        return courseNames.Select((name, index) => new Course
        {
            CourseId = index + 1,
            CourseName = name,
            SemesterId = index % 5 + 1
        });
    }

    private static IEnumerable<Student> BuildStudents()
    {
        var families = new[] { "Nguyen", "Tran", "Le", "Pham", "Hoang", "Phan", "Vu", "Dang", "Bui", "Do" };
        var middleNames = new[] { "Van", "Thi", "Minh", "Quang", "Gia", "Thanh", "Anh", "Bao", "Duc", "Khanh" };
        var givenNames = new[] { "An", "Binh", "Chi", "Dung", "Giang", "Ha", "Hieu", "Khoa", "Linh", "Nam" };

        for (var i = 1; i <= 50; i++)
        {
            var family = families[(i - 1) % families.Length];
            var middle = middleNames[(i - 1) % middleNames.Length];
            var given = givenNames[(i - 1) % givenNames.Length];
            var emailName = $"{family}.{middle}.{given}.{i:000}".ToLowerInvariant();

            yield return new Student
            {
                StudentId = i,
                StudentCode = $"SE{19000 + i:00000}",
                FullName = $"{family} {middle} {given} {i:000}",
                Email = $"{emailName}@lms.local",
                Phone = $"09{i:00000000}",
                DateOfBirth = new DateTime(1999 + i % 6, (i - 1) % 12 + 1, (i - 1) % 27 + 1)
            };
        }
    }

    private static IEnumerable<Enrollment> BuildEnrollments()
    {
        var statuses = new[] { "Active", "Completed", "Pending", "Cancelled" };
        var enrollmentId = 1;

        for (var studentId = 1; studentId <= 50; studentId++)
        {
            for (var offset = 0; offset < 10; offset++)
            {
                yield return new Enrollment
                {
                    EnrollmentId = enrollmentId,
                    StudentId = studentId,
                    CourseId = (studentId + offset * 3 - 1) % 20 + 1,
                    EnrollDate = new DateTime(2024, 1, 1).AddDays(enrollmentId),
                    Status = statuses[(studentId + offset) % statuses.Length]
                };

                enrollmentId++;
            }
        }
    }
}
