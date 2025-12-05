namespace Course.Profile.Infrastructure.Repositories;

public sealed class RefreshTokenRepository(IServiceProvider serviceProvider)
    : Repository<RefreshToken>(serviceProvider), IRefreshTokenRepository;

