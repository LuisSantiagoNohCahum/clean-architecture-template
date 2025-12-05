using Course.Profile.Domain.Abstractions;

namespace Course.Profile.Domain.Models;

public class RefreshToken: Entity
{
    #region Fields
    public string Token { get; set; }
    public DateTime ExpiresOn { get; set; }
    #endregion

    #region References
    public int UserId { get; set; }
    public User User { get; set; }
    #endregion
}
