namespace Course.Profile.API.Endpoints;

public class CustomEndpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        return routeBuilder.MapGet("/Custom", async (Empty _) => await Task.FromResult(""));
    }
}
