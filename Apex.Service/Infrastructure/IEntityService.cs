using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Service.Infrastructure
{
    public interface IDeletableEntityService<TEntity> where TEntity : class
    {
        Task Delete(TEntity entity);
    }

    public interface IUpdatableEntityService<TEntity> where TEntity : class
    {
        Task Update(TEntity entity,
            params Expression<Func<TEntity, object>>[] excludeProperties);
    }

    public interface IInsertableEntityService<TEntity> where TEntity : class
    {
        Task Add(TEntity entity);
        Task<int> AddWithId(TEntity entity);
    }
    public interface IListInsertableService<TEntity> where TEntity : class
    {
        Task AddRange(List<TEntity> entities);
    }
    public interface IQueryableEntityService<TEntity>
        where TEntity : class
    {
        TEntity Find(params object[] keys);
    }

    public interface IQueryableSharedEntityService<TEntity> : IQueryableEntityService<TEntity>
        where TEntity : class
    {
        IList<TEntity> GetAll(params Expression<Func<TEntity, object>>[] includeProperties);
        DataManagerQueryResult<TEntity> GetByDataManager(DataManager dataManager,
            params Expression<Func<TEntity, object>>[] includeProperties);
        DataManagerQueryResult<TEntity> GetByDataManager(DataManager dataManager,
            Func<IQueryable<TEntity>, IQueryable<TEntity>> query,
            params Expression<Func<TEntity, object>>[] includeProperties);
        DataManagerQueryResult<TEntity> GetByDataManager(DataManager dataManager,
            string[] includeProperties);
        DataManagerQueryResult<TEntity> GetByDataManager(DataManager dataManager,
            Func<IQueryable<TEntity>, IQueryable<TEntity>> query,
            string[] includeProperties);
        TResult GetDataSourceResult<TResult>(Func<IQueryable<TEntity>, TResult> query,
            params Expression<Func<TEntity, object>>[] includeProperties);
    }
}
