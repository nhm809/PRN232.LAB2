using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Mappers;

public static class ResponseMapper
{
    public static SemesterResponse ToSemesterResponse(Semester entity, IReadOnlySet<string> expand)
    {
        return new SemesterResponse
        {
            SemesterId = entity.SemesterId,
            SemesterName = entity.SemesterName,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            Courses = HasAny(expand, "courses", "course")
                ? entity.Courses.Select(course => ToCourseSummary(course, includeSemester: false)!).ToList()
                : null
        };
    }

    public static CourseResponse ToCourseResponse(Course entity, IReadOnlySet<string> expand)
    {
        return new CourseResponse
        {
            CourseId = entity.CourseId,
            CourseName = entity.CourseName,
            SemesterId = entity.SemesterId,
            Semester = HasAny(expand, "semester") ? ToSemesterSummary(entity.Semester) : null,
            Enrollments = HasAny(expand, "enrollments", "enrollment", "students", "student")
                ? entity.Enrollments.Select(enrollment => ToEnrollmentSummary(enrollment, includeStudent: true, includeCourse: false)).ToList()
                : null
        };
    }

    public static SubjectResponse ToSubjectResponse(Subject entity)
    {
        return new SubjectResponse
        {
            SubjectId = entity.SubjectId,
            SubjectCode = entity.SubjectCode,
            SubjectName = entity.SubjectName,
            Credit = entity.Credit
        };
    }

    public static StudentResponse ToStudentResponse(Student entity, IReadOnlySet<string> expand)
    {
        return new StudentResponse
        {
            StudentId = entity.StudentId,
            FullName = entity.FullName,
            Email = entity.Email,
            DateOfBirth = entity.DateOfBirth,
            Enrollments = HasAny(expand, "enrollments", "enrollment", "courses", "course")
                ? entity.Enrollments.Select(enrollment => ToEnrollmentSummary(enrollment, includeStudent: false, includeCourse: true)).ToList()
                : null
        };
    }

    public static EnrollmentResponse ToEnrollmentResponse(Enrollment entity, IReadOnlySet<string> expand)
    {
        return new EnrollmentResponse
        {
            EnrollmentId = entity.EnrollmentId,
            StudentId = entity.StudentId,
            CourseId = entity.CourseId,
            EnrollDate = entity.EnrollDate,
            Status = entity.Status,
            Student = HasAny(expand, "student", "students") ? ToStudentSummary(entity.Student) : null,
            Course = HasAny(expand, "course", "courses") ? ToCourseSummary(entity.Course, includeSemester: true) : null
        };
    }

    public static SemesterSummaryResponse? ToSemesterSummary(Semester? entity)
    {
        if (entity is null)
        {
            return null;
        }

        return new SemesterSummaryResponse
        {
            SemesterId = entity.SemesterId,
            SemesterName = entity.SemesterName,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate
        };
    }

    public static CourseSummaryResponse? ToCourseSummary(Course? entity, bool includeSemester)
    {
        if (entity is null)
        {
            return null;
        }

        return new CourseSummaryResponse
        {
            CourseId = entity.CourseId,
            CourseName = entity.CourseName,
            SemesterId = entity.SemesterId,
            Semester = includeSemester ? ToSemesterSummary(entity.Semester) : null
        };
    }

    public static StudentSummaryResponse? ToStudentSummary(Student? entity)
    {
        if (entity is null)
        {
            return null;
        }

        return new StudentSummaryResponse
        {
            StudentId = entity.StudentId,
            StudentCode = entity.StudentCode,
            FullName = entity.FullName,
            Email = entity.Email,
            Phone = entity.Phone,
            DateOfBirth = entity.DateOfBirth
        };
    }

    public static EnrollmentSummaryResponse ToEnrollmentSummary(Enrollment entity, bool includeStudent, bool includeCourse)
    {
        return new EnrollmentSummaryResponse
        {
            EnrollmentId = entity.EnrollmentId,
            StudentId = entity.StudentId,
            CourseId = entity.CourseId,
            EnrollDate = entity.EnrollDate,
            Status = entity.Status,
            Student = includeStudent ? ToStudentSummary(entity.Student) : null,
            Course = includeCourse ? ToCourseSummary(entity.Course, includeSemester: true) : null
        };
    }

    private static bool HasAny(IReadOnlySet<string> values, params string[] expected)
    {
        return expected.Any(values.Contains);
    }
}
