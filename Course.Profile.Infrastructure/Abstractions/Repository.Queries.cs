using System.Linq.Expressions;

namespace Course.Profile.Infrastructure.Abstractions;

public abstract partial class Repository<TModel, TKey>
{
    public Task<TModel> Get(TKey id)
    {
        throw new NotImplementedException();
    }

    public Task<TModel> Get(Expression<Func<TModel, bool>> predicate)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<TModel>> GetAll()
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<TModel>> GetAll(Expression<Func<TModel, bool>> predicate)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<TModel>> GetAll(Expression<Func<TModel, bool>> predicate, int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Any(Expression<Func<TModel, bool>> predicate)
    {
        throw new NotImplementedException();
    }
}