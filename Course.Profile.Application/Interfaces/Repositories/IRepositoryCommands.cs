namespace Course.Profile.Application.Interfaces.Repositories;

public interface IRepositoryCommands<TModel, in TKey> where TModel : class
{
    Task<int> Insert(TModel model);
    Task<int> BulkInsert(IEnumerable<TModel> models);
    Task<int> Update(TModel model);
    Task<int> BulkUpdate(IEnumerable<TModel> models);
    Task<int> BulkUpdate(TModel model, Expression<Func<TModel, bool>> predicate);
    Task<int> Delete(TKey id);
    Task<int> Delete(TModel model);
    Task<int> BulkDelete(Expression<Func<TModel, bool>> predicate);
    Task<int> BulkMerge(IEnumerable<TModel> models);
}