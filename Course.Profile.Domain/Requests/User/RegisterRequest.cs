namespace Course.Profile.Domain.Requests.User;

public sealed class RegisterRequest
{
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public bool IsGuest { get; set; }
    public bool Enable2FA { get; set; }
}

