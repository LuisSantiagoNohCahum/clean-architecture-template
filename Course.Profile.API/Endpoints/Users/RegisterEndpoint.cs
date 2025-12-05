using Course.Profile.Domain.Requests.User;

namespace Course.Profile.API.Endpoints.Users;

public sealed class RegisterEndpoint(IUserService userService): MinimalEndpoint<RegisterRequest, string>
{
    protected override void Configure()
    {
        WithRoute("/Users/Register");
        WithMethod(MinimalHttpMethod.Post);
        WithConfiguration(o =>
        {
            o.Configurations = (e) => e
                .WithDescription("Permite registrar un nuevo usuario.")
                .RequireAuthorization();
        });
    }

    protected override async Task<string> HandleAsync(RegisterRequest request, CancellationToken cancellationToken)
        => await userService.RegisterAsync(request, cancellationToken);
}

