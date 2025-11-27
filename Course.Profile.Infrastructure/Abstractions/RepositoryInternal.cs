namespace Course.Profile.Infrastructure.Abstractions;

internal class RepositoryInternal<TModel, TKey>(IServiceProvider serviceProvider)
    : Repository<TModel, TKey>(serviceProvider, false)
    where TModel : Entity<TKey>;