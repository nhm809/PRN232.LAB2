using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.Models.Requests;

public sealed class RefreshTokenRequest
{
    [Required]
    [StringLength(500, MinimumLength = 40)]
    public string RefreshToken { get; set; } = string.Empty;
}
