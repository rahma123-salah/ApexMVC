using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  Apex.Core.Infrastructure
{
    public class ProcessOutputEntity<T>
    {
        public ProcessOutputType Type { get; set; }
        public T Data { get; set; }
    }
}
