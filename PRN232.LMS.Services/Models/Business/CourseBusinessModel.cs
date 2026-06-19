namespace PRN232.LMS.Services.Models.Business;

public sealed class CourseBusinessModel
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int SemesterId { get; set; }
}
