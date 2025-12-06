namespace Course.Profile.API.Abstractions;

public abstract class MinimalEndpoint<TRequest, TResponse> : EndpointBase
{
    protected virtual bool AllowRequestDocs => true;
    protected virtual bool AllowResponseDocs => true;
    protected sealed override Delegate ExecuteDelegate => ExecuteAsync;

    public sealed override RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        var endpoint = base.MapEndpoint(routeBuilder);

        if(AllowRequestDocs)
            endpoint.Accepts<TRequest>(CommonConstants.ApplicationJson);

        if(AllowResponseDocs)
            endpoint.Produces<TResponse>(StatusCodes.Status200OK);

        return Configurations is null ? endpoint : Configurations.Invoke(endpoint);
    }

    // [AsParameters] TRequest
    private async Task<IResult> ExecuteAsync(TRequest request, CancellationToken cancellationToken)
    { 
        var response = await HandleAsync(request, cancellationToken);
        return Results.Ok(response);
    }

    protected abstract Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken);
}

public abstract class MinimalEndpoint: EndpointBase
{
    protected sealed override Delegate ExecuteDelegate => ExecuteAsync;
    public sealed override RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
    {
        var endpoint = base.MapEndpoint(routeBuilder);
        return Configurations is null ? endpoint : Configurations.Invoke(endpoint);
    }

    private async Task<IResult> ExecuteAsync(CancellationToken cancellationToken)
    {
        await HandleAsync(cancellationToken);
        return Results.Ok();
    }

    protected abstract Task HandleAsync(CancellationToken cancellationToken);

    public abstract class WithoutRequest<TResponse> : EndpointBase
    {
        protected virtual bool AllowResponseDocs => true;
        protected sealed override Delegate ExecuteDelegate => ExecuteAsync;

        public sealed override RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            var endpoint = base.MapEndpoint(routeBuilder);
            if (AllowResponseDocs) 
                endpoint.Produces<TResponse>(StatusCodes.Status200OK);
            return Configurations is null ? endpoint : Configurations.Invoke(endpoint);
        }

        private async Task<IResult> ExecuteAsync(CancellationToken cancellationToken)
        {
            var response = await HandleAsync(cancellationToken);
            return Results.Ok(response);
        }

        protected abstract Task<TResponse> HandleAsync(CancellationToken cancellationToken);
    }

    public abstract class WithoutResponse<TRequest> : EndpointBase
    {
        protected virtual bool AllowRequestDocs => true;
        protected sealed override Delegate ExecuteDelegate => ExecuteAsync;

        public sealed override RouteHandlerBuilder MapEndpoint(IEndpointRouteBuilder routeBuilder)
        {
            var endpoint = base.MapEndpoint(routeBuilder);
            if(AllowRequestDocs)
                endpoint.Accepts<TRequest>(CommonConstants.ApplicationJson);
            return Configurations is null ? endpoint : Configurations.Invoke(endpoint);
        }

        private async Task<IResult> ExecuteAsync(TRequest request, CancellationToken cancellationToken)
        {
            await HandleAsync(request, cancellationToken);
            return Results.Ok();
        }

        protected abstract Task HandleAsync(TRequest request, CancellationToken cancellationToken);
    }
}


