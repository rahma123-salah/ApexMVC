using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Infrastructure.Common.Enums
{
    public enum AuditLogType
    {
        [Description("Insert")]
        Insert = 1,
        [Description("Update")]
        Update,
        [Description("Delete")]
        Delete
    }
}
