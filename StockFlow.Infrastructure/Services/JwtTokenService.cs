using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using StockFlow.Application.Interfaces;
using StockFlow.Application.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace StockFlow.Infrastructure.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtOptions _options;

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public (string Token, DateTime ExpiresAt) GenerateToken(
        Guid userId,
        string email,
        string name,
        string role,
        IDictionary<string, string>? extraClaims = null)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Clave simétrica de sesión (256 bits) usada por JweEncryptionMiddleware
        var sessionKeyBytes = new byte[32];
        RandomNumberGenerator.Fill(sessionKeyBytes);
        var sessionKey = Convert.ToBase64String(sessionKeyBytes);

        var claims = new List<Claim>
        {
            new("SessionKey", sessionKey),
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Name, name),
            new(ClaimTypes.Role, role),
            new("usuarioId", userId.ToString())
        };

        if (extraClaims != null)
        {
            foreach (var kv in extraClaims)
            {
                if (!string.IsNullOrWhiteSpace(kv.Key) && kv.Value != null)
                {
                    claims.Add(new Claim(kv.Key, kv.Value));
                }
            }
        }

        var expires = DateTime.UtcNow.AddMinutes(_options.ExpiresMinutes);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}

