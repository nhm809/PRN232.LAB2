using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace PRN232.LMS.Services.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed partial class FptStudentCodeAttribute : ValidationAttribute
{
    public FptStudentCodeAttribute()
        : base("StudentCode must follow the FPTU format, for example SE19886 or CE18793.")
    {
    }

    public override bool IsValid(object? value)
    {
        return value is string studentCode && StudentCodePattern().IsMatch(studentCode.Trim());
    }

    [GeneratedRegex(@"^(SE|CE|HE|IA|SS)\d{5}$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex StudentCodePattern();
}
