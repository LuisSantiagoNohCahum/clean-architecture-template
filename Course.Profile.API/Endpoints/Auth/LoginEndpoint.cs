using Course.Profile.API.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Course.Profile.Domain.Requests.Auth;
using Course.Profile.Application.Interfaces;
using Course.Profile.Domain.Responses.Auth;
using System.Net.Mime;
using Course.Profile.API.Common;

namespace Course.Profile.API.Endpoints.Auth;

public class LoginEndpoint: IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        => routeBuilder.MapPost("Auth/Login", HandleAsync)
        .WithTags("Auth")
        .WithSummary("User Login")
        .AddEndpointFilter<FluentValidatorFilter>()
        .Accepts<LoginRequest>("application/json")
        .Produces<LoginResponse>(StatusCodes.Status200OK);

    private async Task<IResult> HandleAsync([FromBody] LoginRequest request, IAuthService authService, CancellationToken cancellationToken)
    {
        var response = await authService.LoginAsync(request, cancellationToken);
        return Results.Ok(response);
    }
}