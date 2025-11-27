namespace Course.Profile.Application.Interfaces.Repositories;

public interface IRepositoryQueries<TModel, in TKey> where TModel : class
{
    Task<TModel> GetAsync(TKey id, CancellationToken cancellationToken);
    Task<TModel> GetAsync(Expression<Func<TModel, bool>> predicate, CancellationToken cancellationToken);
    Task<IEnumerable<TModel>> GetAllAsync(CancellationToken cancellationToken);
    Task<IEnumerable<TModel>> GetAllAsync(Expression<Func<TModel, bool>> predicate, CancellationToken cancellationToken);
    Task<IEnumerable<TModel>> GetAllAsync(Expression<Func<TModel, bool>> predicate, int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<bool> AnyAsync(Expression<Func<TModel, bool>> predicate, CancellationToken cancellationToken);
}