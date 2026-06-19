namespace PRN232.LMS.Services.Common;

public sealed class ServiceValidationException : Exception
{
    public ServiceValidationException(params string[] errors)
        : base("The request is invalid.")
    {
        Errors = errors;
    }

    public IReadOnlyList<string> Errors { get; }
}
