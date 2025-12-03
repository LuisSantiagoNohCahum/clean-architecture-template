using Course.Profile.Infrastructure.AppBbContext;
using Microsoft.EntityFrameworkCore;

namespace Course.Profile.API.Extensions;

public static class ApplicationExtensions
{
    public static IApplicationBuilder UseApiConfigurations(this IApplicationBuilder app)
    {
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseCors(opt =>
        {
            opt.AllowAnyOrigin();
            opt.AllowAnyMethod();
            opt.AllowAnyHeader();
        });
        return app;
    }

    public static async Task<WebApplication> UpdateDatabase(this WebApplication app)
    {
        var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();
        return app;
    }
}