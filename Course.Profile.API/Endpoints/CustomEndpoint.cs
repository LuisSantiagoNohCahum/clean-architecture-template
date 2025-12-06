
namespace Course.Profile.API.Endpoints;

public class CustomEndpoint : MinimalEndpoint.WithoutRequest<string>
{
    protected override void Configure()
        => WithRoute("/Custom");

    protected override async Task<string> HandleAsync(CancellationToken cancellationToken)
        => await Task.FromResult("Hello world");
}
