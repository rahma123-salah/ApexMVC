using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  Apex.Core.Infrastructure
{
    public interface IMapFrom<T>
    {
    }

    public interface IMapTo<T>
    {
    }

    public interface IHaveCustomMappings
    {
        void CreateMappings(IMapperConfigurationExpression configuration);
    }
}
