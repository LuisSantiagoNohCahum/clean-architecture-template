namespace Course.Profile.API.Endpoints;

public sealed record WithoutRequest(int Id, [FromQuery] int Take);
public sealed class WithoutResponseEndpoint : MinimalEndpoint.WithoutResponse<WithoutRequest>
{
    protected override bool AllowRequestDocs => false;

    protected override void Configure()
        => WithRoute("/Without/Response/{id}");

    protected override async Task HandleAsync(WithoutRequest request, CancellationToken ct)
    {
        Console.WriteLine($"Imprimiendo {request.Id}");
        await Task.Delay(3000);
    }
}

