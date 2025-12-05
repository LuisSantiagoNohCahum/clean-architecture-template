using Course.Profile.Domain;
using Course.Profile.Infrastructure.AppDbContext;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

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

        app.UseExceptionHandler();
        return app;
    }

    public static async Task<WebApplication> UpdateDatabase(this WebApplication app)
    {
        var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();
        return app;
    }

    private static IApplicationBuilder UseExceptionHandler(this IApplicationBuilder app)
    { 
        app.UseExceptionHandler(error => error.Run(HandleException)); 
        return app; 
    }

    private static async Task HandleException(HttpContext context)
    {
        var fallbackStatusCode = HttpStatusCode.InternalServerError;
        context.Response.StatusCode = (int)fallbackStatusCode;
        context.Response.ContentType = "application/json";

        var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
        if (contextFeature is null)
            return;

        var exception = contextFeature.Error;
        var environment = context.RequestServices.CreateScope()
            .ServiceProvider
            .GetService<IHostEnvironment>();

        Response<string> response = null;

        if (exception is ApiException ex)
        {
            context.Response.StatusCode = (int)ex.StatusCode;
            response = Response.Fail(ex.FriendlyMessage, ex.StatusCode);
        }
        else
        {
            response = environment.IsDevelopment()
                ? Response.Fail(exception.Message, fallbackStatusCode, [exception.StackTrace])
                : Response.Fail("Error interno del servidor", fallbackStatusCode);
        }

        var options = new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}