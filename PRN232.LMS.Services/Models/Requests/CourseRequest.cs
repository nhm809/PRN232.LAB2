using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.Models.Requests;

public sealed class CourseRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string CourseName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int SemesterId { get; set; }
}
