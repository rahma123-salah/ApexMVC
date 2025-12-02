using Apex.Core.Domain.Users;
using Apex.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Core.Domain.Orders
{
    public class ShoppingCart : AuditableEntity<int>
    {
        
        public int UserId { get; set; }
        public User User { get; set; }

        public string SessionId { get; set; } // For guest users
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

        public ICollection<CartItem> CartItems { get; set; }
    }
}
