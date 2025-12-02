using Course.Profile.API.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Course.Profile.API.Endpoints.Auth;

public class LoginEndpoint: IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder routeBuilder)
        => routeBuilder.MapPost("/Login", Handle).WithTags("Auth");
    
    private async Task<IResult> Handle ([FromBody] Domain.Dtos.CreateTokenDto request, Application.Interfaces.ITokenService tokenService)
    {
        var token = await tokenService.Create(request);
        return Results.Ok(new { token });
    }
}