using Microsoft.EntityFrameworkCore.Query;

namespace Course.Profile.Application.Interfaces.Repositories;

public interface IRepositoryCommands<TModel, TKey> where TModel : class
{
    Task<int> InsertAsync(TModel model, CancellationToken cancellationToken);
    Task<int> BulkInsertAsync(IEnumerable<TModel> models, bool truncateAndInsert, CancellationToken cancellationToken);
    Task<TKey> UpdateAsync(TModel model, CancellationToken cancellationToken);
    Task<int> BulkUpdateAsync(IEnumerable<TModel> models, CancellationToken cancellationToken);
    
    /// <summary>
    /// Updates a many entities in the database with the given predicate filter and the set property definition.
    /// </summary>
    /// <param name="predicate">The predicate filter.</param>
    /// <param name="setPropertyCalls">A collection of set property statements specifying properties to update.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
    /// <returns></returns>
    /// <remarks>
    /// This approach skip the entity change tracking and executes the update operation directly in database.
    /// </remarks>
    Task<int> BulkUpdateAsync(Expression<Func<TModel, bool>> predicate, Expression<Func<SetPropertyCalls<TModel>,SetPropertyCalls<TModel>>> setPropertyCalls, CancellationToken cancellationToken);
    Task<int> DeleteAsync(TKey id, CancellationToken cancellationToken);
    Task<int> DeleteAsync(TModel model, CancellationToken cancellationToken);
    Task<int> BulkDeleteAsync(Expression<Func<TModel, bool>> predicate, CancellationToken cancellationToken);
    Task<int> BulkDeleteAsync(IEnumerable<TModel> models, CancellationToken cancellationToken);
    Task<int> BulkMergeAsync(IEnumerable<TModel> models, CancellationToken cancellationToken);
}