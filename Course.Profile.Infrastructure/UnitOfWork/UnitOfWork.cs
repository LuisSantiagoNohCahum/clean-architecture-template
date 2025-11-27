using System.Collections;
using Course.Profile.Application.Interfaces.Repositories;
using Course.Profile.Infrastructure.Abstractions;

namespace Course.Profile.Infrastructure.UnitOfWork;

public class UnitOfWork(ApplicationDbContext dbContext) : IUnitOfWork, IDisposable, IAsyncDisposable
{
    private readonly Hashtable _repositories = new();

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await dbContext.SaveChangesAsync(cancellationToken);
    
    public IRepository<TModel, TKey> Repository<TModel, TKey>() where TModel : Entity<TKey>
    {
        var key = typeof(TModel).Name;
        
        if (_repositories.ContainsKey(key))
            return  (IRepository<TModel, TKey>) _repositories[key];
        
        var repository = Activator.CreateInstance<RepositoryInternal<TModel, TKey>>();
        _repositories.Add(key, repository);
        return repository;
    }

    public void Dispose()
    {
        dbContext?.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        if (dbContext != null) await dbContext.DisposeAsync();
    }
}