using Course.Profile.Domain.Requests.User;

namespace Course.Profile.API.Endpoints.Users;


public sealed record RegisterRequest2([FromBody] RegisterRequest Body);

public sealed class RegisterEndpoint(IUserService userService): MinimalEndpoint<RegisterRequest2, string>
{
    protected override bool AllowRequestDocs => true;
    protected override void Configure()
    {
        WithRoute("/Users/Register");
        WithMethod(MinimalHttpMethod.Post);
        WithConfiguration(e => e
                .WithDescription("Permite registrar un nuevo usuario.")
                .RequireAuthorization());
    }

    protected override async Task<string> HandleAsync(RegisterRequest2 request, CancellationToken cancellationToken)
        => await userService.RegisterAsync(request.Body, cancellationToken);
}

