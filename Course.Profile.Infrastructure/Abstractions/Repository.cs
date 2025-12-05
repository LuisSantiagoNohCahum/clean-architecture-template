namespace Course.Profile.Infrastructure.Abstractions;

public abstract partial class Repository<TModel, TKey>: IRepository<TModel, TKey> where TModel: Entity<TKey> 
{
    protected bool CanSaveChanges { get; } = true;
    protected readonly DbSet<TModel> DbTable;
    protected readonly ApplicationDbContext DbContext;
    protected Repository(IServiceProvider serviceProvider)
    {
        DbContext = serviceProvider?.GetService<ApplicationDbContext>();
        DbTable = DbContext?.Set<TModel>();
    }

    protected Repository(IServiceProvider serviceProvider, bool canSaveChanges)
    {
        CanSaveChanges = canSaveChanges;
        DbContext = serviceProvider?.GetService<ApplicationDbContext>();
        DbTable = DbContext?.Set<TModel>();
    }

    protected async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        => CanSaveChanges ? await DbContext.SaveChangesAsync(cancellationToken) : await Task.FromResult(0);
}

public abstract class Repository<TModel>(IServiceProvider serviceProvider) 
    : Repository<TModel, int>(serviceProvider) where TModel : Entity<int>;