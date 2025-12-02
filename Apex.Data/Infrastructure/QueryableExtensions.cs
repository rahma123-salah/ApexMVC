using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Apex.Data.Infrastructure
{
    public static class QueryableExtensions
    {
        #region Queryable 
        public static IQueryable<T> IncludeAll<T>(this IQueryable<T> query, params string[] includes)
            where T : class
        {
            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);
            return query;
        }

        public static IQueryable<T> IncludeProperties<T>(this IQueryable<T> queryable,
            params Expression<Func<T, object>>[] includeProperties) where T : class
        {
            if (queryable == null)
                throw new ArgumentNullException(nameof(queryable));

            foreach (var includeProperty in includeProperties)
            {
                if (includeProperty.Body is IArgumentProvider arg)
                {
                    //TODO: many-to-many Include
                    throw new NotImplementedException("Currently first level of include is only supported. To include many in many, use Include(string) instead");
                    //var lam = Expression.Lambda(Expression.Convert(arg.GetArgument(0), typeof(Expression<Func<T, object>>)), 
                    //    includeProperty.Parameters.First());
                    //var ty = typeof(Expression<>).MakeGenericType(
                    //    typeof(Func<,>).MakeGenericType(typeof(T), arg.GetArgument(0).GetType()));
                    //Expression.Convert(lam, ty);
                    //var q = queryable.Include((Expression<Func<T, object>>)lam);
                    //queryable = q.ThenInclude(
                    //    (Expression<Func<object, object>>)arg.GetArgument(1));
                }
                else
                    queryable = queryable.Include(includeProperty);
            }

            return queryable;
        }
        #endregion

    }

}
