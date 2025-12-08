namespace Course.Profile.API.Endpoints.Users;

public sealed record RemoveTokensRequest([FromRoute] int UserId);
public sealed class RemoveTokensEndpoint(IAuthService authService) : MinimalEndpoint<RemoveTokensRequest, bool>
{
    protected override bool AllowRequestDocs => false;

    protected override void Configure()
    {
        WithRoute("/Users/{userId}/RemoveTokens");
        WithMethod(MinimalHttpMethod.Delete);
        WithConfiguration(e => e
            .WithDescription("Permite remover todos los tokens de actualización del usuario.")
            .RequireAuthorization());
    }

    protected override async Task<bool> HandleAsync(RemoveTokensRequest request, CancellationToken cancellationToken)
        => await authService.RemoveTokensAsync(request.UserId, cancellationToken);
}

