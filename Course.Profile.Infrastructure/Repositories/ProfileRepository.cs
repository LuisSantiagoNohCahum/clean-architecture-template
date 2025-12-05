namespace Course.Profile.Infrastructure.Repositories;

using Profile = Domain.Models.Profile;

public sealed class ProfileRepository(IServiceProvider serviceProvider)
    : Repository<Profile, Guid>(serviceProvider), IProfileRepository;


