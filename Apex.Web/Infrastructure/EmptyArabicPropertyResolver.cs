using AutoMapper;
using System.Reflection;

namespace Apex.Web.Infrastructure
{
    public class EmptyArabicPropertyResolver : IValueResolver<object, object, string>
    {
        private readonly string _destinationPropertyName;

        public EmptyArabicPropertyResolver(string destinationPropertyName)
        {
            _destinationPropertyName = destinationPropertyName;
        }

        public string Resolve(object source, object destination, string destMember,
            ResolutionContext context)
        {
            var englishValue = source.GetType().GetProperty(_destinationPropertyName + "En", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance)
                .GetValue(source) as string;
            var arabicValue = source.GetType().GetProperty(_destinationPropertyName + "Ar", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance)
                .GetValue(source) as string;
            return !string.IsNullOrEmpty(arabicValue) ? arabicValue : englishValue;
        }
    }
}
