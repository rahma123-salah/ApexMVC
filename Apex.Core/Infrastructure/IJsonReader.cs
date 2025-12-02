using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  Apex.Core.Infrastructure
{
    public interface IJsonReader
    {
        T DeserializeObject<T>(string json);
    }
}
