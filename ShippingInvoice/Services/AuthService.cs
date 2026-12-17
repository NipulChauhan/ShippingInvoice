using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ShippingInvoice.Authentication;
using ShippingInvoice.Models.Dto;
using ShippingInvoice.Models.Entities;
using ShippingInvoice.Repositories;

namespace ShippingInvoice.Services;

public sealed class AuthService(
    IUserRepository userRepository,
    IPasswordHasher<User> passwordHasher,
    IOptions<JwtSettings> jwtSettings) : IAuthService
{
    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var email = request.Email.Trim().ToUpperInvariant();
        var user = await userRepository.GetByEmailAsync(email, cancellationToken);
        if (user is null || !VerifyPassword(user, request.Password, out var needsRehash))
        {
            return null;
        }

        if (needsRehash)
        {
            var passwordHash = passwordHasher.HashPassword(user, request.Password);
            await userRepository.UpdatePasswordHashAsync(user.UserId, passwordHash, cancellationToken);
        }

        var settings = jwtSettings.Value;
        var expiresAt = DateTime.UtcNow.AddMinutes(settings.ExpirationMinutes);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role),
            new("company_access", user.CompanyId.HasValue ? "company" : "all")
        };
        if (user.CompanyId.HasValue)
        {
            claims.Add(new Claim("company_id", user.CompanyId.Value.ToString()));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAt,
            signingCredentials: credentials);

        return new LoginResponseDto
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAtUtc = expiresAt
        };
    }

    private bool VerifyPassword(User user, string providedPassword, out bool needsRehash)
    {
        PasswordVerificationResult result;
        try
        {
            result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, providedPassword);
        }
        catch (FormatException)
        {
            result = PasswordVerificationResult.Failed;
        }

        if (result != PasswordVerificationResult.Failed)
        {
            needsRehash = result == PasswordVerificationResult.SuccessRehashNeeded;
            return true;
        }

        // Upgrade legacy plaintext values after a successful login.
        var storedBytes = Encoding.UTF8.GetBytes(user.PasswordHash);
        var providedBytes = Encoding.UTF8.GetBytes(providedPassword);
        var isLegacyMatch = storedBytes.Length == providedBytes.Length &&
            CryptographicOperations.FixedTimeEquals(storedBytes, providedBytes);
        needsRehash = isLegacyMatch;
        return isLegacyMatch;
    }
}
