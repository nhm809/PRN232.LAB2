namespace PRN232.LMS.Services.Models.Responses;

public sealed class StudentResponse : StudentSummaryResponse
{
    public List<EnrollmentSummaryResponse>? Enrollments { get; set; }
}
