using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using AutoMapper.Configuration.Conventions;
using Apex.Core.Data;
using Apex.Core.Infrastructure;

namespace Apex.Service.Infrastructure
{
    public abstract class EntityServiceBase<TEntity>
        where TEntity : class
    {
        protected readonly IRepository<TEntity> _repository;
        protected readonly IRepository<AuditLog> _auditLogRepository;

        public EntityServiceBase(
            IRepository<TEntity> repository)
        {
            _repository = repository;
            _auditLogRepository = null;
        }

        public EntityServiceBase(
            IRepository<TEntity> repository,
            IRepository<AuditLog> auditLogRepository)
        {
            _repository = repository;
            _auditLogRepository = auditLogRepository;
        }

        public virtual async Task Add(TEntity entity)
        {
            _repository.Insert(entity);
            if (_auditLogRepository != null)
            {
                try
                {
                    _auditLogRepository.Insert(new AuditLog
                    {
                        AffectedTableName = entity.GetType().Name,
                        AffectedRecordKey = string.Join(",", GetKey(entity)),
                        ByUserId = (await _repository.GetCurrentUser())?.Id,
                        Time = DateTime.UtcNow,
                        //Type = AuditLogType.Insert,
                        NewValues = Serialize(entity)
                    });
                }
                catch { }
            }

        }

        public virtual async Task<int> AddWithId(TEntity entity)
        {
           int Id= _repository.InsertWithId(entity);
            if (_auditLogRepository != null)
            {
                try
                {
                    _auditLogRepository.Insert(new AuditLog
                    {
                        AffectedTableName = entity.GetType().Name,
                        AffectedRecordKey = string.Join(",", GetKey(entity)),
                        ByUserId = (await _repository.GetCurrentUser())?.Id,
                        Time = DateTime.UtcNow,
                        //Type = AuditLogType.Insert,
                        NewValues = Serialize(entity)
                    });
                }
                catch { }
            }

            return Id;

        }

        public virtual async Task Add(IEnumerable<TEntity> entities)
        {
            _repository.Insert(entities);
            if (_auditLogRepository != null)
            {
                try
                {
                    foreach (var entity in entities)
                        _auditLogRepository.Insert(new AuditLog
                        {
                            AffectedTableName = entity.GetType().Name,
                            AffectedRecordKey = string.Join(",", GetKey(entity)),
                            ByUserId = (await _repository.GetCurrentUser())?.Id,
                            Time = DateTime.UtcNow,
                            //Type = AuditLogType.Insert,
                            NewValues = Serialize(entity)
                        });
                }
                catch { }
            }
        }
        public virtual async Task AddRange(List<TEntity> entities)
        {
            try
            {
                _repository.InsertRange(entities);
            }
            catch 
            {

            }
        }
        public virtual async Task Update(TEntity entity,
            params Expression<Func<TEntity, object>>[] excludeProperties)
        {
            _repository.Update(entity, excludeProperties);
            if (_auditLogRepository != null)
            {
                try
                {
                    _auditLogRepository.Insert(new AuditLog
                    {
                        AffectedTableName = entity.GetType().Name,
                        AffectedRecordKey = string.Join(",", GetKey(entity)),
                        ByUserId = (await _repository.GetCurrentUser())?.Id,
                        Time = DateTime.UtcNow,
                        //Type = AuditLogType.Update,
                        OldValues = Serialize(_repository.Find(GetKey(entity))),
                        NewValues = Serialize(entity)
                    });
                }
                catch { }
            }
        }

        public virtual async Task Delete(TEntity entity)
        {
            if (entity is IActivableEntity)
            {
                var activableEntity = entity as IActivableEntity;
                activableEntity.IsActive = false;
                _repository.Update(entity);
            }
            else
            {
                _repository.Delete(entity);
            }
            if (_auditLogRepository != null)
            {
                try
                {
                    _auditLogRepository.Insert(new AuditLog
                    {
                        AffectedTableName = entity.GetType().Name,
                        AffectedRecordKey = string.Join(",", GetKey(entity)),
                        ByUserId = (await _repository.GetCurrentUser())?.Id,
                        Time = DateTime.UtcNow,
                        //Type = AuditLogType.Delete,
                        OldValues = Serialize(entity)
                    });
                }
                catch { }
            }
        }

        public virtual TEntity Find(params object[] keys)
        {
            var entity = _repository.Find(keys);
            if (entity is IActivableEntity activableEntity
                && !activableEntity.IsActive)
                return null;
            return entity;
        }

        protected virtual DataManagerQueryResult<TEntity> GetByDataManager(
            DataManager dataManager, Func<IQueryable<TEntity>, IQueryable<TEntity>> query)
        {
            var queryable = query(_repository.Queryable);
            if (typeof(IActivableEntity).IsAssignableFrom(typeof(TEntity)))
                queryable = queryable.WhereIsActive();
            queryable = queryable
                .ApplySorts(dataManager.Sorts);
            var queryWithFilters = queryable
                .ApplyGlobalFilter(dataManager.GlobalFilter)
                .ApplyFilters(dataManager.Filters);
            return new DataManagerQueryResult<TEntity>
            {
                TotalRecords = queryable.Count(),
                TotalFilteredRecords = queryWithFilters.Count(),
                Data = queryWithFilters
                    .Skip(dataManager.RowOffset)
                    .Take(dataManager.PageSize)
                    .ToArray()
            };
        }

        /// <summary>
        /// Inheritors of this class which do not use IEntity MUST override this method to provide the keys,
        /// Otherwise runtime exception will be raised when attempting to Insert, Update or Delete.
        /// </summary>
        protected virtual object[] GetKey(TEntity entity)
        {
            if (entity.GetType().IsAssignableToGenericType(typeof(IEntity<>)))
                return new[] { entity.GetType().GetProperty("Id").GetValue(entity) };
            else
                throw new InvalidOperationException("Entity is not of type IEntity");
        }

        protected virtual string Serialize(TEntity entity) => JsonConvert.SerializeObject(entity);
    }
}
