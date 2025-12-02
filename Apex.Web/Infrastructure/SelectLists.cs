using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Apex.Web.Controllers;
using System.ComponentModel;
using System.Reflection;
using Apex.Web.Resources;

namespace Apex.Web.Infrastructure
{
    public static class SelectLists
    {
        public static IEnumerable<SelectRolesController> GetRolesTree()
        {
            return typeof(HomeController).Assembly.GetTypes()
                .Where(t => t.IsClass && t.IsPublic
                    && typeof(Controller).IsAssignableFrom(t)
                    && t.GetCustomAttribute<AppAuthorizeAttribute>() != null)
                .Select(c => new
                {
                    att = c.GetCustomAttribute<AppAuthorizeAttribute>(),
                    actions = c.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                        .Where(m => m.GetCustomAttribute<AppAuthorizeAttribute>() != null)
                        .Select(m => new { m, attr = m.GetCustomAttribute<AppAuthorizeAttribute>() })
                        .ToArray(),
                    name = c.Name.Replace("Controller", "", StringComparison.InvariantCulture)
                })
                .Select(c => new SelectRolesController
                {
                    NameAr = c.att.NameAr,
                    NameEn = c.att.NameEn,
                    ControllerName = c.name,
                    RolesActions = c.actions.Select(a => new SelectRolesAction
                    {
                        NameAr = a.attr.NameAr,
                        NameEn = a.attr.NameEn,
                        ActionName = a.m.Name,
                        Roles = a.attr.Roles
                    })
                    .Distinct(new SelectRolesAction())
                    .ToArray()
                })
                .ToArray();
        }
        //public static SelectList GetAssetStatus()
        //{
        //    return GetEnumSelectList<AssetStatus>();
        //}

        //public static SelectList GetAuditLogTypes()
        //{
        //    return GetEnumSelectList<AuditLogType>();
        //}
        //public static SelectList GetIdentityTypes()
        //{
        //    return GetEnumSelectList<IdentityType>();
        //}
        //public static SelectList GetPaymentMethodTypes()
        //{
        //    return GetEnumSelectList<PaymentMethod>();
        //}

        //public static SelectList GetOrderStatus()
        //{
        //    return GetEnumSelectList<OrderStatus>();
        //}
        //public static SelectList GetOrderRequestType()
        //{
        //    return GetEnumSelectList<RequestType>();
        //}

        //public static SelectList GetOrderType()
        //{
        //    return GetEnumSelectList<OrderType>();
        //}

        #region Helpers

        public static SelectList CreateSelectList<T>(this IEnumerable<T> entities, Func<T, object> value, Func<T, object> text)
        {
            var items = entities.Select(x => new SelectListItem
            {
                Value = value(x).ToString(),
                Text = text(x).ToString()
            });

            return new SelectList(items, "Value", "Text");
        }

        private static SelectList GetEnumSelectList<T>() where T : struct, IConvertible
        {
            var enumType = typeof(T);
            if (!enumType.IsEnum)
            {
                throw new ArgumentException("T must be an enumerated type");
            }
            var localizer = ViewExtensions.GetRequestService<SharedViewLocalizer>();
            var items = Enum.GetValues(enumType).Cast<T>()
               .Select(i => new SelectListItem
               {
                   Text = localizer[((Enum)(object)i).ToDescription()],
                   Value = ((int)((object)i)).ToString()
               });

            return new SelectList(items, "Value", "Text");
        }

        public static string ToDescription(this Enum enumeration) // ToDescription is used in CacheControlDecorator in Release mode.
        {
            var enumValue = enumeration.ToString();
            var enumType = enumeration.GetType();

            var attribute = enumType.GetField(enumValue).GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];

            if (attribute == null || attribute.Length == 0)
            {
                return string.Empty;
            }

            return attribute[0].Description;
        }

        #endregion
    }
}
