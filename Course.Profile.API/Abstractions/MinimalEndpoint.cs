using System.Linq.Expressions;
using System.Reflection;
using Course.Profile.API.Extensions;

namespace Course.Profile.API.Abstractions;

public abstract class MinimalEndpoint: IEndpoint
{
    private const string FallbackRoute = "/";
    private MinimalHttpMethod _httpMethod = MinimalHttpMethod.Get;
    private string _route = "/";
    private string[] _routeParts = [ ];
    private Action<RouteHandlerBuilder> _configurations;

    public void MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        Configure();

        var handler = GetType().GetMethods()
            .Where(m => 
                m.Name.StartsWith("Handle", StringComparison.InvariantCultureIgnoreCase) && 
                m.GetCustomAttribute<HandleMethod>() is not null
            )
            .FirstOrDefault();

        var delegateHandler = handler?.CreateDelegate(this) 
            ?? throw new NotImplementedException($"Handle method is not defined in the current {GetType().Name} instance.");

        var endpoint = _httpMethod switch
        {
            MinimalHttpMethod.Get => routeBuilder.MapGet(_route, delegateHandler),
            MinimalHttpMethod.Post => routeBuilder.MapPost(_route, delegateHandler),
            MinimalHttpMethod.Put => routeBuilder.MapPut(_route, delegateHandler),
            MinimalHttpMethod.Delete => routeBuilder.MapDelete(_route, delegateHandler),
            MinimalHttpMethod.Patch => routeBuilder.MapPatch(_route, delegateHandler),
            MinimalHttpMethod.Options => routeBuilder.MapMethods(_route, ["OPTIONS"], delegateHandler),
            MinimalHttpMethod.Head => routeBuilder.MapMethods(_route, ["HEAD"], delegateHandler),
            _ => throw new NotImplementedException()
        };
        
        if (_routeParts.Length > 0)
            endpoint.WithTags(_routeParts);
        
        _configurations?.Invoke(endpoint);
    }

    protected virtual void Configure()
    {
        WithRoute(string.Empty)
            .WithMethod(MinimalHttpMethod.Get)
            .WithConfiguration(null);
    }

    public MinimalEndpoint WithRoute(string route)
    {
        var fixedRoute = string.IsNullOrWhiteSpace(route)
            ? string.Format("{0}{1}{0}{2}", FallbackRoute, 
                GetType().Namespace?.Split('.', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Last(), 
                GetType().Name.Replace("endpoint", string.Empty, StringComparison.InvariantCultureIgnoreCase))
            : route.StartsWith(FallbackRoute) ? route : FallbackRoute + route;

        var splitRoute = fixedRoute.Split('/', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        _route = fixedRoute;
        if (splitRoute.Length > 1)
            _routeParts = [splitRoute[0]];
        
        return this; 
    }
    
    public MinimalEndpoint WithMethod(MinimalHttpMethod httpMethod)
    {
        _httpMethod = httpMethod;
        return  this;
    }

    public MinimalEndpoint WithConfiguration(Action<RouteHandlerBuilder> configurations)
    {
        _configurations = configurations;
        return this;
    }
}