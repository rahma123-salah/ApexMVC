using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace  Apex.Core.Infrastructure
{
    public class AutoMapperProfile : Profile
    {
        private readonly IMapperConfigurationExpression _mapperConfiguration;

        public AutoMapperProfile(IMapperConfigurationExpression mapperConfiguration, Assembly assembly)
        {
            _mapperConfiguration = mapperConfiguration;

            var types = assembly.GetExportedTypes();
            LoadIMapFromMappings(types);
            LoadIMapToMappings(types);
            LoadCustomMappings(types);
        }

        private void LoadCustomMappings(IEnumerable<Type> types)
        {
            var maps = (from t in types
                        from i in t.GetInterfaces()
                        where typeof(IHaveCustomMappings).IsAssignableFrom(t) &&
                              !t.IsAbstract &&
                              !t.IsInterface
                        select (IHaveCustomMappings)Activator.CreateInstance(t)).ToArray();

            foreach (var map in maps)
            {
                map.CreateMappings(_mapperConfiguration);
            }
        }

        private void LoadIMapFromMappings(IEnumerable<Type> types)
        {
            var maps = (from t in types
                        from i in t.GetInterfaces()
                        where i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMapFrom<>) &&
                              !t.IsAbstract &&
                              !t.IsInterface
                        select new
                        {
                            Source = i.GetGenericArguments()[0],
                            Destination = t
                        }).ToArray();

            foreach (var map in maps)
            {
                _mapperConfiguration.CreateMap(map.Source, map.Destination);
            }
        }

        private void LoadIMapToMappings(IEnumerable<Type> types)
        {
            var maps = (from t in types
                        from i in t.GetInterfaces()
                        where i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMapTo<>) &&
                              !t.IsAbstract &&
                              !t.IsInterface
                        select new
                        {
                            Destination = i.GetGenericArguments()[0],
                            Source = t
                        }).ToArray();

            foreach (var map in maps)
            {
                _mapperConfiguration.CreateMap(map.Source, map.Destination);
            }
        }
    }
}
