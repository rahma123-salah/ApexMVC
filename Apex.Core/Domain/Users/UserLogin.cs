using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Users
{
    public class UserLogin : IdentityUserLogin<int>
    {
    }
    public class RoleClaim : IdentityRoleClaim<int>
    {
    }
    public class UserToken : IdentityUserToken<int>
    {
    }
}
