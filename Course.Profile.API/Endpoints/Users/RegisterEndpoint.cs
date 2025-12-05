using Course.Profile.API.Abstractions;
using Course.Profile.Domain.Constants;
using Course.Profile.Domain;
using Microsoft.AspNetCore.Mvc;
using Course.Profile.Domain.Requests.User;
using Course.Profile.Application.Interfaces;

namespace Course.Profile.API.Endpoints.Users
{
    public class RegisterEndpoint : IEndpoint
    {
        public RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
            => routeBuilder.MapPost("/Users/Register", HandleAsync)
            .WithTags("Users")
            .WithDescription("Register new user.")
            .Accepts<RegisterRequest>(CommonConstants.ApplicationJson)
            .Produces<Response<string>>(StatusCodes.Status200OK)
            .RequireAuthorization();

        private async Task<IResult> HandleAsync([FromBody] RegisterRequest request, IUserService userService, CancellationToken cancellationToken)
        {
            var response = await userService.RegisterAsync(request, cancellationToken);
            return Results.Ok(response);
        }
    }
}
