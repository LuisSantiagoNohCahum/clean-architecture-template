namespace Course.Profile.API.Abstractions;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder routeBuilder);
}

public interface IEndpoint<TRequest, TResponse> : IEndpoint
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken ct);
}