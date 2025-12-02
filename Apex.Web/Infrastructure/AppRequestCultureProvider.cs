using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Primitives;
using Microsoft.VisualBasic;
using Apex.Core.Domain.Users;
using System.Security.Claims;

namespace Apex.Web.Infrastructure
{
    public class AppRequestCultureProvider : RequestCultureProvider
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1062:Validate arguments of public methods", Justification = "<Pending>")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Globalization", "CA1308:Normalize strings to uppercase", Justification = "<Pending>")]
        public override async Task<ProviderCultureResult> DetermineProviderCultureResult(
            HttpContext httpContext)
        {
            string lang;
            if (httpContext.User?.Identity?.IsAuthenticated == true)
            {
                using var scope = Startup.ServiceProvider.CreateScope();
                var userManager = scope.ServiceProvider.GetService<UserManager<User>>();
                User user = await userManager.GetUserAsync(httpContext.User)
                    .ConfigureAwait(false);
                lang = GetCookieCulture(httpContext)
                        ?? user.Language
                        ?? GetUserLanguage(httpContext)
                        ?? "en";
                lang = lang.ToLowerInvariant();
                httpContext.User.AddIdentity(new ClaimsIdentity(new[]
                {
                    //new Claim(Constants.IdClaimName,
                    //    user.Id.ToStringInvariant()),
                    new Claim(Constants.LanguageClaimName, lang),
                    new Claim(Constants.NameClaimName,
                        user.FirstName)
                }));
            }
            else
            {
                lang = GetCookieCulture(httpContext)
                    ?? GetUserLanguage(httpContext)
                    ?? "en";
                lang = lang.ToLowerInvariant();
            }
            return new ProviderCultureResult(new StringSegment(lang.ToFullCultureName()));
        }

        private static string GetUserLanguage(HttpContext httpContext)
        {
            return httpContext.Request.GetTypedHeaders()
                .AcceptLanguage?.OrderByDescending(x => x.Quality ?? 1)
                .Select(x => x.Value.ToString())
                .ToArray().FirstOrDefault()?.Split('-')[0];
        }

        public static void SetCookieCulture(HttpResponse httpContext)
        {
            string lang = "en".ToLowerInvariant();
            httpContext.Cookies
                .Append(CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(
                        new RequestCulture(lang.ToFullCultureName())),
                    new CookieOptions
                    {
                        Expires = DateTime.UtcNow.AddYears(1)
                    });
        }
        private string GetCookieCulture(HttpContext httpContext)
        {
            var value = httpContext.Request.Cookies[CookieRequestCultureProvider.DefaultCookieName];
            if (!string.IsNullOrEmpty(value))
            {
                return CookieRequestCultureProvider.ParseCookieValue(value)
                    .Cultures[0].ToString().Split('-')[0];
            }
            return null;
        }
    }
}
