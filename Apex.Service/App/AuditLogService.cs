
using Apex.Core.Data;
using Apex.Service.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Services.App
{
    public interface IAuditLogService : IQueryableSharedEntityService<AuditLog>
    {
        ICollection<AuditLog> GetAfterDateTime(int tenantId,
            DateTime dateTime, int takeCount = 50);
    }

    public class AuditLogService : SharedEntityServiceBase<AuditLog>, IAuditLogService
    {
        public AuditLogService(
            IRepository<AuditLog> repository)
            : base(repository, null)
        {
        }

        public ICollection<AuditLog> GetAfterDateTime(int tenantId,
            DateTime dateTime, int takeCount = 50)
        {
            return _repository.QueryableNoTracking
                .Where(a =>  a.Time >= dateTime)
                .Take(takeCount)
                .ToArray();
        }
    }
}
