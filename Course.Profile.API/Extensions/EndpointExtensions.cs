using System.Reflection;
using Course.Profile.API.Abstractions;
using Course.Profile.API.Common;
using Course.Profile.Infrastructure.AppDbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Course.Profile.API.Extensions;

public static class EndpointExtensions
{
    public static IServiceCollection AddEndpoints(this IServiceCollection services, Assembly assembly)
    {
        var definedEndpoints = assembly.DefinedTypes
            .Where(type => type is { IsAbstract: false, IsInterface: false } && type.IsAssignableTo(typeof(IEndpoint)))
            .Select(type => ServiceDescriptor.Transient(typeof(IEndpoint), type))
            .ToArray();
        
        services.TryAddEnumerable(definedEndpoints);
        
        return services;
    }

    public static WebApplication MapEndpoints(this WebApplication app, RouteGroupBuilder routeBuilder = null)
    {
        // Remark. Difference between GetService<> and GetRequiredService<>
        var endpoints = app.Services.GetRequiredService<IEnumerable<IEndpoint>>();
        IEndpointRouteBuilder route = routeBuilder is null ? app : routeBuilder;

        foreach (var endpoint in endpoints)
        {
            endpoint.MapEndpoint(route)
                .AddEndpointFilter<FluentValidatorFilter>(); ;
        }

        return app;
    }
}