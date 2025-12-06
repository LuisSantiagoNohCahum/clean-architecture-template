
namespace Course.Profile.API.Endpoints;

public class WithoutRequestEndpoint : MinimalEndpoint.WithoutRequest<string>
{
    protected override void Configure()
        => WithRoute("/Without/Request");

    protected override async Task<string> HandleAsync(CancellationToken ct)
        => await Task.FromResult("Hello world");
}

