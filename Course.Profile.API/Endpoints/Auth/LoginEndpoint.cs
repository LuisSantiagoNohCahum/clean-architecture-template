using Course.Profile.Domain.Requests.Auth;
using Course.Profile.Domain.Responses.Auth;

namespace Course.Profile.API.Endpoints.Auth;

public sealed class LoginEndpoint(IAuthService authService): MinimalEndpoint<LoginRequest, AuthTokensResponse>
{
    protected override void Configure()
    {
        WithRoute("/Auth/Login");
        WithMethod(MinimalHttpMethod.Post);
        WithConfiguration(o => 
        {
            o.Configurations = (e) =>
                e.WithDescription("Permite iniciar sesión y obtener los tokens de autenticación.");
        });
    }

    protected override async Task<AuthTokensResponse> HandleAsync(LoginRequest request, CancellationToken cancellationToken)
        => await authService.LoginAsync(request, cancellationToken);
}