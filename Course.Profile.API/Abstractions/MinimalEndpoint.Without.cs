namespace Course.Profile.API.Abstractions;

public abstract class MinimalEndpoint : MinimalEndpoint<Empty, Empty>
{
    protected abstract Task HandleAsync(CancellationToken ct);

    protected sealed override async Task<Empty> HandleAsync(Empty _, CancellationToken cancellationToken)
    {
        await HandleAsync(cancellationToken);
        return new();
    }

    public abstract class WithoutRequest<TResponse> : MinimalEndpoint<Empty, TResponse>
    {
        protected abstract Task<TResponse> ExecuteAsync(CancellationToken ct);

        protected sealed override async Task<TResponse> HandleAsync(Empty _, CancellationToken cancellationToken)
            => await ExecuteAsync(cancellationToken);
    }

    public abstract class WithoutResponse<TRequest> : MinimalEndpoint<TRequest, Empty>
    {
        protected abstract Task ExecuteAsync(TRequest request, CancellationToken ct);

        protected sealed override async Task<Empty> HandleAsync(TRequest request, CancellationToken cancellationToken)
        {
            await ExecuteAsync(request, cancellationToken);
            return new();
        }
    }
}

