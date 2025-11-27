namespace Course.Profile.Application.Interfaces.Repositories;

public interface IRepository<TModel, in TKey> : 
    IRepositoryQueries<TModel, TKey>, 
    IRepositoryCommands<TModel, TKey> 
    where TModel : class
{
}