using Course.Profile.Domain.Requests.Auth;
using Course.Profile.Domain.Responses.Auth;

namespace Course.Profile.API.Endpoints.Auth;

public sealed class RenewTokensEndpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        return routeBuilder.MapPost("/Auth/RenewTokens", HandleAsync)
            .WithTags(EndpointTags.Auth)
            .WithDescription("Permite renovar los tokens de acceso mediante un token de actualizacón.")
            .Accepts<RenewTokensRequest>(CommonConstants.ApplicationJson)
            .Produces<Response<AuthTokensResponse>>(StatusCodes.Status200OK);
    }

    private async Task<IResult> HandleAsync(RenewTokensRequest request, IAuthService authService, CancellationToken cancellationToken)
    {
        var response = await authService.RenewTokensAsync(request, cancellationToken);
        return Results.Ok(response);
    }
}

