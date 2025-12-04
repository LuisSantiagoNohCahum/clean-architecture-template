using Course.Profile.API.Abstractions;

namespace Course.Profile.API.Endpoints;

public class HelloWorldEndpoint: IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        => routeBuilder.MapGet("/", () => "Hello World!");
}