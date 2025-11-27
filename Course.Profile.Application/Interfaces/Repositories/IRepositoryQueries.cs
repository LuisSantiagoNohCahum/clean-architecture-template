namespace Course.Profile.Application.Interfaces.Repositories;

public interface IRepositoryQueries<TModel, in TKey> where TModel : class
{
    Task<TModel> Get(TKey id);
    Task<TModel> Get(Expression<Func<TModel, bool>> predicate);
    Task<IEnumerable<TModel>> GetAll();
    Task<IEnumerable<TModel>> GetAll(Expression<Func<TModel, bool>> predicate);
    Task<IEnumerable<TModel>> GetAll(Expression<Func<TModel, bool>> predicate, int pageNumber, int pageSize);
    Task<bool> Any(Expression<Func<TModel, bool>> predicate);
}