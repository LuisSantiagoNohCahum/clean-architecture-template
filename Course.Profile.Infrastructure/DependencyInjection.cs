using Course.Profile.Application.Interfaces.Repositories;
using Course.Profile.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;

namespace Course.Profile.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProfileRepository, ProfileRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        // TODO. Move to OnConfiguring override method for multi tenant mode.
        services.AddDbContext<ApplicationDbContext>(db =>
            db.UseSqlServer(configuration.GetConnectionString("DefaultConnection"), 
                opt => opt.MigrationsAssembly("Course.Profile.Infrastructure")));
        
        return services;
    }
}