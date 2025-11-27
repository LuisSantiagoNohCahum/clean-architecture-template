using Course.Profile.Domain.Abstractions;

namespace Course.Profile.Domain.Models;

public class Profile: Entity<Guid>
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime BornDate { get; set; }
    public string Phone { get; set; }
    public byte[] Photo { get; set; }

    public int UserId { get; set; }
    public User User { get; set; }
}