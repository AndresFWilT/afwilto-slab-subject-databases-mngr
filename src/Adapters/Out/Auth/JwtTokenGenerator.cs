using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Domain.Ports.Out;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Adapters.Out.Auth;

public sealed class JwtTokenGenerator(IConfiguration config) : IJwtTokenGenerator
{
    public string Generate(string employeeCode, string email)
    {
        var secret  = config["Jwt:Secret"] ?? throw new InvalidOperationException("Jwt:Secret is required");
        var expiry  = int.TryParse(config["Jwt:ExpiryMinutes"], out var m) ? m : 480;
        var key     = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds   = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims  = new[]
        {
            new Claim("sub",           employeeCode),
            new Claim("email",         email),
            new Claim("employeeCode",  employeeCode),
        };
        var token = new JwtSecurityToken(
            claims:   claims,
            expires:  DateTime.UtcNow.AddMinutes(expiry),
            signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
