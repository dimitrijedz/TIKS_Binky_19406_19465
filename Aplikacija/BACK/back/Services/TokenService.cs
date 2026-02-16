using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace MyBackend.Services;

public class TokenService
{
    private readonly IConfiguration _config;
    public TokenService(IConfiguration config)
    {
        _config = config;
    }
    public string CreateToken(IEnumerable<Claim> claims)
    {
        var expireStr = "180";
        Console.WriteLine($"ExpireMinutes iz konfiguracije: {expireStr}");

        var securityKey = "z3H6mF2tW9pQ4kL7jX5aC8vB1yN0oD9r";
        Console.WriteLine($"SecurityKey: {(securityKey != null ? "postoji" : "NEDOSTAJE")}");
        var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(securityKey!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: "http://localhost:5278",
            audience: "http://localhost:3000",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble("180")),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}