namespace PRN232.LMS.Services.Models.Responses;

public sealed class SemesterResponse : SemesterSummaryResponse
{
    public List<CourseSummaryResponse>? Courses { get; set; }
}
