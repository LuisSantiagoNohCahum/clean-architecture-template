using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace Course.Profile.Application.Services;

public sealed class TokenService(IConfiguration configuration) : ITokenService
{
    public string Generate(GenerateTokenDto createToken)
    {
        var signinKey = configuration.GetValue<string>(JwtSectionConstants.JwtSigninKey) ?? string.Empty;
        var issuer = configuration.GetValue<string>(JwtSectionConstants.JwtIssuer) ?? string.Empty;
        var audience = configuration.GetValue<string>(JwtSectionConstants.JwtAudience) ??  string.Empty;
        var expireMinutes = configuration.GetValue<int>(JwtSectionConstants.JwtExpireMinutes);
        
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signinKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        
        Claim[] claims =
        [
            new (CustomClaimsConstants.UserId, createToken.UserId.ToString()),
            new (CustomClaimsConstants.Email, createToken.Email)
        ];
        
        var jwtToken = new JwtSecurityToken(issuer, audience, claims, expires: DateTime.UtcNow.AddMinutes(expireMinutes), signingCredentials: credentials );
        var token = new JwtSecurityTokenHandler().WriteToken(jwtToken);
        
        return token;
    }

    public string GenerateRefreshToken()
    {
        var random = RandomNumberGenerator.GetBytes(32);
        var guid = Encoding.UTF8.GetBytes(Guid.NewGuid().ToString());
        return Convert.ToBase64String([..random, ..guid]);
    }
}