using Course.Profile.Application.Interfaces.Repositories;
using Course.Profile.Infrastructure.Abstractions;

namespace Course.Profile.Infrastructure.Repositories;

public class UserRepository(IServiceProvider provider) : Repository<User, int>(provider), IUserRepository
{
    public async Task<int> CreateUserAndRoles()
    {
        DbContext.Users.Add(new User());
        await SaveChangesAsync(CancellationToken.None);
        return await Task.FromResult(0);
    }
}