using Course.Profile.Domain.Abstractions;

namespace Course.Profile.Application.Interfaces.Repositories;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    IRepository<TModel, TKey> Repository<TModel, TKey>() where TModel : Entity<TKey>;
}