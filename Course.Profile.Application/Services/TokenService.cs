using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Course.Profile.Domain.Constants;
using Course.Profile.Domain.Dtos;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Course.Profile.Application.Services;

public class TokenService(IConfiguration configuration) : ITokenService
{
    // TODO. Implement refresh token. The refresh token can be alive 1 hour and if remember is true can be alive 30 days.
    public Task<string> Create(CreateTokenDto createToken)
    {
        var signinKey = configuration.GetValue<string>(ConfigConstants.JwtSigninKey) ?? string.Empty;
        var issuer = configuration.GetValue<string>(ConfigConstants.JwtIssuer) ?? string.Empty;
        var audience = configuration.GetValue<string>(ConfigConstants.JwtAudience) ??  string.Empty;
        
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signinKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        
        Claim[] claims =
        [
            new (CustomClaims.UserId, createToken.UserId.ToString()),
            new (CustomClaims.Email, createToken.Email),
        ];
        
        var jwtToken = new JwtSecurityToken(issuer, audience, claims, expires: DateTime.Now.AddMinutes(1),  signingCredentials: credentials );
        var token = new JwtSecurityTokenHandler().WriteToken(jwtToken);
        
        return Task.FromResult(token);
    }

    public Task<bool> Validate(string token)
    {
        throw new NotImplementedException();
    }
}