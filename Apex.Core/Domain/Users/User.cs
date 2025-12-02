using Apex.Core.Data;
using Apex.Core.Infrastructure;
using Apex.Core.Domain.Users;
using Apex.Core.Infrastructure.Common.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Apex.Core.Domain.Orders;

namespace Apex.Core.Domain.Users
{
    public class User : IdentityUser<int>, IEqualityComparer<User>,
        IEntity<int>, IAuditableEntity, IActivableEntity, IHaveImageEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public UserType UserType { get; set; } // B2C, B2B, Admin



        public DateTime? LastLoginDate { get; set; }
        public bool IsActive { get; set; } = true;
        public string ImageUrl { get; set; }
        public string Language { get; set; }
        public bool ChangedDefPwd { get; set; } = false;
        public string? PhoneNumber { get; set; }
        public string? OTP { get; set; }
        public int? PersonId { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }

        public virtual ICollection<AuditLog> AuditLogs { get; set; }
        public virtual ICollection<UserRefreshToken> RefreshTokens { get; set; }
        public virtual ICollection<UserRole> UserRoles { get; set; }

        public ICollection<Order> Orders { get; set; }
        public B2BUser B2BUser { get; set; }
        public ICollection<Address> Addresses { get; set; }
        public bool Equals(User x, User y)
        {
            return x.Id == y.Id;
        }

        public int GetHashCode(User obj)
        {
            return obj.Id;
        }
    }
}
