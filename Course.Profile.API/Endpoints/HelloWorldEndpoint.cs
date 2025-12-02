using Course.Profile.API.Abstractions;

namespace Course.Profile.API.Endpoints;

public class HelloWorldEndpoint: IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder routeBuilder)
        => routeBuilder.MapGet("/", () => "Hello World!");
}