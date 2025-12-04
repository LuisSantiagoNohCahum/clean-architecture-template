namespace Course.Profile.API.Abstractions;

public interface IEndpoint
{
    RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder);
}