namespace Course.Profile.Domain.Requests.Auth;

public sealed class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
    public bool KeepSessionAlive { get; set; }
}

