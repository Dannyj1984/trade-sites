using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SharedBackend.Models;
using DotNetEnv;

namespace SharedBackend.Services;

public interface IAuthService
{
    string GenerateJwtToken(AppUser user);
}

public class AuthService : IAuthService
{
    public string GenerateJwtToken(AppUser user)
    {
        var jwtSecret = Env.GetString("JWT_SECRET");
        if (string.IsNullOrEmpty(jwtSecret))
        {
            throw new Exception("JWT_SECRET is not configured in .env file.");
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim("Id", user.Id.ToString())
        };

        if (user.TenantId != null)
        {
            claims.Add(new Claim("TenantId", user.TenantId));
        }

        var token = new JwtSecurityToken(
            issuer: "SharedBackend",
            audience: "SharedBackendClients",
            claims: claims,
            expires: DateTime.Now.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
