using System.Diagnostics.CodeAnalysis;

namespace Course.Profile.API.Abstractions;

public abstract class MinimalEndpointBase: IEndpoint
{
    private const string FallbackRoute = "/";
    private const string EndpointPrefix = "endpoint";

    protected abstract Delegate ExecuteDelegate { get; }
    private MinimalHttpMethod HttpMethod { get; set; } = MinimalHttpMethod.Get;
    protected Func<RouteHandlerBuilder, RouteHandlerBuilder> Configurations { get; set; }
    private string Route { get; set; } = FallbackRoute;
    private string EndpointTag { get; set; } = string.Empty;

    public virtual RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        Configure();

        var endpoint = GetConfiguredEndpoint(routeBuilder);

        if (EndpointTag.Length > 0)
            endpoint.WithTags(EndpointTag);

        return endpoint;
    }

    protected virtual void Configure()
        => WithRoute(string.Empty);

    /// <summary>
    /// Configure the endpoint route.(Add extensions methods to configure the current endpoint as builder pattren)
    /// </summary>
    /// <param name="route"></param>
    /// <remarks>Avoid parse the route params (as :int, :guid, etc.) when these is included in request complex model.</remarks>
    public void WithRoute([StringSyntax("Route")] string route)
    {
        var splitFlags = StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries;

        Route = string.IsNullOrWhiteSpace(route)
            ? GetDefaultRoute()
            : route.StartsWith(FallbackRoute) ? route : FallbackRoute + route;

        EndpointTag = Route.Split('/', splitFlags).FirstOrDefault() ?? string.Empty;
    }

    public void WithMethod(MinimalHttpMethod httpMethod)
        => HttpMethod = httpMethod;

    public void WithConfiguration(Func<RouteHandlerBuilder, RouteHandlerBuilder> configuration)
        => Configurations = configuration;

    private string GetDefaultRoute()
    {
        var splitFlags = StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries;
        var tagName = GetType().Namespace?.Split('.', splitFlags).LastOrDefault();
        var endpointName = GetType().Name.Replace(EndpointPrefix, string.Empty, StringComparison.InvariantCultureIgnoreCase);
        return string.Format("{0}{1}{0}{2}", FallbackRoute, tagName, endpointName);
    }

    protected RouteHandlerBuilder GetConfiguredEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        return HttpMethod switch
        {
            MinimalHttpMethod.Get => routeBuilder.MapGet(Route, ExecuteDelegate),
            MinimalHttpMethod.Post => routeBuilder.MapPost(Route, ExecuteDelegate),
            MinimalHttpMethod.Put => routeBuilder.MapPut(Route, ExecuteDelegate),
            MinimalHttpMethod.Delete => routeBuilder.MapDelete(Route, ExecuteDelegate),
            MinimalHttpMethod.Patch => routeBuilder.MapPatch(Route, ExecuteDelegate),
            MinimalHttpMethod.Options => routeBuilder.MapMethods(Route, ["OPTIONS"], ExecuteDelegate),
            MinimalHttpMethod.Head => routeBuilder.MapMethods(Route, ["GET", "HEAD"], ExecuteDelegate),
            _ => throw new NotImplementedException()
        };
    }
}


