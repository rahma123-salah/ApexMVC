using Apex.Core.Data;
using Apex.Core.Domain.Users;
using Apex.Service.Infrastructure;
using Microsoft.AspNetCore.Identity;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;

namespace Apex.Core.Services.Users
{
    public interface IUserService : IQueryableSharedEntityService<User>, IInsertableEntityService<User>,
        IUpdatableEntityService<User>, IDeletableEntityService<User>
    {
        int GetActiveUsersCount();
        User FindUser(string email);
        User FindUserById(int id);
        User FindUserByClientId(int ClientId);
        Task<IList<string>> SwitchUsersRoles(int UserId);
        List<User> GetAllUsers();
    }
    //public interface IPartialUserRoleService 
    //{
    //    Task<List<IdentityRole>> SwitchUsersRoles(int empTransporter, int empReciver);
    //}
    public class UserService : SharedEntityServiceBase<User>, IUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly IRepository<User> _userService;
        public UserService(
            IRepository<AuditLog> auditLogRepository,
            IRepository<User> userRepository, UserManager<User> userManager)
            : base(userRepository, auditLogRepository)
        {
            _userManager = userManager;
            _userService = userRepository;
        }

        public int GetActiveUsersCount()
            => _repository.QueryableNoTracking.Count();

        public User FindUser(string email)
        {
            return _repository.QueryableNoTracking.FirstOrDefault(item => item.IsActive && item.Email == email);
        }
        public User FindUserById(int Userid)
        {
            var x = _repository.QueryableNoTracking.Where(ee => ee.Id == Userid).SingleOrDefault();
            return x;
        }
        public User FindUserByClientId(int ClientId)
        {
            var x = _repository.QueryableNoTracking.Where(ee => ee.Id == ClientId).SingleOrDefault();
            return x;
        }

        public async Task<IList<string>> SwitchUsersRoles(int UserId)
        {
            var roles = await _userManager.GetRolesAsync(await _userManager.FindByIdAsync($"{UserId}"));
            return roles;
        }

        public List<User> GetAllUsers()
        {
            return _userService.QueryableNoTracking.ToList();
        }
    }
    //public class PartialService : IPartialUserRoleService
    //{
    //    private readonly UserManager<IdentityUser> _userManager;
    //    private readonly RoleManager<IdentityRole> _roleManager;
    //    public PartialService( UserManager<IdentityUser> userManager
    //                         , RoleManager<IdentityRole> roleManager )
    //    {
    //        _userManager = userManager;
    //        _roleManager = roleManager;
    //    }
    //    public async Task<List<IdentityRole>> SwitchUsersRoles(int empTransporterId, int empReciverId)
    //    {
    //        var user = await _userManager.FindByIdAsync($"{empTransporterId}");
    //        var roles = _userManager.GetRolesAsync(user);
    //        return new List<IdentityRole>();
    //    }
    //}
}
