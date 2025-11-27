using Course.Profile.Application.Interfaces.Repositories;
using Course.Profile.Infrastructure.Abstractions;

namespace Course.Profile.Infrastructure.Repositories;

public class ProfileRepository(IServiceProvider serviceProvider)
    : Repository<Domain.Models.Profile, Guid>(serviceProvider), IProfileRepository;