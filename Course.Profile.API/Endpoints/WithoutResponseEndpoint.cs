namespace Course.Profile.API.Endpoints;

public sealed class WithoutResponseEndpoint : MinimalEndpoint.WithoutResponse<int>
{
    protected override bool AllowRequestDocs => false;

    protected override void Configure()
        => WithRoute("/Without/Response/{request:int}");

    protected override async Task HandleAsync([FromRoute]int request, CancellationToken ct)
    {
        Console.WriteLine($"Imprimiendo {request}");
        await Task.Delay(3000);
    }
}

