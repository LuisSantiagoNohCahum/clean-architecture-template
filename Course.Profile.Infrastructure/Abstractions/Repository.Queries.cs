using System.Linq.Expressions;

namespace Course.Profile.Infrastructure.Abstractions;

public abstract partial class Repository<TModel, TKey>
{
    public async Task<TModel> GetAsync(TKey id, CancellationToken cancellationToken)
        => await DbTable.AsNoTracking()
            .Where(e => e.Id.Equals(id))?
            .FirstOrDefaultAsync(cancellationToken);
    
    public async Task<TModel> GetAsync(Expression<Func<TModel, bool>> predicate, CancellationToken cancellationToken)
        => await DbTable.AsNoTracking()
            .Where(predicate)?
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IEnumerable<TModel>> GetAllAsync(CancellationToken cancellationToken)
        => await DbTable.AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<TModel>> GetAllAsync(Expression<Func<TModel, bool>> predicate, CancellationToken cancellationToken)
        => await DbTable.AsNoTracking()
            .Where(predicate)
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<TModel>> GetAllAsync(Expression<Func<TModel, bool>> predicate, int pageNumber, int pageSize, CancellationToken cancellationToken)
    => await DbTable.AsNoTracking()
        .Where(predicate)
        .Skip(pageNumber * pageSize)
        .Take(pageSize)
        .ToListAsync(cancellationToken);

    public async Task<bool> AnyAsync(Expression<Func<TModel, bool>> predicate, CancellationToken cancellationToken)
        => await DbTable.AsNoTracking().AnyAsync(predicate, cancellationToken);
}