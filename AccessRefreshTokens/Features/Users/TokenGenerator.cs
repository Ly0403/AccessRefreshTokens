using AccessRefreshTokens.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AccessRefreshTokens.Features.Users;

public static class TokenGenerator
{
    public static string GetAccessToken(IOptions<JwtOptions> jwtOptions, User user)
    {
        JwtOptions options = jwtOptions.Value;

        SymmetricSecurityKey key = new(Encoding.UTF8.GetBytes(options.SecretKey));

        SigningCredentials credentials = new(key, SecurityAlgorithms.HmacSha256);

        List<Claim> claims = [
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email)
        ];

        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(options.ExpireMinutes)),
            signingCredentials: credentials
            );


        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static string GetRefreshToken() => Guid.CreateVersion7().ToString();
}
