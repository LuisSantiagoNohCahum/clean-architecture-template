using Course.Profile.Domain.Requests.Auth;
using Course.Profile.Domain.Responses.Auth;

namespace Course.Profile.API.Endpoints.Auth;

public sealed class RenewTokensEndpoint(IAuthService authService): MinimalEndpoint<RenewTokensRequest, AuthTokensResponse>
{
    protected override void Configure()
    {
        WithRoute("/Auth/RenewTokens");
        WithMethod(MinimalHttpMethod.Post);
        WithConfiguration(o =>
            o.Configurations = (e) =>
                e.WithDescription("Permite renovar los tokens de acceso mediante un token de actualizacón."));
    }

    protected override async Task<AuthTokensResponse> HandleAsync(RenewTokensRequest request, CancellationToken cancellationToken)
        => await authService.RenewTokensAsync(request, cancellationToken);
}

