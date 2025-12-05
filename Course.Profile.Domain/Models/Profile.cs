using Course.Profile.Domain.Abstractions;

namespace Course.Profile.Domain.Models;

public class Profile: Entity<Guid>
{
    #region Fields
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime BornDate { get; set; }
    public string Phone { get; set; }
    public byte[] Photo { get; set; }
    #endregion

    #region References
    public int UserId { get; set; }
    public User User { get; set; }
    #endregion
}