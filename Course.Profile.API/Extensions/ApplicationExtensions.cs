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
}