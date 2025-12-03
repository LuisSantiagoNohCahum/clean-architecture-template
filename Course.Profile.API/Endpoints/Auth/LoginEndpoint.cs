
using Course.Profile.API.Abstractions;
using Course.Profile.Application.Interfaces;
using Course.Profile.Domain.Dtos;
using HttpMethod = Course.Profile.API.Abstractions.HttpMethod;

namespace Course.Profile.API.Endpoints.Auth;

public sealed class LoginEndpoint: MinimalEndpoint
{
    protected override void Configure()
        => WithRoute("/Auth/Login")
        .WithMethod(HttpMethod.Post);

    [HandleMethod]
    public async Task<IResult> HandleAsync(CreateTokenDto request, ITokenService tokenService, CancellationToken cancellationToken)
    {
        var token = await tokenService.Create(request);
        return Results.Ok(new { token });
    }
}