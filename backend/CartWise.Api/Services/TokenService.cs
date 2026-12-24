using System.Security.Claims;
using System.Text;
using CartWise.Api.Entities;
using CartWise.Api.Settings;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace CartWise.Api.Services;

/// <summary>Creates the signed JWT that proves who the user is.</summary>
public class TokenService(JwtSettings settings) : ITokenService
{
    public (string Token, DateTime ExpiresAt) CreateToken(User user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(settings.ExpiryMinutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key));

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),

            // Anyone can decode a JWT and read these, so never put secrets in here.
            Subject = new ClaimsIdentity(
            [
                new Claim("sub", user.Id.ToString()),
                new Claim("name", user.Name),
                new Claim("email", user.Email),
                new Claim("role", user.Role)
            ])
        };

        return (new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
    }
}
