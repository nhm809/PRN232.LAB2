using System.ComponentModel.DataAnnotations;
using PRN232.LMS.Services.Validation;

namespace PRN232.LMS.Services.Models.Requests;

public sealed class StudentRequest
{
    [Required]
    [StringLength(20)]
    [RegularExpression(@"^[A-Za-z]{2}\d{5}$", ErrorMessage = "StudentCode must contain two letters followed by five digits.")]
    [FptStudentCode]
    public string StudentCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(20, MinimumLength = 9)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public DateTime DateOfBirth { get; set; }
}
