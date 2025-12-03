using Course.Profile.API.Abstractions;
using Course.Profile.Application.Interfaces;
using Course.Profile.Domain.Dtos;
using Microsoft.AspNetCore.Mvc;
using HttpMethod = Course.Profile.API.Abstractions.HttpMethod;

namespace Course.Profile.API.Endpoints.Auth;

public sealed class LoginEndpoint(ITokenService tokenService): Endpoint<CreateTokenDto, dynamic>
{
    protected override void Configure()
    {
        WithRoute("/Auth/Login").
        WithMethod(HttpMethod.Post);
    }

    public override async Task<dynamic> HandleAsync(CreateTokenDto request, CancellationToken cancellationToken)
    {
        var token = await tokenService.Create(request);

        return new { token };
    }
}