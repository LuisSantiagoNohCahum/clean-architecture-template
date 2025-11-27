using System.Linq.Expressions;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore.Query;

namespace Course.Profile.Infrastructure.Abstractions;

public abstract partial class Repository<TModel, TKey>
{
    /// <inheritdoc/>
    public async Task<int> InsertAsync(TModel model, CancellationToken cancellationToken)
    {
        await DbTable.AddAsync(model, cancellationToken);
        return await SaveChangesAsync(cancellationToken);
    }

    public async Task<int> BulkInsertAsync(IEnumerable<TModel> models, bool truncateAndInsert, CancellationToken cancellationToken)
    {
        var entities = models.ToList();
        if (truncateAndInsert)
            await DbContext.TruncateAsync<TModel>(cancellationToken: cancellationToken);
        await DbContext.BulkInsertAsync(entities , cancellationToken: cancellationToken);
        return await SaveChangesAsync(cancellationToken);
    }

    public async Task<TKey> UpdateAsync(TModel model, CancellationToken cancellationToken)
    {
        DbContext.Entry(model).State = EntityState.Modified;
        await SaveChangesAsync(cancellationToken);
        return model.Id;
    }

    public async Task<int> BulkUpdateAsync(IEnumerable<TModel> models, CancellationToken cancellationToken)
    {
        var entities = models.ToList();
        await DbContext.BulkUpdateAsync(entities, cancellationToken: cancellationToken);
        return await SaveChangesAsync(cancellationToken); // TODO. BulkSaveChanges
    }
    
    /// <inheritdoc/>
    public async Task<int> BulkUpdateAsync(Expression<Func<TModel, bool>> predicate, Expression<Func<SetPropertyCalls<TModel>,SetPropertyCalls<TModel>>> setPropertyCalls, CancellationToken cancellationToken)
        => await DbTable.Where(predicate).ExecuteUpdateAsync(setPropertyCalls, cancellationToken);

    public async Task<int> DeleteAsync(TKey id, CancellationToken cancellationToken)
    {
        var entity = await DbTable.SingleAsync(e => e.Id.Equals(id), cancellationToken);
        return await DeleteAsync(entity, cancellationToken);
    }

    public async Task<int> DeleteAsync(TModel model, CancellationToken cancellationToken)
    {
        DbTable.Remove(model);
        return await SaveChangesAsync(cancellationToken);
    }

    public async Task<int> BulkDeleteAsync(Expression<Func<TModel, bool>> predicate, CancellationToken cancellationToken)
        => await DbTable.Where(predicate).ExecuteDeleteAsync(cancellationToken);

    public async Task<int> BulkDeleteAsync(IEnumerable<TModel> models, CancellationToken cancellationToken)
    {
        var entities = models.ToList();
        await DbContext.BulkDeleteAsync(entities, cancellationToken:  cancellationToken);
        return await SaveChangesAsync(cancellationToken);
    }

    public async Task<int> BulkMergeAsync(IEnumerable<TModel> models, CancellationToken cancellationToken)
    {
        var entities =  models.ToList();
        await DbContext.BulkInsertOrUpdateAsync(entities, cancellationToken: cancellationToken);
        return await SaveChangesAsync(cancellationToken);
    }
}