using System.Text;
using Course.Profile.API.Common;
using Course.Profile.Domain.Constants;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Course.Profile.API.Extensions;

public static class BuilderExtensions
{
    public static IServiceCollection AddApiConfigurations(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddAuthorization();
        services.AddCors();
        services.AddJwtAuthentication(configuration);
        services.AddValidatorsFromAssembly(Assembly.Load("Course.Profile.Domain"), includeInternalTypes: true);
        return services;
    }

    private static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(opt =>
        {
            opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(opt =>
        {
            opt.TokenValidationParameters = new()
            {
                // TODO. Audience and Issuer is set in run time when token is generated, other valid way is set default issuer and audience in app.settings
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateLifetime = true, 
                ValidateIssuerSigningKey = true,
                ValidIssuer = configuration[ConfigConstants.JwtIssuer],
                ValidAudience = configuration[ConfigConstants.JwtAudience],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration[ConfigConstants.JwtSigninKey] ?? string.Empty))
            };
        });
        return services;
    }
}