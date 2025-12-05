namespace Course.Profile.API.Common;

public sealed class MinimalEndpointOptions
{
    public bool AllowRequestDocs { get; set; } = true;
    public bool AllowResponseDocs { get; set; } = true;
    public Func<RouteHandlerBuilder, RouteHandlerBuilder> Configurations { get; set; }
}


