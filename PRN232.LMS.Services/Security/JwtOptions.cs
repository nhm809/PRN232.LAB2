namespace PRN232.LMS.Services.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "PRN232.LMS.API";
    public string Audience { get; set; } = "PRN232.LMS.Client";
    public int AccessTokenMinutes { get; set; } = 60;
    public int RefreshTokenDays { get; set; } = 7;
}
