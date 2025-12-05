namespace Course.Profile.Infrastructure.Repositories;

public sealed class UserRepository(IServiceProvider provider) 
    : Repository<User>(provider), IUserRepository;