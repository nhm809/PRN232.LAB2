using FluentValidation;
using PRN232.LMS.Services.Models.Requests;

namespace PRN232.LMS.Services.Validation;

public sealed class StudentRequestValidator : AbstractValidator<StudentRequest>
{
    public StudentRequestValidator()
    {
        RuleFor(x => x.StudentCode)
            .Must(code => new FptStudentCodeAttribute().IsValid(code))
            .WithMessage("StudentCode must follow the FPTU format, for example SE19886 or CE18793.");

        RuleFor(x => x.DateOfBirth)
            .Must(BeAtLeastSixteenYearsOld)
            .WithMessage("Student must be at least 16 years old.");
    }

    private static bool BeAtLeastSixteenYearsOld(DateTime dateOfBirth)
    {
        var today = DateTime.UtcNow.Date;
        return dateOfBirth.Date <= today.AddYears(-16) && dateOfBirth.Year >= 1900;
    }
}
