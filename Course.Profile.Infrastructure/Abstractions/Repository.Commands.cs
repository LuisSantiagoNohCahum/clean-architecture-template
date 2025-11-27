using System.Linq.Expressions;

namespace Course.Profile.Infrastructure.Abstractions;

public abstract partial class Repository<TModel, TKey>
{
    public Task<int> Insert(TModel model)
    {
        throw new NotImplementedException();
    }

    public Task<int> BulkInsert(IEnumerable<TModel> models)
    {
        throw new NotImplementedException();
    }

    public Task<int> Update(TModel model)
    {
        throw new NotImplementedException();
    }

    public Task<int> BulkUpdate(IEnumerable<TModel> models)
    {
        throw new NotImplementedException();
    }

    public Task<int> BulkUpdate(TModel model, Expression<Func<TModel, bool>> predicate)
    {
        throw new NotImplementedException();
    }

    public Task<int> Delete(TKey id)
    {
        throw new NotImplementedException();
    }

    public Task<int> Delete(TModel model)
    {
        throw new NotImplementedException();
    }

    public Task<int> BulkDelete(Expression<Func<TModel, bool>> predicate)
    {
        throw new NotImplementedException();
    }

    public Task<int> BulkMerge(IEnumerable<TModel> models)
    {
        throw new NotImplementedException();
    }
}