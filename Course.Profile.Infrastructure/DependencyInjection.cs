namespace Course.Profile.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<DbContext, ApplicationDbContext>();
    }
}