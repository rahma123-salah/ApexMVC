using Apex.Core.Data;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Apex.Core.Infrastructure.Extensions;

namespace Apex.Core.Infrastructure.Common.Enums
{
    public enum Status
    {
        Approve,
        Pending,
        Reject
        
    }
}
