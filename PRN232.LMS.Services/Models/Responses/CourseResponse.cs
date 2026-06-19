namespace PRN232.LMS.Services.Models.Responses;

public sealed class CourseResponse : CourseSummaryResponse
{
    public List<EnrollmentSummaryResponse>? Enrollments { get; set; }
}
