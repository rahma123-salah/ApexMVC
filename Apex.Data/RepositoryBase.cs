using Microsoft.EntityFrameworkCore;
using Apex.Core.Data;
using Apex.Core.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Apex.Data
{
    public class RepositoryBase<TEntity> : IRepository<TEntity> where TEntity : class
    {
        private readonly DbContext _context;
        private readonly DbParams _dbParams;
        private DbSet<TEntity> _entities;

        public RepositoryBase(DbContext context, DbParams dbParams)
        {
            _context = context;
            _dbParams = dbParams;
        }

        public virtual Task<User> GetCurrentUser()
            => Task.FromResult(_dbParams.GetCurrentUserCallback());

        public virtual TEntity Find(params object[] keys)
        {
            var res = Entities.Find(keys);
            if (res != null)
                _context.Entry(res).State = EntityState.Detached;
            return res;
        }

        public virtual TEntity GetById(string id)
        {
            var entity = Entities.Find(id);
            if (entity != null)
                _context.Entry(entity).State = EntityState.Detached;
            return entity;
        }
        public virtual TEntity GetByIdInt(int id)
        {
            var entity = Entities.Find(id);
            if (entity != null)
                _context.Entry(entity).State = EntityState.Detached;
            return entity;
        }
        public virtual TEntity GetByConditionWithInclude(Expression<Func<TEntity, bool>> predicate, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = Entities;

            foreach (var include in includes)
                query = query.Include(include);

            return query.FirstOrDefault(predicate);
        }

        public virtual void Insert(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            Entities.Add(entity);
            _context.SaveChanges();
            _context.Entry(entity).State = EntityState.Detached;
        }

        public virtual async Task<int> InsertAsync(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            Entities.Add(entity);
            await _context.SaveChangesAsync();
            _context.Entry(entity).State = EntityState.Detached;
            return (int)entity.GetType().GetProperty("Id").GetValue(entity);
        }

        public virtual int InsertWithId(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            Entities.Add(entity);
            _context.SaveChanges();
            _context.Entry(entity).State = EntityState.Detached;
            return (int)entity.GetType().GetProperty("Id").GetValue(entity);
        }

        public virtual void Insert(IEnumerable<TEntity> entities)
        {
            if (entities == null)
                throw new ArgumentNullException(nameof(entities));

            foreach (var entity in entities)
                Entities.Add(entity);

            _context.SaveChanges();

            foreach (var entity in entities)
                _context.Entry(entity).State = EntityState.Detached;
        }

        public virtual void InsertRange(List<TEntity> entities)
        {
            if (entities == null)
                throw new ArgumentNullException(nameof(entities));

            Entities.AddRange(entities);
            _context.SaveChanges();

            foreach (var entity in entities)
                _context.Entry(entity).State = EntityState.Detached;
        }

        public virtual void Update(TEntity entity, params Expression<Func<TEntity, object>>[] excludeProperties)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (_context.Entry(entity).State == EntityState.Detached)
                Entities.Attach(entity);

            _context.Entry(entity).State = EntityState.Modified;

            foreach (var property in excludeProperties)
                _context.Entry(entity).Property(property).IsModified = false;

            _context.SaveChanges();
        }

        public virtual void Update(IEnumerable<TEntity> entities, params Expression<Func<TEntity, object>>[] excludeProperties)
        {
            if (entities == null)
                throw new ArgumentNullException(nameof(entities));

            foreach (var entity in entities)
            {
                if (_context.Entry(entity).State == EntityState.Detached)
                    Entities.Attach(entity);

                _context.Entry(entity).State = EntityState.Modified;
                foreach (var property in excludeProperties)
                    _context.Entry(entity).Property(property).IsModified = false;
            }

            _context.SaveChanges();
        }

        public virtual void Delete(TEntity entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (_context.Entry(entity).State == EntityState.Detached)
                Entities.Attach(entity);

            Entities.Remove(entity);
            _context.SaveChanges();
        }

        public virtual void Delete(IEnumerable<TEntity> entities)
        {
            if (entities == null)
                throw new ArgumentNullException(nameof(entities));

            foreach (var entity in entities)
            {
                if (_context.Entry(entity).State == EntityState.Detached)
                    Entities.Attach(entity);

                Entities.Remove(entity);
            }

            _context.SaveChanges();
        }

        public virtual IQueryable<TEntity> Queryable => Entities;
        public virtual IQueryable<TEntity> QueryableNoTracking => Entities.AsNoTracking();

        protected virtual DbSet<TEntity> Entities => _entities ?? (_entities = _context.Set<TEntity>());
    }
}
