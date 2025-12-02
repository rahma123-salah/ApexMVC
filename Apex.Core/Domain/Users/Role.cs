using Apex.Core.Infrastructure;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace Apex.Core.Domain.Users
{
    public class Role : IdentityRole<int>, IEntity<int>
    {
        public Role() { }
        public Role(string name) { Name = name; }
        public string? NameAr { get; set; }
        public virtual ICollection<UserRole> UserRoles { get; set; }

    }
}
