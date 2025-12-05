namespace Course.Profile.Application.Interfaces.Repositories;

public interface IRepository<TModel, TKey> : IRepositoryQueries<TModel, TKey>, IRepositoryCommands<TModel, TKey> 
    where TModel : class;

public interface IRepository<TModel>: IRepository<TModel, int> 
    where TModel: class;