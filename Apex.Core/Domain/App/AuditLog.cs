using Apex.Core.Domain.Users;
using Apex.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Data
{

    public class AuditLog : Entity<int>
    {
        public string OldValues { get; set; } = string.Empty;
        public string NewValues { get; set; } = string.Empty;
        //public AuditLogType Type { get; set; }
        public string AffectedTableName { get; set; }
        public string AffectedRecordKey { get; set; }
        public DateTime Time { get; set; }
        public int? ByUserId { get; set; }

        public virtual User ByUser { get; set; }
    }
}
