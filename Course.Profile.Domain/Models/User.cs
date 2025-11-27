using Course.Profile.Domain.Abstractions;

namespace Course.Profile.Domain.Models;

public class User: Entity<int>
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public bool IsActive { get; set; }
    public bool EnableTwoFactorAuth { get; set; }
    public Profile Profile { get; set; }
}