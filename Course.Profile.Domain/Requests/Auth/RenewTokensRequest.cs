namespace Course.Profile.Domain.Requests.Auth;

public sealed class RenewTokensRequest
{
    public string RefreshToken { get; set; }
}

