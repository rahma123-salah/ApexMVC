using Apex.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Users
{
    public class UserRefreshToken : Entity<string>
    {
        public const int Length = 64;

        public int UserId { get; set; }
        public string? Agent { get; set; }
        public DateTime IssuedBy { get; set; }
        public DateTime ExpiresBy { get; set; }
       
        public virtual User User { get; set; }
    }

}
