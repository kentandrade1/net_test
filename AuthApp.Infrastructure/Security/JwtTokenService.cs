

using AuthApp.Domain.Entities;
using AuthApp.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace AuthApp.Infrastructure.Security
{
    
    public class JwtTokenService : ITokenService
    {
        private readonly IConfiguration _config;

            public JwtTokenService(IConfiguration config)
            {
                _config = config;
            }
        public string GenerateToken(User user)
{
    // Paso 1 - clave
    var key = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)
    );

    // Paso 2 - credentials (usa key)
    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    // Paso 3 - claims
    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role.Name)
    };

    // Paso 4 - token
    var token = new JwtSecurityToken(
        issuer: _config["Jwt:Issuer"],
        audience: _config["Jwt:Audience"],
        claims: claims,
        expires: DateTime.UtcNow.AddHours(8),
        signingCredentials: credentials
    );

    // Paso 5 - retornar string
    return new JwtSecurityTokenHandler().WriteToken(token);
}
    }
}