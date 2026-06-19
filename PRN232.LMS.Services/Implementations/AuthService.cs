using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Repositories;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;
using PRN232.LMS.Services.Security;

namespace PRN232.LMS.Services.Implementations;

public sealed class AuthService : IAuthService
{
    private readonly IRepository<ApplicationUser> _users;
    private readonly IRepository<RefreshToken> _refreshTokens;
    private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
    private readonly JwtOptions _jwtOptions;

    public AuthService(
        IRepository<ApplicationUser> users,
        IRepository<RefreshToken> refreshTokens,
        IPasswordHasher<ApplicationUser> passwordHasher,
        IOptions<JwtOptions> jwtOptions)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _passwordHasher = passwordHasher;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<AuthTokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        var user = await _users.Query()
            .SingleOrDefaultAsync(x => x.Username == username, cancellationToken);

        if (user is null || !PasswordIsValid(user, request.Password))
        {
            throw new AuthenticationFailedException("Invalid username or password.");
        }

        var pair = CreateTokenPair(user);
        await _refreshTokens.AddAsync(pair.RefreshTokenEntity, cancellationToken);
        await _refreshTokens.SaveChangesAsync(cancellationToken);
        return pair.Response;
    }

    public async Task<AuthTokenResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        var tokenHash = HashToken(request.RefreshToken.Trim());
        var existingToken = await _refreshTokens.Query()
            .Include(x => x.User)
            .SingleOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

        if (existingToken is null || !existingToken.IsActive || existingToken.User is null)
        {
            throw new AuthenticationFailedException("Refresh token is invalid, expired, or revoked.");
        }

        var pair = CreateTokenPair(existingToken.User);
        existingToken.RevokedAtUtc = DateTime.UtcNow;
        existingToken.ReplacedByTokenHash = pair.RefreshTokenEntity.TokenHash;

        _refreshTokens.Update(existingToken);
        await _refreshTokens.AddAsync(pair.RefreshTokenEntity, cancellationToken);
        await _refreshTokens.SaveChangesAsync(cancellationToken);
        return pair.Response;
    }

    public async Task SeedDefaultUsersAsync(CancellationToken cancellationToken = default)
    {
        var defaults = new[]
        {
            (Username: "admin", Password: "123456", Role: "Admin"),
            (Username: "student", Password: "123456", Role: "Student")
        };

        var added = false;
        foreach (var item in defaults)
        {
            if (await _users.ExistsAsync(x => x.Username == item.Username, cancellationToken))
            {
                continue;
            }

            var user = new ApplicationUser
            {
                Username = item.Username,
                Role = item.Role
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, item.Password);
            await _users.AddAsync(user, cancellationToken);
            added = true;
        }

        if (added)
        {
            await _users.SaveChangesAsync(cancellationToken);
        }
    }

    private bool PasswordIsValid(ApplicationUser user, string password)
    {
        try
        {
            return _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password)
                is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private TokenPair CreateTokenPair(ApplicationUser user)
    {
        var now = DateTime.UtcNow;
        var accessTokenExpires = now.AddMinutes(_jwtOptions.AccessTokenMinutes);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Secret));
        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: now,
            expires: accessTokenExpires,
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));

        var rawRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.UserId,
            TokenHash = HashToken(rawRefreshToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(_jwtOptions.RefreshTokenDays)
        };

        var response = new AuthTokenResponse
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            RefreshToken = rawRefreshToken,
            ExpiresIn = checked((int)TimeSpan.FromMinutes(_jwtOptions.AccessTokenMinutes).TotalSeconds)
        };

        return new TokenPair(response, refreshTokenEntity);
    }

    private static string HashToken(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }

    private sealed record TokenPair(AuthTokenResponse Response, RefreshToken RefreshTokenEntity);
}
