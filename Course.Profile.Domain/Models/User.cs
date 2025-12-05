using Course.Profile.Domain.Abstractions;

namespace Course.Profile.Domain.Models;

public class User: Entity
{
    #region Fields
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public bool IsActive { get; set; }
    public bool EnableTwoFactorAuth { get; set; }
    #endregion

    #region Bidirectional Reference
    public Profile Profile { get; set; }
    #endregion  
}