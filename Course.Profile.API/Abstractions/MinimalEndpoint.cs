using System.Diagnostics.CodeAnalysis;

namespace Course.Profile.API.Abstractions;

public abstract class MinimalEndpoint<TRequest, TResponse> : IEndpoint
{
    private const string FallbackRoute = "/";
    private const string EndpointPrefix = "endpoint";

    private MinimalHttpMethod HttpMethod { get;  set; } = MinimalHttpMethod.Get;
    private MinimalEndpointOptions Options { get; set; } = new MinimalEndpointOptions();
    private string Route { get; set; } = FallbackRoute;
    private string EndpointTag { get; set; } = string.Empty;

    public RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        Configure();

        var endpoint = GetConfiguredEndpoint(routeBuilder);

        if (EndpointTag.Length > 0)
            endpoint.WithTags(EndpointTag);

        if (typeof(TRequest) != typeof(Empty) && Options.AllowRequestDocs)
            endpoint.Accepts<TRequest>(CommonConstants.ApplicationJson);
        
        if (typeof(TResponse) != typeof(Empty) && Options.AllowResponseDocs)
            endpoint.Produces<TResponse>(StatusCodes.Status200OK);

        return Options.Configurations is null ? endpoint : Options.Configurations.Invoke(endpoint);
    }

    private RouteHandlerBuilder GetConfiguredEndpoint(IEndpointRouteBuilder routeBuilder)
        => HttpMethod switch
        {
            MinimalHttpMethod.Get => routeBuilder.MapGet(Route, ExecuteAsync),
            MinimalHttpMethod.Post => routeBuilder.MapPost(Route, ExecuteAsync),
            MinimalHttpMethod.Put => routeBuilder.MapPut(Route, ExecuteAsync),
            MinimalHttpMethod.Delete => routeBuilder.MapDelete(Route, ExecuteAsync),
            MinimalHttpMethod.Patch => routeBuilder.MapPatch(Route, ExecuteAsync),
            MinimalHttpMethod.Options => routeBuilder.MapMethods(Route, ["OPTIONS"], ExecuteAsync),
            MinimalHttpMethod.Head => routeBuilder.MapMethods(Route, ["GET", "HEAD"], ExecuteAsync),
            _ => throw new NotImplementedException()
        };

    private async Task<IResult> ExecuteAsync(TRequest request, CancellationToken cancellationToken)
    {
        var response = await HandleAsync(request, cancellationToken);

        return response is Empty 
            ? Results.Ok(response) 
            : Results.Ok();
    }

    protected virtual void Configure()
        => WithRoute(string.Empty);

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
        

    public void WithConfiguration(Action<MinimalEndpointOptions> options)
        => options?.Invoke(Options);

    private string GetDefaultRoute()
    {
        var endpoint = GetType();
        var splitFlags = StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries;
        var tagName = endpoint.Namespace?.Split('.', splitFlags).LastOrDefault();
        var endpointName = endpoint.Name.Replace(EndpointPrefix, string.Empty, StringComparison.InvariantCultureIgnoreCase);
        return string.Format("{0}{1}{0}{2}", FallbackRoute, tagName, endpointName);
    }

    protected abstract Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken);
}


