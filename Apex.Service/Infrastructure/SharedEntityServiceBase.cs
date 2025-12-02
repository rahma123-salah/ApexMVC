
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Apex.Service.Infrastructure;
using Apex.Core.Infrastructure;
using Apex.Core.Data;
using Apex.Data.Infrastructure;

namespace   Apex.Service.Infrastructure
{
    public class SharedEntityServiceBase<TEntity> : EntityServiceBase<TEntity>
        where TEntity : class
    {
        public SharedEntityServiceBase(
            IRepository<TEntity> repository,
            IRepository<AuditLog> auditLogRepository)
            : base(repository, auditLogRepository)
        {
        }

        public virtual IList<TEntity> GetAll(params Expression<Func<TEntity, object>>[] includeProperties)
        {
            var q = _repository.Queryable.IncludeProperties(includeProperties);
            if (typeof(IActivableEntity).IsAssignableFrom(typeof(TEntity)))
                q = q.WhereIsActive();
            return q.ToList();
        }

        public virtual TResult GetDataSourceResult<TResult>(Func<IQueryable<TEntity>, TResult> query,
            params Expression<Func<TEntity, object>>[] includeProperties)
        {
            var q = _repository.Queryable.IncludeProperties(includeProperties);
            if (typeof(IActivableEntity).IsAssignableFrom(typeof(TEntity)))
                q = q.WhereIsActive();
            return query(q);
        }

        public virtual DataManagerQueryResult<TEntity> GetByDataManager(
            DataManager dataManager,
            params Expression<Func<TEntity, object>>[] includeProperties)
        {
            return GetByDataManager(dataManager, q => q, includeProperties);
        }

        public virtual DataManagerQueryResult<TEntity> GetByDataManager(
            DataManager dataManager,
            Func<IQueryable<TEntity>, IQueryable<TEntity>> query,
            params Expression<Func<TEntity, object>>[] includeProperties)
        {
            return base.GetByDataManager(dataManager,
                q => query(q.IncludeProperties(includeProperties)));
        }

        public virtual DataManagerQueryResult<TEntity> GetByDataManager(
            DataManager dataManager,
            params string[] includeProperties)
        {
            return GetByDataManager(dataManager, q => q, includeProperties);
        }

        public virtual DataManagerQueryResult<TEntity> GetByDataManager(
            DataManager dataManager,
            Func<IQueryable<TEntity>, IQueryable<TEntity>> query,
            params string[] includeProperties)
        {
            return base.GetByDataManager(dataManager,
                q => query(q.IncludeAll(includeProperties)));
        }
    }
}
