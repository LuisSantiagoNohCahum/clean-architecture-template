namespace Course.Profile.Domain.Responses.Auth;

public sealed class AuthTokensResponse
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}

