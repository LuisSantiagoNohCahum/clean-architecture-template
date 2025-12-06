namespace Course.Profile.API.Endpoints.Users;

public sealed class RemoveTokensEndpoint(IAuthService authService) : MinimalEndpoint<int, bool>
{
    protected override void Configure()
    {
        WithRoute("/Users/{id:int}/RemoveTokens");
        WithMethod(MinimalHttpMethod.Delete);
        WithConfiguration(o =>
            {
                o.AllowRequestDocs = false;
                o.Configurations = (e) =>
                    e.WithDescription("Permite remover todos los tokens de actualización del usuario.")
                     .RequireAuthorization();
            });
    }

    protected override async Task<bool> HandleAsync(int id, CancellationToken cancellationToken)
        => await authService.RemoveTokensAsync(id, cancellationToken);
}

