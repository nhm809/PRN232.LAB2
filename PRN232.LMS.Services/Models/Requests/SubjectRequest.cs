using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.Models.Requests;

public sealed class SubjectRequest
{
    [Required]
    [StringLength(20, MinimumLength = 3)]
    [RegularExpression(@"^[A-Za-z]{3}\d{3}$", ErrorMessage = "SubjectCode must follow the FPT format, for example PRN232.")]
    public string SubjectCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string SubjectName { get; set; } = string.Empty;

    [Range(1, 10)]
    public int Credit { get; set; }
}
