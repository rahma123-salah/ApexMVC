using Apex.Core.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Data
{
    public interface IRepository<TEntity> where TEntity : class
    {
        TEntity Find(params object[] keys);
        TEntity GetByIdInt(int id);
        TEntity GetById(string id);

        void Insert(TEntity entity);
        Task<int> InsertAsync(TEntity entity);
        void Insert(IEnumerable<TEntity> entities);
        void InsertRange(List<TEntity> entities);
        void Update(TEntity entity, params Expression<Func<TEntity, object>>[] excludeProperties);
        void Update(IEnumerable<TEntity> entities, params Expression<Func<TEntity, object>>[] excludeProperties);
        void Delete(TEntity entity);
        void Delete(IEnumerable<TEntity> entities);
        int InsertWithId(TEntity entity);
        Task<User> GetCurrentUser();

        IQueryable<TEntity> Queryable { get; }
        IQueryable<TEntity> QueryableNoTracking { get; }

        // New method for including related entities
        TEntity GetByConditionWithInclude(Expression<Func<TEntity, bool>> predicate, params Expression<Func<TEntity, object>>[] includes);
    }

}
