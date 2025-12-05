using Course.Profile.Domain.Requests.Auth;
using Course.Profile.Domain.Responses.Auth;

namespace Course.Profile.API.Endpoints.Auth;

public sealed class LoginEndpoint: IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        return routeBuilder.MapPost("/Auth/Login", HandleAsync)
            .WithTags(EndpointTags.Auth)
            .WithDescription("Permite iniciar sesión y obtener los tokens de autenticación.")
            .Accepts<LoginRequest>(CommonConstants.ApplicationJson)
            .Produces<Response<AuthTokensResponse>>(StatusCodes.Status200OK);
    }

    private async Task<IResult> HandleAsync([FromBody] LoginRequest request, IAuthService authService, CancellationToken cancellationToken)
    {
        var response = await authService.LoginAsync(request, cancellationToken);
        return Results.Ok(response);
    }
}