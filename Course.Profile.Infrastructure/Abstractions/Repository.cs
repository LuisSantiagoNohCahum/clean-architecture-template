using System.Linq.Expressions;
using Course.Profile.Application.Interfaces.Repositories;

namespace Course.Profile.Infrastructure.Abstractions;

public abstract partial class Repository<TModel, TKey>: IRepository<TModel, TKey> where TModel: class 
{
    protected Repository()
    {
        
    }
}