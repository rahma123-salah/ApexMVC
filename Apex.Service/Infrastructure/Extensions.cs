using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using Apex.Core.Infrastructure;

namespace Apex.Service.Infrastructure
{
    public static class Extensions
    {
        public static string GetImageUrl<TEntity>(
            this IQueryableEntityService<TEntity> service, params object[] keys)
            where TEntity : class, IHaveImageEntity
        {
            return service.Find(keys)?.ImageUrl;
        }

        public static bool IsAssignableToGenericType(this Type givenType, Type genericType)
        {
            var interfaceTypes = givenType.GetInterfaces();

            foreach (var it in interfaceTypes)
            {
                if (it.IsGenericType && it.GetGenericTypeDefinition() == genericType)
                    return true;
            }

            if (givenType.IsGenericType && givenType.GetGenericTypeDefinition() == genericType)
                return true;

            Type baseType = givenType.BaseType;
            if (baseType == null) return false;

            return baseType.IsAssignableToGenericType(genericType);
        }

        #region Dynamic Filter / Order

        public static IQueryable<T> ApplyGlobalFilter<T>(this IQueryable<T> query, string filter)
        {
            if (string.IsNullOrEmpty(filter))
                return query;

            var idRegex = new Regex("^_#_#_(?<pk>[a-zA-Z]+)=(?<id>\\d+)_#_#_$");
            var match = idRegex.Match(filter);
            if (match.Success)
            {
                var name = match.Groups["pk"].Value;
                name = name.Substring(0, 1).ToUpper() + name.Substring(1);
                return query.Where(PropertyEquals<T>(
                    name, match.Groups["id"].Value));
            }

            var props = typeof(T).GetProperties(
                BindingFlags.Public | BindingFlags.Instance |
                BindingFlags.GetProperty | BindingFlags.SetProperty)
                .Where(c => c.PropertyType == typeof(string))
                .ToArray();

            if (!props.Any())
                return query;

            if (props.Length > 1)
            {
                Expression prev = null;
                MethodInfo method = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                var parent = Expression.Parameter(typeof(T));
                foreach (var p in props)
                {
                    var cur = Expression.Call(Expression.Property(parent, p),
                        method, Expression.Constant(filter));
                    if (prev != null)
                        prev = Expression.OrElse(prev, cur);
                    else
                        prev = cur;
                }
                var final = Expression.Lambda<Func<T, bool>>(prev, new[] { parent });
                return query.Where(final);
            }
            else
            {
                return query.Where(PropertyContains<T, string>(props.First().Name, filter, true));
            }
        }

        public static IQueryable<T> ApplyFilters<T>(this IQueryable<T> query, IEnumerable<Filter> filters)
        {
            if (filters?.Any() != true)
                return query;
            foreach (var f in filters)
            {
                var name = f.Field.Substring(0, 1).ToUpper() + f.Field.Substring(1);
                switch (f.MatchMode)
                {
                    case MatchMode.Equals:
                        query = query.Where(PropertyEquals<T>(name, f.Value));
                        break;
                    case MatchMode.LessThan:
                        query = query.Where(PropertyLessThan<T>(name, f.Value));
                        break;
                    case MatchMode.LessThanOrEquals:
                        query = query.Where(PropertyLessThanOrEqual<T>(name, f.Value));
                        break;
                    case MatchMode.GreaterThan:
                        query = query.Where(PropertyGreaterThan<T>(name, f.Value));
                        break;
                    case MatchMode.GreaterThanOrEquals:
                        query = query.Where(PropertyGreaterThanOrEqual<T>(name, f.Value));
                        break;
                    case MatchMode.StartsWith:
                    case MatchMode.StartsWithIgnoreCase:
                        query = query.Where(PropertyStartsWith<T, string>(name,
                            f.Value as string, f.MatchMode == MatchMode.StartsWithIgnoreCase));
                        break;
                    case MatchMode.Contains:
                    case MatchMode.ContainsIgnoreCase:
                        query = query.Where(PropertyContains<T, string>(name,
                            f.Value as string, f.MatchMode == MatchMode.ContainsIgnoreCase));
                        break;
                    case MatchMode.IsNull:
                        query = query.Where(PropertyIsNull<T>(name, true));
                        break;
                    case MatchMode.IsNotNull:
                        query = query.Where(PropertyIsNull<T>(name, false));
                        break;
                    default:
                        if (f.Value != null)
                            query = query.Where(PropertyDefaultOperator<T>(name, f.Value));
                        else
                            throw new InvalidOperationException("Value cannot be null without any operator for " + name);
                        break;
                }
            }
            return query;
        }

        public static Expression<Func<TypeOfParent, bool>> PropertyDefaultOperator<TypeOfParent>(
            string propertyName, object value)
        {
            return PropertyEquals<TypeOfParent>(propertyName, value);
        }

        public static Expression<Func<TypeOfParent, bool>> PropertyCmpOperator<TypeOfParent>(
            string propertyName, string value)
        {
            if (value.Equals("<NotNull>", StringComparison.InvariantCultureIgnoreCase))
                return PropertyIsNull<TypeOfParent>(propertyName, false);
            else if (value.Equals("<Null>", StringComparison.InvariantCultureIgnoreCase))
                return PropertyIsNull<TypeOfParent>(propertyName, true);
            else
                throw new NotSupportedException($"Unsupported comparison operator: {value}");
        }

        public static Expression<Func<TypeOfParent, bool>> PropertyIsNull<TypeOfParent>(
            string propertyName, bool isNull)
        {
            var parent = Expression.Parameter(typeof(TypeOfParent));
            var propertyExpression = SearchProperty(parent, typeof(TypeOfParent), propertyName);
            if (propertyExpression == null)
                throw new DataInquiryColumnNotFoundException(propertyName);

            return ExpressionEquals<TypeOfParent>(parent, propertyExpression, null, isNull);
        }

        public static IQueryable<TypeOfParent> WhereIsActive<TypeOfParent>(this IQueryable<TypeOfParent> q,
            bool shouldThrowIfNonActivable = true)
        {
            var parent = Expression.Parameter(typeof(TypeOfParent));
            var propertyExpression = SearchProperty(parent, typeof(TypeOfParent), "IsActive");
            if (propertyExpression == null)
            {
                if (shouldThrowIfNonActivable)
                    throw new DataInquiryColumnNotFoundException("IsActive");
                else
                    return q;
            }

            return q.Where(ExpressionEquals<TypeOfParent>(parent, propertyExpression, true));
        }

        public static string GetContentType(this string path)
        {
            var types = GetMimeTypes();
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return types.ContainsKey(ext) ? types[ext] : "text/plain";
        }
        public static Dictionary<string, string> GetMimeTypes()
        {
            return new Dictionary<string, string>
            {
                {".txt", "text/plain"},
                {".pdf", "application/pdf"},
                {".doc", "application/vnd.ms-word"},
                {".docx", "application/vnd.ms-word"},
                {".xls", "application/vnd.ms-excel"},
                {".xlsx", @"application/vnd.openxmlformats
                           officedocument.spreadsheetml.sheet"},
                {".png", "image/png"},
                {".jpg", "image/jpeg"},
                {".jpeg", "image/jpeg"},
                {".gif", "image/gif"},
                {".csv", "text/csv"}
            };
        }
        internal static MemberExpression SearchProperty(Expression parent, Type type, string propertyName)
        {
            { // base case
                var tempProp = type.GetProperty(propertyName);
                if (tempProp != null)
                    return Expression.Property(parent, tempProp);
            }
            var curUpperStart = 1;
            while (true)
            {
                var idx = propertyName.FirstUpperCharIndex(curUpperStart);
                if (idx == -1)
                    break;
                else
                {
                    var tempName = propertyName.Substring(0, idx);
                    var tempProp = type.GetProperty(tempName);
                    if (tempProp == null)
                    {
                        ++curUpperStart;
                    }
                    else
                    {
                        var restOfName = propertyName.Substring(idx);
                        var result = SearchProperty(
                            Expression.MakeMemberAccess(parent, tempProp),
                            tempProp.PropertyType,
                            restOfName);
                        if (result == null)
                            ++curUpperStart;
                        else
                            return result;
                    }
                }
            }
            return null;
        }

        public static Expression<Func<TypeOfParent, bool>> PropertyStartsWith<TypeOfParent, TypeOfProperty>(
            string propertyName, TypeOfProperty value, bool ignoreCase)
        {
            var parent = Expression.Parameter(typeof(TypeOfParent));
            var propertyExpression = SearchProperty(parent, typeof(TypeOfParent), propertyName);
            if (propertyExpression == null)
                throw new DataInquiryColumnNotFoundException(propertyName);
            var type = (propertyExpression.Member as PropertyInfo).PropertyType;

            if (type == typeof(string) && value.GetType() == type)
            {
                MethodInfo method;
                Expression expressionBody = propertyExpression;
                string strValue = value as string;
                if (ignoreCase)
                {
                    method = typeof(string).GetMethod("ToLower", new Type[0]);
                    expressionBody = Expression.Call(expressionBody, method);
                    strValue = strValue.ToLowerInvariant();
                }
                method = typeof(string).GetMethod("StartsWith", new Type[] { typeof(TypeOfProperty) });
                expressionBody = Expression.Call(expressionBody, method, Expression.Constant(strValue));
                return Expression.Lambda<Func<TypeOfParent, bool>>(expressionBody, parent);
            }
            else
                throw new NotSupportedException($"Only string types are accepted, got {type}");
        }

        public static Expression<Func<TypeOfParent, bool>> PropertyContains<TypeOfParent, TypeOfProperty>(
            string propertyName, TypeOfProperty value, bool ignoreCase)
        {
            var parent = Expression.Parameter(typeof(TypeOfParent));
            var propertyExpression = SearchProperty(parent, typeof(TypeOfParent), propertyName);
            if (propertyExpression == null)
                throw new DataInquiryColumnNotFoundException(propertyName);
            var type = (propertyExpression.Member as PropertyInfo).PropertyType;

            if (type == typeof(string) && value.GetType() == type)
            {
                MethodInfo method;
                Expression expressionBody = propertyExpression;
                string strValue = value as string;
                if (ignoreCase)
                {
                    method = typeof(string).GetMethod("ToLower", new Type[0]);
                    expressionBody = Expression.Call(expressionBody, method);
                    strValue = strValue.ToLowerInvariant();
                }
                method = typeof(string).GetMethod("Contains", new Type[] { typeof(TypeOfProperty) });
                expressionBody = Expression.Call(expressionBody, method, Expression.Constant(strValue));
                return Expression.Lambda<Func<TypeOfParent, bool>>(expressionBody, parent);
            }
            else
                throw new NotSupportedException($"Only string types are accepted, got {type}");
        }

        public static Expression<Func<TypeOfParent, bool>> PropertyEquals<TypeOfParent>(string propertyName, object value)
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value));

            var parent = Expression.Parameter(typeof(TypeOfParent));
            var propertyExpression = SearchProperty(parent, typeof(TypeOfParent), propertyName);
            if (propertyExpression == null)
                throw new DataInquiryColumnNotFoundException(propertyName);
            var type = (propertyExpression.Member as PropertyInfo).PropertyType;
            value = Parse(type, value);

            if (type == typeof(string))
                return ExpressionContains<TypeOfParent>(parent, propertyExpression, value as string);
            else if (type == typeof(DateTime) || type == typeof(DateTime?))
                return ExpressionDateEquals<TypeOfParent>(parent, propertyExpression, (DateTime)value);
            else
                return ExpressionEquals<TypeOfParent>(parent, propertyExpression, value);
        }

        public static Expression<Func<TypeOfParent, bool>> PropertyDateEquals<TypeOfParent>(string propertyName, DateTime value)
        {
            var parent = Expression.Parameter(typeof(TypeOfParent));
            var propertyExpression = SearchProperty(parent, typeof(TypeOfParent), propertyName);
            if (propertyExpression == null)
                throw new DataInquiryColumnNotFoundException(propertyName);
            var valueExpression = Expression.Constant(value.Date);
            var memberExpression = Expression.MakeMemberAccess(
                propertyExpression, typeof(DateTime).GetProperty("Date"));
            var finalExpression = Expression.Equal(memberExpression, valueExpression);

            return Expression.Lambda<Func<TypeOfParent, bool>>(finalExpression, parent);
        }

        public static Expression<Func<TypeOfParent, bool>> PropertyGreaterThan<TypeOfParent>(string propertyName, object value)
        {
            var parent = Expression.Parameter(typeof(TypeOfParent));
            var propertyExpression = SearchProperty(parent, typeof(TypeOfParent), propertyName);
            if (propertyExpression == null)
                throw new DataInquiryColumnNotFoundException(propertyName);
            value = Parse((propertyExpression.Member as PropertyInfo).PropertyType, value);
            var expressionBody = Expression.GreaterThan(propertyExpression,
                ConvertIfNullable(propertyExpression, Expression.Constant(value)));
            return Expression.Lambda<Func<TypeOfParent, bool>>(expressionBody, parent);
        }

        public static Expression<Func<TypeOfParent, bool>> PropertyGreaterThanOrEqual<TypeOfParent>(string propertyName, object value)
        {
            var parent = Expression.Parameter(typeof(TypeOfParent));
            var propertyExpression = SearchProperty(parent, typeof(TypeOfParent), propertyName);
            if (propertyExpression == null)
                throw new DataInquiryColumnNotFoundException(propertyName);
            value = Parse((propertyExpression.Member as PropertyInfo).PropertyType, value);
            var expressionBody = Expression.GreaterThanOrEqual(propertyExpression,
                ConvertIfNullable(propertyExpression, Expression.Constant(value)));
            return Expression.Lambda<Func<TypeOfParent, bool>>(expressionBody, parent);
        }

        public static Expression<Func<TypeOfParent, bool>> PropertyLessThan<TypeOfParent>(string propertyName, object value)
        {
            var parent = Expression.Parameter(typeof(TypeOfParent));
            var propertyExpression = SearchProperty(parent, typeof(TypeOfParent), propertyName);
            if (propertyExpression == null)
                throw new DataInquiryColumnNotFoundException(propertyName);
            value = Parse((propertyExpression.Member as PropertyInfo).PropertyType, value);
            var expressionBody = Expression.LessThan(propertyExpression,
                ConvertIfNullable(propertyExpression, Expression.Constant(value)));
            return Expression.Lambda<Func<TypeOfParent, bool>>(expressionBody, parent);
        }

        public static Expression<Func<TypeOfParent, bool>> PropertyLessThanOrEqual<TypeOfParent>(string propertyName, object value)
        {
            var parent = Expression.Parameter(typeof(TypeOfParent));
            var propertyExpression = SearchProperty(parent, typeof(TypeOfParent), propertyName);
            if (propertyExpression == null)
                throw new DataInquiryColumnNotFoundException(propertyName);
            value = Parse((propertyExpression.Member as PropertyInfo).PropertyType, value);
            var expressionBody = Expression.LessThanOrEqual(propertyExpression,
                ConvertIfNullable(propertyExpression, Expression.Constant(value)));
            return Expression.Lambda<Func<TypeOfParent, bool>>(expressionBody, parent);
        }

        public static Expression<Func<TypeOfParent, bool>> ExpressionStartsWith<TypeOfParent>(ParameterExpression parent, MemberExpression property, string value)
        {
            MethodInfo method = typeof(string).GetMethod("StartsWith", new Type[] { typeof(string) });
            var expressionBody = Expression.Call(property, method, Expression.Constant(value));
            return Expression.Lambda<Func<TypeOfParent, bool>>(expressionBody, parent);
        }

        public static Expression<Func<TypeOfParent, bool>> ExpressionContains<TypeOfParent>(ParameterExpression parent, MemberExpression property, string value)
        {
            MethodInfo method = typeof(string).GetMethod("Contains", new Type[] { typeof(string) });
            var expressionBody = Expression.Call(property, method, Expression.Constant(value));
            return Expression.Lambda<Func<TypeOfParent, bool>>(expressionBody, parent);
        }

        public static Expression<Func<TypeOfParent, bool>> ExpressionEquals<TypeOfParent>(ParameterExpression parent,
            MemberExpression property, object value, bool equals = true)
        {
            var typeOfProperty = (property.Member as PropertyInfo).PropertyType;
            Expression expressionBody;
            if (value == null && typeOfProperty.FullName.StartsWith("System.Nullable"))
            {
                expressionBody = Expression.MakeMemberAccess(property,
                    typeOfProperty.GetProperty("HasValue"));
                if (equals)
                    expressionBody = Expression.Not(expressionBody);
            }
            else
            {
                Expression converted;
                MethodInfo method = typeOfProperty.GetMethod("Equals", new[] { typeOfProperty });
                if (method.GetParameters()[0].ParameterType == typeof(object))
                    converted = Expression.Convert(Expression.Constant(value), typeof(object));
                else
                    converted = Expression.Convert(Expression.Constant(value), typeOfProperty);
                expressionBody = Expression.Call(property, method, converted);
                if (!equals)
                    expressionBody = Expression.Not(expressionBody);
            }
            return Expression.Lambda<Func<TypeOfParent, bool>>(expressionBody, parent);
        }

        public static Expression<Func<TypeOfParent, bool>> ExpressionDateEquals<TypeOfParent>(ParameterExpression parent, MemberExpression property, DateTime value)
        {
            var valueExpression = Expression.Constant(value.Date);
            var memberExpression = Expression.MakeMemberAccess(
                property,
                typeof(DateTime).GetProperty("Date"));
            var finalExpression = Expression.Equal(memberExpression, valueExpression);

            return Expression.Lambda<Func<TypeOfParent, bool>>(finalExpression, parent);
        }

        public static Expression<Func<TypeOfParent, bool>> ExpressionGreaterThan<TypeOfParent>(ParameterExpression parent, MemberExpression property, string value)
        {
            var expressionBody = Expression.GreaterThan(property, Expression.Constant(value));
            return Expression.Lambda<Func<TypeOfParent, bool>>(expressionBody, parent);
        }

        public static Expression<Func<TypeOfParent, bool>> ExpressionGreaterThanOrEqual<TypeOfParent>(ParameterExpression parent, MemberExpression property, string value)
        {
            var expressionBody = Expression.GreaterThanOrEqual(property, Expression.Constant(value));
            return Expression.Lambda<Func<TypeOfParent, bool>>(expressionBody, parent);
        }

        public static Expression<Func<TypeOfParent, bool>> ExpressionLessThan<TypeOfParent>(ParameterExpression parent, MemberExpression property, string value)
        {
            var expressionBody = Expression.LessThan(property, Expression.Constant(value));
            return Expression.Lambda<Func<TypeOfParent, bool>>(expressionBody, parent);
        }

        public static Expression<Func<TypeOfParent, bool>> ExpressionLessThanOrEqual<TypeOfParent>(ParameterExpression parent, MemberExpression property, string value)
        {
            var expressionBody = Expression.LessThanOrEqual(property, Expression.Constant(value));
            return Expression.Lambda<Func<TypeOfParent, bool>>(expressionBody, parent);
        }

        public static IQueryable<T> ApplySorts<T>(this IQueryable<T> query, IEnumerable<Sort> sorts)
        {
            if (sorts == null || sorts.Count() == 0)
                return query;
            var name = sorts.First().Field.Substring(0, 1).ToUpper() + sorts.First().Field.Substring(1);
            name = name.ToQualifiedName<T>();
            var ordQuery = sorts.First().Order == 1 ? query.OrderBy(name) : query.OrderByDescending(name);
            foreach (var s in sorts.Skip(1))
            {
                name = s.Field.Substring(0, 1).ToUpper() + s.Field.Substring(1);
                name = name.ToQualifiedName<T>();
                ordQuery = s.Order == 1 ? ordQuery.ThenBy(name) : ordQuery.ThenByDescending(name);
            }
            return ordQuery;

        }

        static string ToQualifiedName<T>(this string propertyName)
        {
            var propExpr = SearchProperty(Expression.Parameter(typeof(T)), typeof(T), propertyName);
            if (propExpr == null)
                throw new DataInquiryColumnNotFoundException(propertyName);
            propertyName = propExpr.ToString();
            return propertyName.Substring(propertyName.IndexOf('.') + 1);
        }

        public static IOrderedQueryable<T> OrderBy<T>(this IQueryable<T> source, string property)
        {
            return ApplyOrder(source, property, "OrderBy");
        }

        public static IOrderedQueryable<T> OrderByDescending<T>(this IQueryable<T> source, string property)
        {
            return ApplyOrder(source, property, "OrderByDescending");
        }

        public static IOrderedQueryable<T> ThenBy<T>(this IOrderedQueryable<T> source, string property)
        {
            return ApplyOrder(source, property, "ThenBy");
        }

        public static IOrderedQueryable<T> ThenByDescending<T>(this IOrderedQueryable<T> source, string property)
        {
            return ApplyOrder(source, property, "ThenByDescending");
        }

        public static int FirstUpperCharIndex(this string s, int start = 0)
        {
            for (; start < s.Length; ++start)
                if (char.IsUpper(s[start]))
                    return start;
            return -1;
        }

        private static IOrderedQueryable<T> ApplyOrder<T>(IQueryable<T> source, string property, string methodName)
        {
            string[] props = property.Split('.');
            Type type = typeof(T);
            ParameterExpression arg = Expression.Parameter(type, "x");
            Expression expr = arg;
            foreach (string prop in props)
            {
                // use reflection (not ComponentModel) to mirror LINQ
                PropertyInfo pi = type.GetProperty(prop);
                expr = Expression.Property(expr, pi);
                type = pi.PropertyType;
            }
            Type delegateType = typeof(Func<,>).MakeGenericType(typeof(T), type);
            LambdaExpression lambda = Expression.Lambda(delegateType, expr, arg);

            object result = typeof(Queryable).GetMethods().Single(
                    method => method.Name == methodName
                            && method.IsGenericMethodDefinition
                            && method.GetGenericArguments().Length == 2
                            && method.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(T), type)
                    .Invoke(null, new object[] { source, lambda });
            return (IOrderedQueryable<T>)result;
        }

        private static object Parse(Type type, object value)
        {
            var val = value.ToString(); // why? because 'value' can be 1 or "1"
            if (type == typeof(string))
                return value as string;
            else if (type.IsEnum)
                return Enum.Parse(type, val);
            else if (type == typeof(bool) || type == typeof(bool?))
                return bool.Parse(val);
            else if (type == typeof(int) || type == typeof(int?))
                return int.Parse(val);
            else if (type == typeof(float) || type == typeof(float?))
                return float.Parse(val);
            else if (type == typeof(double) || type == typeof(double?))
                return double.Parse(val);
            else if (type == typeof(decimal) || type == typeof(decimal?))
                return decimal.Parse(val);
            else if (type == typeof(short) || type == typeof(short?))
                return short.Parse(val);
            else if (type == typeof(byte) || type == typeof(byte?))
                return byte.Parse(val);
            else if (type == typeof(DateTime) || type == typeof(DateTime?))
                return DateTime.Parse(val);
            else
                throw new NotSupportedException($"Only certain types are accepted, but got '{type}'");
        }

        private static Expression ConvertIfNullable(Expression propExpr, Expression valueExpr)
        {
            if (propExpr.Type.IsGenericType
                && propExpr.Type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                return Expression.Convert(valueExpr, propExpr.Type);
            }
            return propExpr;
        }
        #endregion
    }
}
