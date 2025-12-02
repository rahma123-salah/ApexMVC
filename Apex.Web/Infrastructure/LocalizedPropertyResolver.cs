using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using System.Reflection;

namespace Apex.Web.Infrastructure
{
    public class LocalizedPropertyResolver : IValueResolver<object, object, string>
    {
        private readonly string _destinationPropertyName;

        public LocalizedPropertyResolver(string destinationPropertyName)
        {
            _destinationPropertyName = destinationPropertyName;
        }

        public string Resolve(object source, object destination, string destMember,
            ResolutionContext context)
        {
            var language = Startup.ServiceProvider.GetRequestHttpContext().User.GetUserLanguage();
            language = language[0].ToString().ToUpperInvariant() + language.Substring(1);
            var propertyName = _destinationPropertyName + language;
            return source.GetType().GetProperty(propertyName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance)
                .GetValue(source) as string;
        }
    }
}
