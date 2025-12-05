namespace Course.Profile.API.Endpoints.Users;

public sealed class RemoveTokensEndpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        return routeBuilder.MapDelete("/Users/{id:int}/RemoveTokens", HandleAsync)
            .WithTags(EndpointTags.Users)
            .WithDescription("Permite remover todos los tokens de actualización del usuario.")
            .Produces<bool>(StatusCodes.Status200OK)
            .RequireAuthorization();
    }

    private async Task<IResult> HandleAsync(int id, IAuthService authService, CancellationToken cancellationToken)
    {
        bool response = await authService.RemoveTokensAsync(id, cancellationToken);
        return Results.Ok(response);
    }
}

