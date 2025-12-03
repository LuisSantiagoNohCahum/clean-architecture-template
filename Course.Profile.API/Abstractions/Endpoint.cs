namespace Course.Profile.API.Abstractions;

public sealed record Empty();

public abstract class Endpoint<TRequest, TResponse>: IEndpoint<TRequest, TResponse>
{
    private const string FallbackRoute = "/";
    private HttpMethod _httpMethod = HttpMethod.Get;
    private string _route = "/";
    private string[] _routeParts = [ ];
    private Action<RouteHandlerBuilder> _configurations;
    private Func<TResponse, IResult> _result;

    public void MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        Configure();
        var endpoint = _httpMethod switch
        {
            HttpMethod.Get => routeBuilder.MapGet(_route, Execute),
            HttpMethod.Post => routeBuilder.MapPost(_route, Execute),
            HttpMethod.Put => routeBuilder.MapPut(_route, Execute),
            HttpMethod.Delete => routeBuilder.MapDelete(_route, Execute),
            HttpMethod.Patch => routeBuilder.MapPatch(_route, Execute),
            HttpMethod.Options => routeBuilder.MapMethods(_route, ["OPTIONS"], Execute),
            HttpMethod.Head => routeBuilder.MapMethods(_route, ["HEAD"], Execute),
            _ => throw new NotImplementedException()
        };
        
        if (_routeParts.Length > 0)
            endpoint.WithTags(_routeParts);
        
        _configurations?.Invoke(endpoint);
    }

    private async Task<IResult> Execute(TRequest request, CancellationToken cancellationToken)
    {
        var response = await HandleAsync(request, cancellationToken);
        return _result is null ? Results.Ok(response) : _result.Invoke(response);
    }

    protected virtual void Configure()
    {
        WithRoute(string.Empty)
            .WithMethod(HttpMethod.Get)
            .WithConfiguration(null);
    }

    public Endpoint<TRequest, TResponse> WithRoute(string route)
    {
        var fixedRoute = string.IsNullOrWhiteSpace(route)
            ? string.Format("{0}{1}{0}{2}", FallbackRoute, GetType().Namespace?.Split('.', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Last(), GetType().Name.Replace("endpoint", string.Empty, StringComparison.InvariantCultureIgnoreCase))
            : route.StartsWith(FallbackRoute) ? route : FallbackRoute + route;

        var splitRoute = fixedRoute.Split('/', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        _route = fixedRoute;
        if (splitRoute.Length > 1)
            _routeParts = [splitRoute[0]];
        
        return this; 
    }
    
    public Endpoint<TRequest, TResponse> WithMethod(HttpMethod httpMethod)
    {
        _httpMethod = httpMethod;
        return  this;
    }

    public Endpoint<TRequest, TResponse> WithConfiguration(Action<RouteHandlerBuilder> configurations)
    {
        _configurations = configurations;
        return this;
    }

    protected void SendResult(Func<TResponse, IResult> result)
        => _result = result;

    public abstract Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken);
}

public abstract class EndpointWithoutResponse<TRequest> : Endpoint<TRequest, Empty>
{
    public abstract Task HandleAsync(CancellationToken cancellationToken);
    public sealed override async Task<Empty> HandleAsync(TRequest request, CancellationToken cancellationToken)
    {
        await HandleAsync(cancellationToken);
        return new();
    }
}

public abstract class EndpointWithoutRequest<TResponse> : Endpoint<Empty, TResponse>
{
    public abstract Task<TResponse> HandleAsync(CancellationToken cancellationToken);

    public sealed override async Task<TResponse> HandleAsync(Empty _, CancellationToken cancellationToken)
        => await HandleAsync(cancellationToken);
}

public abstract class Endpoint: Endpoint<Empty, Empty>
{
    public abstract Task HandleAsync(CancellationToken cancellationToken);
    public sealed override async Task<Empty> HandleAsync(Empty request, CancellationToken cancellationToken)
    {
        await HandleAsync(cancellationToken);
        return new();
    }
}