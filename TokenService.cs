using Microsoft.IdentityModel.Tokens;
using Task9;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class TokenService
{
    private const string SecretKey = "arzymat_agai_this_is_just_so_long_secret_key_just_for_practies";

    public static string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Вшиваем в токен ID пользователя и его РОЛЬ
        var claims = new[]
        {
            new Claim("id", user.Id!),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: "Task9",
            audience: "Task9",
            claims: claims,
            expires: DateTime.Now.AddDays(1),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}