namespace Course.Profile.API.Endpoints.Users;

public sealed class RemoveTokensEndpoint(IAuthService authService) : MinimalEndpoint<int, bool>
{
    protected override bool AllowRequestDocs => false;

    protected override void Configure()
    {
        WithRoute("/Users/{request:int}/RemoveTokens");
        WithMethod(MinimalHttpMethod.Delete);
        WithConfiguration(e => e
            .WithDescription("Permite remover todos los tokens de actualización del usuario.")
            .RequireAuthorization());
    }

    protected override async Task<bool> HandleAsync(int request, CancellationToken cancellationToken)
        => await authService.RemoveTokensAsync(request, cancellationToken);
}

