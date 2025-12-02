using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  Apex.Core.Infrastructure
{
    public enum ProcessOutputType
    {
        GetSourcesCommandResult = 1,
        ConnectionInformation,
        CommandTextResult,
        TagRead,
        NeedExternalGpoSet,
        GpoPortStatus
    }
}
