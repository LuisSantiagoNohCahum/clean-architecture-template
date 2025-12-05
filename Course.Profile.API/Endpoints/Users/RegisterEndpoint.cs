using Course.Profile.Domain.Requests.User;

namespace Course.Profile.API.Endpoints.Users;

public sealed class RegisterEndpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        return routeBuilder.MapPost("/Users/Register", HandleAsync)
            .WithTags(EndpointTags.Users)
            .WithDescription("Permite registrar un nuevo usuario.")
            .Accepts<RegisterRequest>(CommonConstants.ApplicationJson)
            .Produces<Response<string>>(StatusCodes.Status200OK)
            .RequireAuthorization();
    }

    private async Task<IResult> HandleAsync([FromBody] RegisterRequest request, IUserService userService, CancellationToken cancellationToken)
    {
        var response = await userService.RegisterAsync(request, cancellationToken);
        return Results.Ok(response);
    }
}

