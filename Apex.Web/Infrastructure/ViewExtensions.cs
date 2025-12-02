using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Claims;
using System.Security.Principal;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Apex.Core;
using Apex.Service;
using Apex.Core.Domain.Users;
using Apex.Core.Infrastructure;
using Apex.Core.Data;
using Apex.Service.Infrastructure;
using Apex.Web.Resources;
namespace Apex.Web.Infrastructure
{
    public static class ViewExtensions
    {
        public static IHtmlContent Localize<TModel>(this IHtmlHelper<TModel> htmlHelper,
            string key) => htmlHelper.Raw(key.Localized());

        public static string Localized(this string key)
        {
            var localizer = Startup.ServiceProvider
                .GetService(typeof(SharedViewLocalizer)) as SharedViewLocalizer;
            return localizer[key];
        }

        public static string ToStringInvariant(this int a)
        {
            return a.ToString(CultureInfo.InvariantCulture);
        }

        public static int ParseIntInvariant(this string s)
            => int.Parse(s, CultureInfo.InvariantCulture);

        public static string ToFullCultureName(this string lang)
        {
            return lang + (lang == "en" ? "-US" : "-SA");
        }

        public static DataManager KendoToDataManager<TEntity>(
            this IQueryCollection query,
            params (string field, object value, MatchMode matchMode)[] filters)
            where TEntity : class
        {
            var _filters = new List<Filter>(ToFilters(filters));
            for (int i = 0; ; ++i)
            {
                var name = query[$"filter[filters][{i}][field]"].ToString();
                if (string.IsNullOrEmpty(name))
                    break;
                var val = query[$"filter[filters][{i}][value]"].ToString();
                if (string.IsNullOrEmpty(val))
                    continue; //ignore
                var op = query[$"filter[filters][{i}][operator]"]
                    .ToString().ToLowerInvariant();
                MatchMode m = 0;
                if (!string.IsNullOrEmpty(op))
                {
                    var ic = query[$"filter[filters][{i}][ignoreCase]"] == "true";
                    if (op == "eq")
                        m = MatchMode.Equals;
                    else if (op == "contains")
                        m = ic ? MatchMode.ContainsIgnoreCase : MatchMode.Contains;
                    else if (op == "startswith")
                        m = ic ? MatchMode.StartsWithIgnoreCase : MatchMode.StartsWith;
                }
                _filters.Add(new Filter
                {
                    Field = name,
                    MatchMode = m,
                    Value = val
                });
            }
            return new DataManager
            {
                PageSize = query["take"].ToString().ParseIntInvariant(),
                Filters = _filters,
                RowOffset = query["skip"].ToString().ParseIntInvariant()
            };
        }

        //public static TEntity[] FilterComboBox<TEntity>(
        //    this IQueryableTenantEntityService<TEntity> service,
        //    string pkColumn = "id",
        //    params (string field, object value, MatchMode matchMode)[] filters)
        //    where TEntity : class, ITenantEntity
        //{
        //    var context = Startup.ServiceProvider.GetRequestHttpContext();
        //    var dataManager = context.Request.Query
        //        .KendoToDataManager<TEntity>(filters);

        //    var idRegex = new Regex("^_#_#_(?<id>\\d+)_#_#_$");
        //    var _filters = dataManager.Filters.ToList();
        //    for (var i = 0; i < _filters.Count; ++i)
        //    {
        //        if (typeof(INamedEntity).IsAssignableFrom(typeof(TEntity))
        //            && _filters[i].Field.Equals("name", StringComparison.InvariantCultureIgnoreCase)
        //            && typeof(TEntity).GetProperty("Name", BindingFlags.Public | BindingFlags.Instance) == null)
        //        {
        //            var language = context.User.GetUserLanguage();
        //            language = language[0].ToString(CultureInfo.InvariantCulture)
        //                .ToUpperInvariant() + language.Substring(1);
        //            _filters[i].Field = "name" + language;
        //        }
        //        var value = _filters[i].Value as string;
        //        if (string.IsNullOrEmpty(value))
        //            continue;
        //        var match = idRegex.Match(value);
        //        if (match.Success)
        //        {
        //            _filters[i] = new Filter
        //            {
        //                Field = pkColumn,
        //                MatchMode = 0,
        //                Value = match.Groups["id"].Value
        //            };
        //        }
        //    }
        //    dataManager.Filters = _filters;

        //    return service.GetByDataManager(context.User.GetTenantId(),
        //        dataManager).Data;
        //}

        private static (byte[] bytes, string contentType) GetImageBytes(string imagePath)
        {
            string contentType;
            if (imagePath.EndsWith(".png", StringComparison.InvariantCultureIgnoreCase))
                contentType = "image/png";
            else if (imagePath.EndsWith(".jpg", StringComparison.InvariantCultureIgnoreCase))
                contentType = "image/jpeg";
            else if (imagePath.EndsWith(".bmp", StringComparison.InvariantCultureIgnoreCase))
                contentType = "image/bmp";
            else if (imagePath.EndsWith(".gif", StringComparison.InvariantCultureIgnoreCase))
                contentType = "image/gif";
            else
                return (null, null);
            return (File.ReadAllBytes(imagePath), contentType);
        }

        //public static (byte[] bytes, string contentType) GetImage<TEntity>(
        //    this IImageUploadService imageUploadService,
        //    int tenantId,
        //    IQueryableTenantEntityService<TEntity> service, 
        //    params object[] keys)
        //    where TEntity : class, IHaveImageEntity, ITenantEntity
        //{
        //    var e = service.Find(keys);
        //    if (e?.ImageUrl == null || e.TenantId != tenantId)
        //        return (null, null);
        //    var file = imageUploadService.GetImageAbsolutePath(e.ImageUrl);
        //    if (File.Exists(file))
        //        return GetImageBytes(file);
        //    return (null, null);
        //}

        //public static (byte[] bytes, string contentType) GetImage<TEntity>(
        //    this IImageUploadService imageUploadService,
        //    IQueryableSharedEntityService<TEntity> service,
        //    params object[] keys)
        //    where TEntity : class, IHaveImageEntity
        //{
        //    var e = service.Find(keys);
        //    if (e?.ImageUrl == null)
        //        return (null, null);
        //    var file = imageUploadService.GetImageAbsolutePath(e.ImageUrl);
        //    if (File.Exists(file))
        //        return GetImageBytes(file);
        //    return (null, null);
        //}

        public static T GetRequestService<T>()
        {
            var accessor = Startup.ServiceProvider.GetService(
                typeof(IHttpContextAccessor)) as IHttpContextAccessor;
            return accessor.HttpContext.GetRequestService<T>();
        }

        public static T GetRequestService<T>(this HttpContext httpContext)
        {
            return (T)httpContext.RequestServices.GetService(typeof(T));
        }

        //public static bool IsTenantUserOrAllowedStcAdminIp(this HttpContext httpContext,
        //    bool allowLoopback = false)
        //{
        //    var remoteIp = httpContext.Connection.RemoteIpAddress;

        //    if (httpContext.User.IsInRole(RoleNames.AdminPanel) &&
        //        (!allowLoopback ||
        //        !remoteIp.Equals(IPAddress.IPv6Loopback) &&
        //        !remoteIp.Equals(IPAddress.Loopback)))
        //    {
        //        var settings = httpContext.GetRequestService<IOptions<AppSettings>>();
        //        string[] ip = settings.Value.AllowedStcAdminIps.Split(';');

        //        foreach (var address in ip)
        //        {
        //            if (remoteIp.IsIPv4MappedToIPv6)
        //            {
        //                remoteIp = remoteIp.MapToIPv4();
        //            }
        //            var testIp = IPAddress.Parse(address);
        //            if (testIp.Equals(remoteIp))
        //                return true;
        //        }

        //        return false;
        //    }
        //    return true;
        //}

        public static HttpContext GetRequestHttpContext(this IServiceProvider serviceProvider)
        {
            var accessor = serviceProvider.GetService(
                typeof(IHttpContextAccessor)) as IHttpContextAccessor;
            return accessor.HttpContext;
        }

        public static int GetUserId(this IPrincipal principal)
        {
            return int.Parse(
                (principal as ClaimsPrincipal).Identities.SelectMany(id => id.Claims)
                .First(k => k.Type == ClaimTypes.NameIdentifier).Value,
                CultureInfo.InvariantCulture);
        }

        [SuppressMessage("Globalization", "CA1303:Do not pass literals as localized parameters")]
        //public static int GetTenantId(this IPrincipal principal)
        //{
        //    var value = (principal as ClaimsPrincipal).Identities.SelectMany(
        //        id => id.Claims).FirstOrDefault(k => k.Type == Constants.TenantIdClaimName
        //        )?.Value;
        //    if (string.IsNullOrEmpty(value))
        //    {
        //        throw new InvalidOperationException("Cannot get tenant id. " +
        //            "Are you sure you called this method for an authenticated tenant user ?");
        //    }
        //    return int.Parse(value, CultureInfo.InvariantCulture);
        //}

        public static string GetUserLanguage(this IPrincipal principal)
        {
            return (principal as ClaimsPrincipal).Identities.SelectMany(id => id.Claims)
                .First(k => k.Type == Constants.LanguageClaimName).Value;
        }

        public static string GetUserName(this IPrincipal principal)
        {
            return (principal as ClaimsPrincipal).Identities.SelectMany(id => id.Claims)
                .First(k => k.Type == Constants.NameClaimName).Value;
        }

        //public static string GetUserNameAr(this IPrincipal principal)
        //{
        //    return (principal as ClaimsPrincipal).Identities.SelectMany(id => id.Claims)
        //        .First(k => k.Type == Constants.NameClaimName).Value;
        //}

        //public static string GetUserNameEn(this IPrincipal principal)
        //{
        //    return (principal as ClaimsPrincipal).Identities.SelectMany(id => id.Claims)
        //        .First(k => k.Type == Constants.NameClaimName).Value;
        //}

        [SuppressMessage("Design", "CA1062:Validate arguments of public methods")]
        public static HtmlString IsSelected(this IHtmlHelper htmlHelper,
            string actions = "", string controllers = "", string cssClass = "open")
        {
            string currentAction = htmlHelper.ViewContext.ActionDescriptor.RouteValues["action"];
            string currentController = htmlHelper.ViewContext.ActionDescriptor.RouteValues["controller"];

            if (currentController != "Menu")
            {
                if (string.IsNullOrEmpty(actions))
                    actions = currentAction;

                if (string.IsNullOrEmpty(controllers))
                    controllers = currentController;

                var acceptedActions = actions.Trim().Split(',').Distinct().ToArray();
                var acceptedControllers = controllers.Trim().Split(',').Distinct().ToArray();
                return new HtmlString(acceptedActions.Contains(currentAction) && acceptedControllers.Contains(currentController == "Tag" ? "RFTag" : currentController) ? cssClass : string.Empty);
            }
            else
            {
                return new HtmlString(string.Empty);
            }
        }

        private static ICollection<Filter> ToFilters(params (string field, object value, MatchMode matchMode)[] filters)
        {
            return filters.Where(f => f.value != null).Select(f => new Filter
            {
                Field = f.field,
                MatchMode = f.matchMode,
                Value = f.value
            }).ToArray();
        }

        //[SuppressMessage("Design", "CA1062:Validate arguments of public methods")]
        //public static DataManager ToDataManager(this IDataTablesRequest request,
        //    params (string field, object value, MatchMode matchMode)[] filters)
        //{
        //    var _filters = request.Columns
        //        .Where(c => c.IsSearchable && !string.IsNullOrEmpty(c.Search?.Value))
        //        .Select(c => new Filter
        //        {
        //            Field = c.Field,
        //            Value = c.Search.Value
        //        })
        //        .Concat(ToFilters(filters))
        //        .ToArray();

        //    var sorts = request.Columns
        //        .Where(c => c.IsSortable && c.Sort != null)
        //        .OrderBy(c => c.Sort.Order)
        //        .Select(c => new Sort
        //        {
        //            Field = c.Field,
        //            Order = c.Sort.Direction == SortDirection.Ascending ? 1 : -1
        //        })
        //        .ToArray();

        //    return new DataManager
        //    {
        //        GlobalFilter = request.Search.Value,
        //        RowOffset = request.Start,
        //        PageSize = request.Length,
        //        Filters = _filters,
        //        Sorts = sorts
        //    };
        //}
    }
}
