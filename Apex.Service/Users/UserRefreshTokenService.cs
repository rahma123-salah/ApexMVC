
using Apex.Core.Data;
using Apex.Core.Domain.Users;
using Apex.Service.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Services.Users
{
    public interface IUserRefreshTokenService : 
        IInsertableEntityService<UserRefreshToken>,
        IDeletableEntityService<UserRefreshToken>,
        IQueryableSharedEntityService<UserRefreshToken>
    {
        UserRefreshToken Find(int userId, string refreshTokenId);
        Task AddAndDeleteExpired(int userId, UserRefreshToken refreshToken);
    }

    public class UserRefreshTokenService : SharedEntityServiceBase<UserRefreshToken>, IUserRefreshTokenService
    {
        public UserRefreshTokenService(IRepository<UserRefreshToken> repository,
               IRepository<AuditLog> auditLogRepository)
               : base(repository, auditLogRepository)
        {
        }
        
        public async Task AddAndDeleteExpired(int userId, UserRefreshToken refreshToken)
        {
            foreach (var expired in _repository.QueryableNoTracking.Where(
                r => r.UserId == userId && r.ExpiresBy < DateTime.UtcNow).ToArray())
            {
                await Delete(expired);
            }
            await Add(refreshToken);
        }

        public UserRefreshToken Find(int userId, string refreshTokenId)
            => _repository.Queryable.FirstOrDefault(r => r.UserId == userId && r.Id == refreshTokenId);
    }
}
