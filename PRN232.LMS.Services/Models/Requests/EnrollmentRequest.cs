using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.Models.Requests;

public sealed class EnrollmentRequest
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; set; }

    [Range(1, int.MaxValue)]
    public int CourseId { get; set; }

    public DateTime? EnrollDate { get; set; }

    [Required]
    [StringLength(20)]
    [RegularExpression("^(Active|Completed|Pending|Cancelled)$", ErrorMessage = "Status must be Active, Completed, Pending, or Cancelled.")]
    public string Status { get; set; } = "Active";
}
